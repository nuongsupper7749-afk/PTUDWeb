using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class ServiceController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public ServiceController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Dining()
        {
            var venues = await _db.Services
                .Where(s => s.IsActive && s.Category == "Dining")
                .ToListAsync();
            return View(venues);
        }

        public async Task<IActionResult> Facilities()
        {
            var facilities = await _db.Services
                .Where(s => s.IsActive && s.Category != "Dining")
                .ToListAsync();
            return View(facilities);
        }

        [HttpGet]
        public async Task<IActionResult> RestaurantDetails(int? id)
        {
            var venue = id.HasValue
                ? await _db.Services.FirstOrDefaultAsync(s => s.ServiceId == id.Value)
                : await _db.Services.FirstOrDefaultAsync(s => s.Category == "Dining");
            return View(venue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReserveTable(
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
                return RedirectToAction(nameof(RestaurantDetails), new { id = serviceId });
            }

            var service = serviceId.HasValue
                ? await _db.Services.FirstOrDefaultAsync(s => s.ServiceId == serviceId.Value)
                : await _db.Services.FirstOrDefaultAsync(s => s.Name == venueName);

            var unitPrice = service != null && service.Price > 0 ? service.Price : 500000m;
            var qty = Math.Clamp(guestsCount, 1, 30);
            var estTotal = unitPrice * qty;

            var dt = reservationDate.Date;
            if (TimeSpan.TryParse(reservationTime, out var ts)) dt = dt.Add(ts);

            var useGateway = paymentMethod is "VietQR" or "VNPay" or "MoMo" or "Card";

            var order = new RestaurantOrder
            {
                VenueName = string.IsNullOrWhiteSpace(venueName) ? (service?.Name ?? "L'Orangerie All-Day Dining") : venueName.Trim(),
                GuestName = guestName.Trim(),
                Phone = phone.Trim(),
                ReservationTime = dt,
                GuestsCount = qty,
                OrderItems = string.IsNullOrWhiteSpace(notes) ? "Đặt lịch dịch vụ trực tuyến" : notes.Trim(),
                TotalAmount = estTotal,
                Status = useGateway ? "Chờ đặt cọc" : "Đã đặt bàn",
                CreatedAt = DateTime.Now
            };
            _db.RestaurantOrders.Add(order);
            await _db.SaveChangesAsync();

            if (useGateway)
            {
                return RedirectToAction("Checkout", "Payment", new { type = "service", orderId = order.RestaurantOrderId, method = paymentMethod });
            }

            TempData["Success"] = $"Đã tiếp nhận yêu cầu đặt lịch cho {qty} khách tại {order.VenueName}. Bộ phận dịch vụ sẽ liên hệ xác nhận ngay!";
            return RedirectToAction(nameof(RestaurantDetails), new { id = serviceId });
        }
    }
}
