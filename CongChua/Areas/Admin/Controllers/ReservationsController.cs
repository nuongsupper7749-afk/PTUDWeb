using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Services.Payment;
using CongChua.Utilities;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class ReservationsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        private readonly PaymentTransactionProcessor _processor;

        public ReservationsController(CongChuaHotelContext db, PaymentTransactionProcessor processor)
        {
            _db = db;
            _processor = processor;
        }

        public async Task<IActionResult> Index(string? q, string? status)
        {
            var query = _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .Include(b => b.BookingRooms).ThenInclude(br => br.Room)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim().ToLower();
                query = query.Where(b => b.BookingCode.ToLower().Contains(k)
                    || (b.Guest != null && (b.Guest.FullName.ToLower().Contains(k) || b.Guest.Phone.Contains(k) || b.Guest.Email.ToLower().Contains(k))));
            }
            if (!string.IsNullOrWhiteSpace(status) && status != "All")
                query = query.Where(b => b.Status == status);

            ViewBag.Query = q;
            ViewBag.Status = status ?? "All";
            ViewBag.RoomTypes = await _db.RoomTypes.Where(r => r.IsActive).OrderBy(r => r.BasePrice).ToListAsync();
            return View(await query.OrderByDescending(b => b.CreatedAt).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .Include(b => b.BookingRooms).ThenInclude(br => br.Room)
                .Include(b => b.Invoices).ThenInclude(i => i.Payments)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();

            ViewBag.AvailableRooms = await _db.Rooms.Include(r => r.RoomType).Where(r => r.IsActive).OrderBy(r => r.RoomNumber).ToListAsync();
            ViewBag.MoMoTransactions = await _db.PaymentTransactions
                .Where(t => t.BookingId == id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefundMoMo(int transactionId, int bookingId, string? reason, CancellationToken ct)
        {
            var (ok, msg) = await _processor.RefundTransactionAsync(transactionId, reason, ct);
            if (ok) TempData["Success"] = msg;
            else TempData["Error"] = msg;
            return RedirectToAction(nameof(Details), new { id = bookingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fullName, string email, string phone, int roomTypeId, DateTime checkIn, DateTime checkOut, int quantity = 1, string? source = "Khách lẻ tại quầy", string? specialRequests = null)
        {
            var rt = await _db.RoomTypes.Include(r => r.Rooms).FirstOrDefaultAsync(r => r.RoomTypeId == roomTypeId);
            if (rt == null || checkOut <= checkIn)
            {
                TempData["Error"] = "Thông tin hạng phòng hoặc ngày lưu trú không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var guest = await _db.Guests.FirstOrDefaultAsync(g => g.Email.ToLower() == email.Trim().ToLower());
            if (guest == null)
            {
                guest = new Guest { FullName = fullName.Trim(), Email = email.Trim(), Phone = phone.Trim(), LoyaltyTier = "Member" };
                _db.Guests.Add(guest);
                await _db.SaveChangesAsync();
            }

            var nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            var sub = rt.BasePrice * nights * Math.Max(1, quantity);
            var tax = Math.Round(sub * 0.1m, 0);
            var candidate = rt.Rooms.FirstOrDefault(r => r.Status == "Available");

            var booking = new Booking
            {
                BookingCode = Function.GenerateBookingCode(),
                GuestId = guest.GuestId,
                CheckInDate = checkIn.Date,
                CheckOutDate = checkOut.Date,
                SubTotal = sub, TaxAmount = tax, TotalAmount = sub + tax,
                Status = "Confirmed", Source = source ?? "Khách lẻ tại quầy",
                SpecialRequests = specialRequests
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            _db.BookingRooms.Add(new BookingRoom
            {
                BookingId = booking.BookingId, RoomTypeId = rt.RoomTypeId, RoomId = candidate?.RoomId,
                Quantity = Math.Max(1, quantity), Nights = nights, UnitPrice = rt.BasePrice, LineTotal = sub
            });
            _db.Invoices.Add(new Invoice
            {
                InvoiceCode = Function.GenerateInvoiceCode(), BookingId = booking.BookingId,
                RoomCharges = sub, TaxAmount = tax, TotalAmount = sub + tax, Status = "Unpaid"
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo đơn đặt phòng {booking.BookingCode}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status, int? assignRoomId = null, bool autoRefundMoMo = false, CancellationToken ct = default)
        {
            var booking = await _db.Bookings
                .Include(b => b.BookingRooms).ThenInclude(br => br.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);
            if (booking == null) return NotFound();

            booking.Status = status;
            booking.UpdatedAt = DateTime.Now;

            var br = booking.BookingRooms.FirstOrDefault();
            if (br != null && assignRoomId.HasValue)
            {
                br.RoomId = assignRoomId.Value;
                br.Room = await _db.Rooms.FindAsync(assignRoomId.Value);
            }

            if (br?.Room != null)
            {
                if (status == "Confirmed") br.Room.Status = "Reserved";
                else if (status == "CheckedIn") br.Room.Status = "Occupied";
                else if (status == "CheckedOut")
                {
                    br.Room.Status = "Dirty";
                    _db.HousekeepingTasks.Add(new HousekeepingTask
                    {
                        RoomId = br.Room.RoomId,
                        AssignedStaff = br.Room.HousekeepingStaff ?? "Phạm Thị Thu Hà",
                        TaskType = "Dọn trả phòng",
                        Priority = "Cao",
                        Status = "Chờ dọn",
                        Notes = $"Phòng vừa trả từ đơn {booking.BookingCode}"
                    });
                }
                else if (status == "Cancelled" && br.Room.Status == "Reserved") br.Room.Status = "Available";
            }

            await _db.SaveChangesAsync(ct);

            var refundMsg = string.Empty;
            if (status == "Cancelled" && autoRefundMoMo)
            {
                var momoTxs = await _db.PaymentTransactions
                    .Where(t => t.BookingId == id && t.Status == PaymentStatuses.Completed)
                    .ToListAsync(ct);

                foreach (var tx in momoTxs)
                {
                    var (ok, msg) = await _processor.RefundTransactionAsync(tx.PaymentTransactionId, $"Hoàn tiền do hủy đơn {booking.BookingCode}", ct);
                    refundMsg += ok ? $" {msg}" : $" [Lỗi hoàn tiền: {msg}]";
                }
            }

            TempData["Success"] = $"Đã cập nhật đơn {booking.BookingCode} → {Function.BookingStatusMeta(status).Label}.{refundMsg}";
            return RedirectToAction(nameof(Index));
        }
    }
}
