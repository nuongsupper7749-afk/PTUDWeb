using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SettingsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public SettingsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Messages = await _db.ContactMessages.OrderByDescending(m => m.CreatedAt).Take(20).ToListAsync();
            return View(await _db.HotelSettings.OrderBy(s => s.HotelSettingId).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Dictionary<string, string> settings)
        {
            foreach (var (key, val) in settings)
            {
                var item = await _db.HotelSettings.FirstOrDefaultAsync(s => s.Key == key);
                if (item != null) item.Value = val?.Trim() ?? "";
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã lưu cấu hình hệ thống Khách sạn Công Chúa.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            var msg = await _db.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                msg.IsRead = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
