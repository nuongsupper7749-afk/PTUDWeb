using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class DichVuController : Controller
    {
        private readonly CongChuaContext _db;

        public DichVuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> AmThuc()
        {
            var venues = await _db.DichVu
                .Where(s => s.HoatDong && s.DanhMuc == "Dining")
                .ToListAsync();
            return View(venues);
        }

        public async Task<IActionResult> TienIch()
        {
            var facilities = await _db.DichVu
                .Where(s => s.HoatDong && s.DanhMuc != "Dining")
                .ToListAsync();
            return View(facilities);
        }

        [HttpGet]
        public async Task<IActionResult> ChiTietNhaHang(int? id)
        {
            var venue = id.HasValue
                ? await _db.DichVu.FirstOrDefaultAsync(s => s.MaDichVu == id.Value)
                : await _db.DichVu.FirstOrDefaultAsync(s => s.DanhMuc == "Dining");
            return View(venue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatBan(
            int? serviceId,
            string venueName,
            string guestName,
            string phone,
            DateTime reservationDate,
            string reservationTime,
            int guestsCount,
            string? paymentMethod,
            string? notes)
        {
            if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(phone))
            {
                TempData["Error"] = "Vui lòng nhập họ tên và số điện thoại đặt lịch.";
                return RedirectToAction(nameof(ChiTietNhaHang), new { id = serviceId });
            }

            var service = serviceId.HasValue
                ? await _db.DichVu.FirstOrDefaultAsync(s => s.MaDichVu == serviceId.Value)
                : await _db.DichVu.FirstOrDefaultAsync(s => s.TenDichVu == venueName);

            var unitPrice = service != null && service.DonGia > 0 ? service.DonGia : 500000m;
            var qty = Math.Clamp(guestsCount, 1, 30);
            var estTotal = unitPrice * qty;

            var dt = reservationDate.Date;
            if (TimeSpan.TryParse(reservationTime, out var ts)) dt = dt.Add(ts);

            var useGateway = paymentMethod is "VietQR" or "VNPay" or "MoMo" or "Card";

            var order = new DonNhaHang
            {
                TenDiaDiem = string.IsNullOrWhiteSpace(venueName) ? (service?.TenDichVu ?? "L'Orangerie All-Day Dining") : venueName.Trim(),
                TenKhach = guestName.Trim(),
                SoDienThoai = phone.Trim(),
                ThoiGianDat = dt,
                SoKhach = qty,
                DanhSachMon = string.IsNullOrWhiteSpace(notes) ? "Đặt lịch dịch vụ trực tuyến" : notes.Trim(),
                TongTien = estTotal,
                TrangThai = useGateway ? "Chờ đặt cọc" : "Đã đặt bàn",
                NgayTao = DateTime.Now
            };
            _db.DonNhaHang.Add(order);
            await _db.SaveChangesAsync();

            if (useGateway)
            {
                return RedirectToAction("ThanhToan", "ThanhToan", new { type = "service", orderId = order.MaDonNhaHang, method = paymentMethod });
            }

            TempData["Success"] = $"Đã tiếp nhận yêu cầu đặt lịch cho {qty} khách tại {order.TenDiaDiem}. Bộ phận dịch vụ sẽ liên hệ xác nhận ngay!";
            return RedirectToAction(nameof(ChiTietNhaHang), new { id = serviceId });
        }
    }
}
