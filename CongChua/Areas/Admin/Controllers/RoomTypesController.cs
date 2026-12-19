using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class RoomTypesController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public RoomTypesController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.RoomTypes.Include(rt => rt.Rooms).OrderBy(rt => rt.BasePrice).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult Create() => View(new RoomType());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomType model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.RoomTypes.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm hạng phòng {model.Name}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var rt = await _db.RoomTypes.FindAsync(id);
            return rt == null ? NotFound() : View(rt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomType model)
        {
            if (id != model.RoomTypeId) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật hạng phòng {model.Name}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var rt = await _db.RoomTypes.Include(r => r.Rooms).FirstOrDefaultAsync(r => r.RoomTypeId == id);
            if (rt != null)
            {
                if (rt.Rooms.Any())
                {
                    TempData["Error"] = "Không thể xóa hạng phòng đang có phòng vật lý liên kết.";
                }
                else
                {
                    _db.RoomTypes.Remove(rt);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = $"Đã xóa hạng phòng {rt.Name}.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
