using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class NhanVienController : Controller
    {
        private readonly CongChuaContext _db;
        public NhanVienController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach(int? departmentId)
        {
            var query = _db.NhanVien.Include(e => e.PhongBan).AsQueryable();
            if (departmentId.HasValue) query = query.Where(e => e.MaPhongBan == departmentId.Value);
            ViewBag.Departments = await _db.PhongBan.ToListAsync();
            ViewBag.MaPhongBan = departmentId;
            return View(await query.OrderBy(e => e.MaCode).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(NhanVien model)
        {
            if (string.IsNullOrWhiteSpace(model.HoTen))
            {
                TempData["Error"] = "Vui lòng nhập họ tên nhân viên.";
                return RedirectToAction(nameof(DanhSach));
            }
            if (string.IsNullOrWhiteSpace(model.MaCode)) model.MaCode = "NV-" + Random.Shared.Next(100, 999);
            _db.NhanVien.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm nhân sự {model.HoTen}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var emp = await _db.NhanVien.FindAsync(id);
            if (emp != null)
            {
                _db.NhanVien.Remove(emp);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa nhân sự {emp.HoTen}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
