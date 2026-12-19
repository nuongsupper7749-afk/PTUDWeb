using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Utilities;

namespace CongChua.Controllers
{
    public class AccountController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public AccountController(CongChuaHotelContext db) => _db = db;

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction(nameof(Profile));
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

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
                ModelState.AddModelError("", "Email/tên đăng nhập hoặc mật khẩu chưa chính xác.");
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
            foreach (var ur in user.UserRoles)
            {
                if (ur.Role != null) claims.Add(new Claim(ClaimTypes.Role, ur.Role.Name));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = vm.RememberMe });

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            if (user.UserRoles.Any(r => r.Role?.Name is "Admin" or "Manager"))
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            if (user.UserRoles.Any(r => r.Role?.Name == "Staff"))
                return RedirectToAction("Index", "FrontOffice", new { area = "Admin" });

            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var emailLower = vm.Email.Trim().ToLower();
            if (await _db.Users.AnyAsync(u => u.Email.ToLower() == emailLower))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký tài khoản.");
                return View(vm);
            }

            var user = new User
            {
                Username = emailLower,
                Email = vm.Email.Trim(),
                PasswordHash = Function.HashPassword(vm.Password),
                FullName = vm.FullName.Trim(),
                Phone = vm.Phone.Trim(),
                IsActive = true,
                CreatedAt = DateTime.Now
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var customerRole = await _db.Roles.FirstOrDefaultAsync(r => r.Name == "Customer");
            if (customerRole != null)
            {
                _db.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = customerRole.RoleId });
            }

            var existingGuest = await _db.Guests.FirstOrDefaultAsync(g => g.Email.ToLower() == emailLower);
            if (existingGuest == null)
            {
                _db.Guests.Add(new Guest
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Phone = user.Phone ?? "",
                    LoyaltyTier = "Member",
                    LoyaltyPoints = 500
                });
            }
            else
            {
                existingGuest.UserId = user.UserId;
            }
            await _db.SaveChangesAsync();

            TempData["Success"] = "Đăng ký tài khoản hội viên Công Chúa thành công! Tặng ngay 500 điểm chào mừng.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            var guest = await _db.Guests
                .Include(g => g.Bookings).ThenInclude(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .FirstOrDefaultAsync(g => g.UserId == userId || g.Email.ToLower() == email.ToLower());

            ViewBag.User = user;
            ViewBag.Bookings = guest?.Bookings.OrderByDescending(b => b.CreatedAt).ToList() ?? new List<Booking>();
            return View(guest);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(string fullName, string phone, string? address, string? preferences)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user != null)
            {
                user.FullName = fullName.Trim();
                user.Phone = phone.Trim();
                var guest = await _db.Guests.FirstOrDefaultAsync(g => g.UserId == userId || g.Email == user.Email);
                if (guest != null)
                {
                    guest.FullName = fullName.Trim();
                    guest.Phone = phone.Trim();
                    guest.Address = address?.Trim();
                    guest.Preferences = preferences?.Trim();
                }
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật thông tin cá nhân thành công.";
            }
            return RedirectToAction(nameof(Profile));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var booking = await _db.Bookings.Include(b => b.Guest)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.Guest != null && b.Guest.Email == email);

            if (booking != null && booking.Status == "Pending")
            {
                booking.Status = "Cancelled";
                booking.UpdatedAt = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã hủy đơn đặt phòng {booking.BookingCode}.";
            }
            else
            {
                TempData["Error"] = "Chỉ có thể hủy trực tuyến đơn ở trạng thái Chờ xác nhận. Vui lòng liên hệ +84 238 388 9999.";
            }
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Bạn đã đăng xuất khỏi hệ thống.";
            return RedirectToAction("Index", "Home");
        }
    }
}
