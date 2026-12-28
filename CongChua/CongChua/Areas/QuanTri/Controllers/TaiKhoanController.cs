using CongChua.MoHinhXem;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.TienIch;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    public class TaiKhoanController : Controller
    {
        private readonly CongChuaContext _db;
        public TaiKhoanController(CongChuaContext db) => _db = db;

        private IActionResult RedirectByRole(IEnumerable<string> roles)
        {
            if (roles.Contains("Admin") || roles.Contains("Manager"))
                return RedirectToAction("DanhSach", "TrangChu", new { area = "QuanTri" });
            return RedirectToAction("DanhSach", "TienSanh", new { area = "QuanTri" });
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && (User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Staff")))
            {
                var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
                return RedirectByRole(roles);
            }
            return View(new MoHinhDangNhap { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(MoHinhDangNhap vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var key = vm.UsernameOrEmail.Trim().ToLower();
            var user = await _db.NguoiDung
                .Include(u => u.NguoiDungVaiTros).ThenInclude(ur => ur.VaiTro)
                .FirstOrDefaultAsync(u => u.HoatDong && (u.Email.ToLower() == key || u.TenDangNhap.ToLower() == key));

            if (user == null || !HamTienIch.KiemTraMatKhau(vm.Password, user.MatKhauMaHoa))
            {
                ModelState.AddModelError("", "Tài khoản hoặc mật khẩu quản trị chưa chính xác.");
                return View(vm);
            }

            var roleNames = user.NguoiDungVaiTros
                .Where(ur => ur.VaiTro != null)
                .Select(ur => ur.VaiTro!.TenVaiTro)
                .ToList();

            if (!roleNames.Any(r => r is "Admin" or "Manager" or "Staff"))
            {
                ModelState.AddModelError("", "Tài khoản này không có quyền truy cập Cổng quản trị Công Chúa HMS.");
                return View(vm);
            }

            user.DangNhapCuoi = DateTime.Now;
            await _db.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new(ClaimTypes.Name, user.TenDangNhap),
                new(ClaimTypes.Email, user.Email),
                new("FullName", user.HoTen)
            };
            foreach (var r in roleNames)
                claims.Add(new Claim(ClaimTypes.Role, r));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = vm.RememberMe });

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            return RedirectByRole(roleNames);
        }

        [Authorize(Roles = "Admin,Manager,Staff")]
        [HttpGet]
        public IActionResult TuChoiTruyCap(string? path = null)
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            ViewBag.DeniedPath = path;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(DangNhap));
        }
    }
}
