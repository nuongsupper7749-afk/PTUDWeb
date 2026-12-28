using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class PhongController : Controller
    {
        private readonly CongChuaContext _db;

        public PhongController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach(string? category, decimal? maxPrice, int? guests)
        {
            var query = _db.LoaiPhong
                .Include(rt => rt.Phongs)
                .Where(rt => rt.HoatDong)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(category) && category != "all")
                query = query.Where(rt => rt.PhanHang.ToLower() == category.ToLower());

            if (maxPrice.HasValue && maxPrice.Value > 0)
                query = query.Where(rt => rt.GiaCoBan <= maxPrice.Value);

            if (guests.HasValue && guests.Value > 0)
                query = query.Where(rt => rt.SoNguoiLon >= guests.Value);

            var list = await query.OrderBy(rt => rt.GiaCoBan).ToListAsync();
            ViewBag.Category = category ?? "all";
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Guests = guests;
            return View(list);
        }

        public async Task<IActionResult> ChiTiet(int? id)
        {
            var roomType = id.HasValue
                ? await _db.LoaiPhong.Include(rt => rt.Phongs).FirstOrDefaultAsync(rt => rt.MaLoaiPhong == id.Value && rt.HoatDong)
                : await _db.LoaiPhong.Include(rt => rt.Phongs).OrderBy(rt => rt.GiaCoBan).FirstOrDefaultAsync(rt => rt.HoatDong);

            if (roomType == null) return NotFound();

            ViewBag.MaPhong = roomType.MaLoaiPhong;
            ViewBag.AvailableCount = roomType.Phongs.Count(r => r.HoatDong && r.TrangThai == "Available");
            ViewBag.OtherRooms = await _db.LoaiPhong
                .Where(rt => rt.HoatDong && rt.MaLoaiPhong != roomType.MaLoaiPhong)
                .OrderBy(rt => rt.GiaCoBan)
                .Take(2)
                .ToListAsync();

            return View(roomType);
        }
    }
}
