using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class BaoTriController : Controller
    {
        private readonly CongChuaContext _db;
        public BaoTriController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Phongs = await _db.Phong.OrderBy(r => r.SoPhong).ToListAsync();
            return View(await _db.YeuCauBaoTri.Include(m => m.Phong).OrderByDescending(m => m.NgayTao).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(YeuCauBaoTri model)
        {
            model.NgayTao = DateTime.Now;
            _db.YeuCauBaoTri.Add(model);
            if (model.MaPhong.HasValue)
            {
                var room = await _db.Phong.FindAsync(model.MaPhong.Value);
                if (room != null && model.DoUuTien == "Khẩn cấp") room.TrangThai = "Maintenance";
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo phiếu bảo trì: {model.TieuDe}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoanThanh(int id)
        {
            var req = await _db.YeuCauBaoTri.Include(m => m.Phong).FirstOrDefaultAsync(m => m.MaBaoTri == id);
            if (req != null)
            {
                req.TrangThai = "Hoàn thành";
                req.NgayHoanThanh = DateTime.Now;
                if (req.Phong != null && req.Phong.TrangThai == "Maintenance") req.Phong.TrangThai = "Available";
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã hoàn tất phiếu bảo trì #{id}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
