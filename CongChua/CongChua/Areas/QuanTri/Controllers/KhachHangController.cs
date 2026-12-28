using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class KhachHangController : Controller
    {
        private readonly CongChuaContext _db;
        public KhachHangController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach(string? q)
        {
            var query = _db.KhachHang.Include(g => g.DatPhongs).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim().ToLower();
                query = query.Where(g => g.HoTen.ToLower().Contains(k) || g.Email.ToLower().Contains(k) || g.SoDienThoai.Contains(k));
            }
            ViewBag.Query = q;
            return View(await query.OrderByDescending(g => g.DiemTichLuy).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(KhachHang guest)
        {
            if (string.IsNullOrWhiteSpace(guest.HoTen) || string.IsNullOrWhiteSpace(guest.Email))
            {
                TempData["Error"] = "Vui lòng nhập họ tên và email khách hàng.";
                return RedirectToAction(nameof(DanhSach));
            }
            _db.KhachHang.Add(guest);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm hồ sơ khách hàng {guest.HoTen}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatHang(int id, string loyaltyTier, int addPoints = 0)
        {
            var g = await _db.KhachHang.FindAsync(id);
            if (g != null)
            {
                g.HangThanhVien = loyaltyTier;
                g.DiemTichLuy += addPoints;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật hội viên {g.HoTen} → hạng {loyaltyTier}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
