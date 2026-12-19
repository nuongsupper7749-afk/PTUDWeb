using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Utilities;

namespace CongChua.Controllers
{
    public class BookingController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public BookingController(CongChuaHotelContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Index(int? roomId, DateTime? checkin, DateTime? checkout, int? adults, int? children, int? roomsCount)
        {
            var ci = checkin.HasValue && checkin.Value.Date >= DateTime.Today ? checkin.Value.Date : DateTime.Today;
            var co = checkout.HasValue && checkout.Value.Date > ci ? checkout.Value.Date : ci.AddDays(2);
            var nights = Math.Max(1, (co - ci).Days);

            var roomTypes = await _db.RoomTypes
                .Include(rt => rt.Rooms)
                .Where(rt => rt.IsActive)
                .OrderBy(rt => rt.BasePrice)
                .ToListAsync();

            // Đếm số phòng đang bị giữ trong khoảng ngày [ci, co)
            var overlappingNights = await _db.BookingRoomNights
                .Include(n => n.Booking)
                .Where(n => n.StayDate >= ci && n.StayDate < co
                    && n.Booking != null
                    && n.Booking.Status != "Cancelled"
                    && n.Booking.Status != "CheckedOut")
                .ToListAsync();

            var availableList = new List<RoomTypeAvailabilityVm>();
            foreach (var rt in roomTypes)
            {
                var totalActive = rt.Rooms.Count(r => r.IsActive && r.Status != "Maintenance");
                var maxBookedOnAnyNight = 0;
                for (var d = ci; d < co; d = d.AddDays(1))
                {
                    var booked = overlappingNights.Count(n => n.RoomTypeId == rt.RoomTypeId && n.StayDate.Date == d);
                    if (booked > maxBookedOnAnyNight) maxBookedOnAnyNight = booked;
                }
                var available = Math.Max(0, totalActive - maxBookedOnAnyNight);
                availableList.Add(new RoomTypeAvailabilityVm
                {
                    RoomType = rt,
                    TotalPhysicalRooms = totalActive,
                    AvailableRooms = available,
                    Nights = nights,
                    EstimatedTotal = rt.BasePrice * nights * 1.1m
                });
            }

            var vm = new BookingSearchViewModel
            {
                CheckIn = ci,
                CheckOut = co,
                Adults = Math.Clamp(adults ?? 2, 1, 10),
                Children = Math.Clamp(children ?? 0, 0, 8),
                SelectedRoomTypeId = roomId ?? roomTypes.FirstOrDefault()?.RoomTypeId,
                RoomsCount = Math.Clamp(roomsCount ?? 1, 1, 5),
                AvailableRoomTypes = availableList
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> GuestInfo(int? roomTypeId, DateTime? checkin, DateTime? checkout, int roomsCount = 1, int adults = 2, int children = 0)
        {
            var rt = roomTypeId.HasValue
                ? await _db.RoomTypes.FirstOrDefaultAsync(r => r.RoomTypeId == roomTypeId.Value && r.IsActive)
                : await _db.RoomTypes.OrderBy(r => r.BasePrice).FirstOrDefaultAsync(r => r.IsActive);

            if (rt == null) return RedirectToAction(nameof(Index));

            var ci = checkin.HasValue && checkin.Value.Date >= DateTime.Today ? checkin.Value.Date : DateTime.Today;
            var co = checkout.HasValue && checkout.Value.Date > ci ? checkout.Value.Date : ci.AddDays(2);

            var vm = new GuestBookingSubmitVm
            {
                RoomTypeId = rt.RoomTypeId,
                CheckIn = ci,
                CheckOut = co,
                RoomsCount = Math.Clamp(roomsCount, 1, 5),
                Adults = Math.Clamp(adults, 1, 10),
                Children = Math.Clamp(children, 0, 8)
            };

            // Tự điền thông tin nếu khách đã đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var guest = await _db.Guests.FirstOrDefaultAsync(g => g.Email == email);
                if (guest != null)
                {
                    vm.FullName = guest.FullName;
                    vm.Email = guest.Email;
                    vm.Phone = guest.Phone;
                    vm.IdNumber = guest.IdNumber;
                    vm.Nationality = guest.Nationality;
                }
                else
                {
                    vm.FullName = User.FindFirst("FullName")?.Value ?? "";
                    vm.Email = email ?? "";
                }
            }

            ViewBag.RoomType = rt;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuestInfo(GuestBookingSubmitVm vm)
        {
            var rt = await _db.RoomTypes.Include(r => r.Rooms).FirstOrDefaultAsync(r => r.RoomTypeId == vm.RoomTypeId && r.IsActive);
            if (rt == null)
            {
                TempData["Error"] = "Hạng phòng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            if (vm.CheckOut.Date <= vm.CheckIn.Date)
                ModelState.AddModelError(nameof(vm.CheckOut), "Ngày trả phòng phải sau ngày nhận phòng.");

            if (!ModelState.IsValid)
            {
                ViewBag.RoomType = rt;
                return View(vm);
            }

            var nights = Math.Max(1, (vm.CheckOut.Date - vm.CheckIn.Date).Days);
            var subTotal = rt.BasePrice * nights * vm.RoomsCount;
            var tax = Math.Round(subTotal * 0.1m, 0);
            var total = subTotal + tax;

            // Tìm hoặc tạo hồ sơ Guest
            var guest = await _db.Guests.FirstOrDefaultAsync(g => g.Email.ToLower() == vm.Email.Trim().ToLower());
            if (guest == null)
            {
                int? userId = null;
                if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)) userId = uid;
                guest = new Guest
                {
                    UserId = userId,
                    FullName = vm.FullName.Trim(),
                    Email = vm.Email.Trim(),
                    Phone = vm.Phone.Trim(),
                    IdNumber = vm.IdNumber?.Trim(),
                    Nationality = string.IsNullOrWhiteSpace(vm.Nationality) ? "Việt Nam" : vm.Nationality.Trim(),
                    LoyaltyTier = "Member",
                    LoyaltyPoints = 100
                };
                _db.Guests.Add(guest);
                await _db.SaveChangesAsync();
            }
            else
            {
                guest.FullName = vm.FullName.Trim();
                guest.Phone = vm.Phone.Trim();
                if (!string.IsNullOrWhiteSpace(vm.IdNumber)) guest.IdNumber = vm.IdNumber.Trim();
            }

            // Gán phòng trống nếu có sẵn
            var candidateRoom = rt.Rooms.FirstOrDefault(r => r.IsActive && r.Status == "Available");

            var booking = new Booking
            {
                BookingCode = Function.GenerateBookingCode(),
                GuestId = guest.GuestId,
                CheckInDate = vm.CheckIn.Date,
                CheckOutDate = vm.CheckOut.Date,
                Adults = vm.Adults,
                Children = vm.Children,
                SubTotal = subTotal,
                TaxAmount = tax,
                TotalAmount = total,
                DepositAmount = 0,
                Status = "Pending",
                Source = "Website Trực tiếp",
                PaymentMethod = vm.PaymentMethod,
                SpecialRequests = vm.SpecialRequests?.Trim(),
                CreatedAt = DateTime.Now
            };
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            _db.BookingRooms.Add(new BookingRoom
            {
                BookingId = booking.BookingId,
                RoomTypeId = rt.RoomTypeId,
                RoomId = candidateRoom?.RoomId,
                Quantity = vm.RoomsCount,
                Nights = nights,
                UnitPrice = rt.BasePrice,
                LineTotal = subTotal
            });

            // Lưu lịch từng đêm để giữ quỹ phòng
            for (var q = 0; q < vm.RoomsCount; q++)
            {
                for (var d = vm.CheckIn.Date; d < vm.CheckOut.Date; d = d.AddDays(1))
                {
                    _db.BookingRoomNights.Add(new BookingRoomNight
                    {
                        BookingId = booking.BookingId,
                        RoomTypeId = rt.RoomTypeId,
                        RoomId = q == 0 ? candidateRoom?.RoomId : null,
                        StayDate = d,
                        NightRate = rt.BasePrice
                    });
                }
            }

            // Tạo hóa đơn dự kiến tương ứng
            _db.Invoices.Add(new Invoice
            {
                InvoiceCode = Function.GenerateInvoiceCode(),
                BookingId = booking.BookingId,
                RoomCharges = subTotal,
                ServiceCharges = 0,
                TaxAmount = tax,
                TotalAmount = total,
                PaidAmount = 0,
                Status = "Unpaid",
                IssuedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();

            var gwMethod = vm.PaymentMethod switch
            {
                "Cổng VNPay" => "VNPay",
                "Ví điện tử MoMo" => "MoMo",
                "Thẻ tín dụng" => "Card",
                "Chuyển khoản QR" => "VietQR",
                _ => null
            };

            if (gwMethod != null)
            {
                return RedirectToAction("Checkout", "Payment", new { type = "booking", code = booking.BookingCode, method = gwMethod });
            }

            TempData["Success"] = $"Đặt phòng thành công! Mã đặt phòng của quý khách là {booking.BookingCode}.";
            return RedirectToAction(nameof(Confirmation), new { code = booking.BookingCode });
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(string? code)
        {
            Booking? booking = null;
            if (!string.IsNullOrWhiteSpace(code))
            {
                booking = await _db.Bookings
                    .Include(b => b.Guest)
                    .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                    .FirstOrDefaultAsync(b => b.BookingCode == code);
            }
            booking ??= await _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .OrderByDescending(b => b.CreatedAt)
                .FirstOrDefaultAsync();

            return View(booking);
        }
    }
}
