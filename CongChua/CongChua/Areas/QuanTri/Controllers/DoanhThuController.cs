using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class DoanhThuController : Controller
    {
        private readonly CongChuaContext _db;
        public DoanhThuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var bookings = await _db.DatPhong
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Where(b => b.TrangThai != "Cancelled")
                .ToListAsync();

            ViewBag.TotalRevenue = bookings.Sum(b => b.TongTien);
            ViewBag.BookingCount = bookings.Count;
            ViewBag.AvgBookingValue = bookings.Any() ? bookings.Average(b => b.TongTien) : 0m;
            ViewBag.BySource = bookings.GroupBy(b => b.NguonDat).Select(g => (g.Key, g.Count(), g.Sum(x => x.TongTien))).ToList();
            ViewBag.ByRoomType = bookings.SelectMany(b => b.ChiTietDatPhongs)
                .GroupBy(br => br.LoaiPhong?.TenLoaiPhong ?? "Khác")
                .Select(g => (g.Key, g.Sum(x => x.SoLuong), g.Sum(x => x.ThanhTien)))
                .OrderByDescending(x => x.Item3)
                .ToList();
            return View();
        }
    }
}
