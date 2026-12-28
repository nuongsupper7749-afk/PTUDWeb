using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class DichVuController : Controller
    {
        private readonly CongChuaContext _db;
        public DichVuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach() =>
            View(await _db.DichVu.OrderBy(s => s.DanhMuc).ThenBy(s => s.TenDichVu).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(DichVu model)
        {
            if (string.IsNullOrWhiteSpace(model.TenDichVu))
            {
                TempData["Error"] = "Vui lòng nhập tên dịch vụ.";
                return RedirectToAction(nameof(DanhSach));
            }
            if (string.IsNullOrWhiteSpace(model.MaCode)) model.MaCode = "SV-" + Random.Shared.Next(100, 999);
            _db.DichVu.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm dịch vụ {model.TenDichVu}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThaiHoatDong(int id)
        {
            var sv = await _db.DichVu.FindAsync(id);
            if (sv != null)
            {
                sv.HoatDong = !sv.HoatDong;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(sv.HoatDong ? "kích hoạt" : "tạm ẩn")} dịch vụ {sv.TenDichVu}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
