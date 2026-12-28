using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class PhongBanController : Controller
    {
        private readonly CongChuaContext _db;
        public PhongBanController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach() =>
            View(await _db.PhongBan.Include(d => d.NhanViens).OrderBy(d => d.MaCode).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(PhongBan model)
        {
            if (string.IsNullOrWhiteSpace(model.MaCode) || string.IsNullOrWhiteSpace(model.TenPhongBan))
            {
                TempData["Error"] = "Vui lòng nhập mã và tên bộ phận.";
                return RedirectToAction(nameof(DanhSach));
            }
            _db.PhongBan.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm bộ phận {model.TenPhongBan}.";
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
