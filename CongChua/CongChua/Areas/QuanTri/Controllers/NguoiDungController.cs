using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.TienIch;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin")]
    public class NguoiDungController : Controller
    {
        private readonly CongChuaContext _db;
        public NguoiDungController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Roles = await _db.VaiTro.ToListAsync();
            return View(await _db.NguoiDung.Include(u => u.NguoiDungVaiTros).ThenInclude(ur => ur.VaiTro).OrderBy(u => u.MaNguoiDung).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(string username, string email, string fullName, string password, int roleId)
        {
            if (await _db.NguoiDung.AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower() || u.TenDangNhap.ToLower() == username.Trim().ToLower()))
            {
                TempData["Error"] = "Tên đăng nhập hoặc email đã tồn tại.";
                return RedirectToAction(nameof(DanhSach));
            }
            var user = new NguoiDung
            {
                TenDangNhap = username.Trim(), Email = email.Trim(), HoTen = fullName.Trim(),
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau(password), HoatDong = true
            };
            _db.NguoiDung.Add(user);
            await _db.SaveChangesAsync();
            _db.NguoiDungVaiTro.Add(new NguoiDungVaiTro { MaNguoiDung = user.MaNguoiDung, MaVaiTro = roleId });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo tài khoản {user.Email}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThaiHoatDong(int id)
        {
            var u = await _db.NguoiDung.FindAsync(id);
            if (u != null && u.TenDangNhap != "admin")
            {
                u.HoatDong = !u.HoatDong;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(u.HoatDong ? "mở khóa" : "khóa")} tài khoản {u.TenDangNhap}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
