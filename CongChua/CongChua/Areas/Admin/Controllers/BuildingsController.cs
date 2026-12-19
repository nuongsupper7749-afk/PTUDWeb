using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class BuildingsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public BuildingsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Buildings.Include(b => b.Floors).Include(b => b.Rooms).OrderBy(b => b.Code).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Building model)
        {
            if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Vui lòng nhập mã và tên tòa nhà.";
                return RedirectToAction(nameof(Index));
            }
            _db.Buildings.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm tòa nhà {model.Name}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
