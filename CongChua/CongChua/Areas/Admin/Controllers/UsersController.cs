using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Utilities;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public UsersController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Roles = await _db.Roles.ToListAsync();
            return View(await _db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).OrderBy(u => u.UserId).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string username, string email, string fullName, string password, int roleId)
        {
            if (await _db.Users.AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower() || u.Username.ToLower() == username.Trim().ToLower()))
            {
                TempData["Error"] = "Tên đăng nhập hoặc email đã tồn tại.";
                return RedirectToAction(nameof(Index));
            }
            var user = new User
            {
                Username = username.Trim(), Email = email.Trim(), FullName = fullName.Trim(),
                PasswordHash = Function.HashPassword(password), IsActive = true
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            _db.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = roleId });
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo tài khoản {user.Email}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u != null && u.Username != "admin")
            {
                u.IsActive = !u.IsActive;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(u.IsActive ? "mở khóa" : "khóa")} tài khoản {u.Username}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
