using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class GuestsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public GuestsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index(string? q)
        {
            var query = _db.Guests.Include(g => g.Bookings).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim().ToLower();
                query = query.Where(g => g.FullName.ToLower().Contains(k) || g.Email.ToLower().Contains(k) || g.Phone.Contains(k));
            }
            ViewBag.Query = q;
            return View(await query.OrderByDescending(g => g.LoyaltyPoints).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guest guest)
        {
            if (string.IsNullOrWhiteSpace(guest.FullName) || string.IsNullOrWhiteSpace(guest.Email))
            {
                TempData["Error"] = "Vui lòng nhập họ tên và email khách hàng.";
                return RedirectToAction(nameof(Index));
            }
            _db.Guests.Add(guest);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm hồ sơ khách hàng {guest.FullName}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTier(int id, string loyaltyTier, int addPoints = 0)
        {
            var g = await _db.Guests.FindAsync(id);
            if (g != null)
            {
                g.LoyaltyTier = loyaltyTier;
                g.LoyaltyPoints += addPoints;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật hội viên {g.FullName} → hạng {loyaltyTier}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
