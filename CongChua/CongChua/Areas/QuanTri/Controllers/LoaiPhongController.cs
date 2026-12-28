using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class LoaiPhongController : Controller
    {
        private readonly CongChuaContext _db;
        public LoaiPhongController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var list = await _db.LoaiPhong.Include(rt => rt.Phongs).OrderBy(rt => rt.GiaCoBan).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult TaoMoi() => View(new LoaiPhong());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(LoaiPhong model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.LoaiPhong.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm hạng phòng {model.TenLoaiPhong}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var rt = await _db.LoaiPhong.FindAsync(id);
            return rt == null ? NotFound() : View(rt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(int id, LoaiPhong model)
        {
            if (id != model.MaLoaiPhong) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật hạng phòng {model.TenLoaiPhong}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var rt = await _db.LoaiPhong.Include(r => r.Phongs).FirstOrDefaultAsync(r => r.MaLoaiPhong == id);
            if (rt != null)
            {
                if (rt.Phongs.Any())
                {
                    TempData["Error"] = "Không thể xóa hạng phòng đang có phòng vật lý liên kết.";
                }
                else
                {
                    _db.LoaiPhong.Remove(rt);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = $"Đã xóa hạng phòng {rt.TenLoaiPhong}.";
                }
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
