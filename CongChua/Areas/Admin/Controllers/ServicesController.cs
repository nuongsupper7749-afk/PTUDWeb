using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class ServicesController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public ServicesController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index() =>
            View(await _db.Services.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Vui lòng nhập tên dịch vụ.";
                return RedirectToAction(nameof(Index));
            }
            if (string.IsNullOrWhiteSpace(model.Code)) model.Code = "SV-" + Random.Shared.Next(100, 999);
            _db.Services.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm dịch vụ {model.Name}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var sv = await _db.Services.FindAsync(id);
            if (sv != null)
            {
                sv.IsActive = !sv.IsActive;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(sv.IsActive ? "kích hoạt" : "tạm ẩn")} dịch vụ {sv.Name}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
