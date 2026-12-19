using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class RestaurantController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public RestaurantController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Venues = await _db.Services.Where(s => s.Category == "Dining").ToListAsync();
            return View(await _db.RestaurantOrders.OrderByDescending(o => o.CreatedAt).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(RestaurantOrder order)
        {
            order.CreatedAt = DateTime.Now;
            _db.RestaurantOrders.Add(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo đơn đặt bàn / ẩm thực cho khách {order.GuestName}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var o = await _db.RestaurantOrders.FindAsync(id);
            if (o != null)
            {
                o.Status = status;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật đơn F&B #{id} → {status}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
