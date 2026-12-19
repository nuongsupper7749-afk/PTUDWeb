using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Utilities;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public AccountController(CongChuaHotelContext db) => _db = db;

        private IActionResult RedirectByRole(IEnumerable<string> roles)
        {
            if (roles.Contains("Admin") || roles.Contains("Manager"))
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            return RedirectToAction("Index", "FrontOffice", new { area = "Admin" });
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && (User.IsInRole("Admin") || User.IsInRole("Manager") || User.IsInRole("Staff")))
            {
                var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
                return RedirectByRole(roles);
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var key = vm.UsernameOrEmail.Trim().ToLower();
            var user = await _db.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.IsActive && (u.Email.ToLower() == key || u.Username.ToLower() == key));

            if (user == null || !Function.VerifyPassword(vm.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Tài khoản hoặc mật khẩu quản trị chưa chính xác.");
                return View(vm);
            }

            var roleNames = user.UserRoles
                .Where(ur => ur.Role != null)
                .Select(ur => ur.Role!.Name)
                .ToList();

            if (!roleNames.Any(r => r is "Admin" or "Manager" or "Staff"))
            {
                ModelState.AddModelError("", "Tài khoản này không có quyền truy cập Cổng quản trị Công Chúa HMS.");
                return View(vm);
            }

            user.LastLoginAt = DateTime.Now;
            await _db.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Email, user.Email),
                new("FullName", user.FullName)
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
        public IActionResult AccessDenied(string? path = null)
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            ViewBag.DeniedPath = path;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}
