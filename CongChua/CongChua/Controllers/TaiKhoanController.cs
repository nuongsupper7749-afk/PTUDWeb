using CongChua.MoHinhXem;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.TienIch;

namespace CongChua.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly CongChuaContext _db;

        public TaiKhoanController(CongChuaContext db) => _db = db;

        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction(nameof(HoSo));
            return View(new MoHinhDangNhap { ReturnUrl = returnUrl });
        }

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
                ModelState.AddModelError("", "Email/tên đăng nhập hoặc mật khẩu chưa chính xác.");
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
            foreach (var ur in user.NguoiDungVaiTros)
            {
                if (ur.VaiTro != null) claims.Add(new Claim(ClaimTypes.Role, ur.VaiTro.TenVaiTro));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = vm.RememberMe });

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            if (user.NguoiDungVaiTros.Any(r => r.VaiTro?.TenVaiTro is "Admin" or "Manager"))
                return RedirectToAction("DanhSach", "TrangChu", new { area = "QuanTri" });

            if (user.NguoiDungVaiTros.Any(r => r.VaiTro?.TenVaiTro == "Staff"))
                return RedirectToAction("DanhSach", "TienSanh", new { area = "QuanTri" });

            return RedirectToAction(nameof(HoSo));
        }

        [HttpGet]
        public IActionResult DangKy() => View(new MoHinhDangKy());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(MoHinhDangKy vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var emailLower = vm.Email.Trim().ToLower();
            if (await _db.NguoiDung.AnyAsync(u => u.Email.ToLower() == emailLower))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký tài khoản.");
                return View(vm);
            }

            var user = new NguoiDung
            {
                TenDangNhap = emailLower,
                Email = vm.Email.Trim(),
                MatKhauMaHoa = HamTienIch.MaHoaMatKhau(vm.Password),
                HoTen = vm.FullName.Trim(),
                SoDienThoai = vm.Phone.Trim(),
                HoatDong = true,
                NgayTao = DateTime.Now
            };
            _db.NguoiDung.Add(user);
            await _db.SaveChangesAsync();

            var customerRole = await _db.VaiTro.FirstOrDefaultAsync(r => r.TenVaiTro == "Customer");
            if (customerRole != null)
            {
                _db.NguoiDungVaiTro.Add(new NguoiDungVaiTro { MaNguoiDung = user.MaNguoiDung, MaVaiTro = customerRole.MaVaiTro });
            }

            var existingGuest = await _db.KhachHang.FirstOrDefaultAsync(g => g.Email.ToLower() == emailLower);
            if (existingGuest == null)
            {
                _db.KhachHang.Add(new KhachHang
                {
                    MaNguoiDung = user.MaNguoiDung,
                    HoTen = user.HoTen,
                    Email = user.Email,
                    SoDienThoai = user.SoDienThoai ?? "",
                    HangThanhVien = "Member",
                    DiemTichLuy = 500
                });
            }
            else
            {
                existingGuest.MaNguoiDung = user.MaNguoiDung;
            }
            await _db.SaveChangesAsync();

            TempData["Success"] = "Đăng ký tài khoản hội viên Công Chúa thành công! Tặng ngay 500 điểm chào mừng.";
            return RedirectToAction(nameof(DangNhap));
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var user = await _db.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == userId);
            var guest = await _db.KhachHang
                .Include(g => g.DatPhongs).ThenInclude(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .FirstOrDefaultAsync(g => g.MaNguoiDung == userId || g.Email.ToLower() == email.ToLower());

            ViewBag.NguoiDung = user;
            ViewBag.DatPhongs = guest?.DatPhongs.OrderByDescending(b => b.NgayTao).ToList() ?? new List<DatPhong>();
            return View(guest);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHoSo(string fullName, string phone, string? address, string? preferences)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _db.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == userId);
            if (user != null)
            {
                user.HoTen = fullName.Trim();
                user.SoDienThoai = phone.Trim();
                var guest = await _db.KhachHang.FirstOrDefaultAsync(g => g.MaNguoiDung == userId || g.Email == user.Email);
                if (guest != null)
                {
                    guest.HoTen = fullName.Trim();
                    guest.SoDienThoai = phone.Trim();
                    guest.DiaChi = address?.Trim();
                    guest.SoThich = preferences?.Trim();
                }
                await _db.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật thông tin cá nhân thành công.";
            }
            return RedirectToAction(nameof(HoSo));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDatPhong(int bookingId)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var booking = await _db.DatPhong.Include(b => b.KhachHang)
                .FirstOrDefaultAsync(b => b.MaDatPhong == bookingId && b.KhachHang != null && b.KhachHang.Email == email);

            if (booking != null && booking.TrangThai == "Pending")
            {
                booking.TrangThai = "Cancelled";
                booking.NgayCapNhat = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã hủy đơn đặt phòng {booking.MaCode}.";
            }
            else
            {
                TempData["Error"] = "Chỉ có thể hủy trực tuyến đơn ở trạng thái Chờ xác nhận. Vui lòng liên hệ +84 238 388 9999.";
            }
            return RedirectToAction(nameof(HoSo));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Bạn đã đăng xuất khỏi hệ thống.";
            return RedirectToAction("DanhSach", "TrangChu");
        }
    }
}
