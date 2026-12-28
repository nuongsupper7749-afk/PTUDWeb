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

        public async Task<IActionResult> DanhSach(string? ky = "tatca")
        {
            var kyChuan = (ky ?? "tatca").Trim().ToLowerInvariant();
            var homNay = DateTime.Today;
            DateTime? tuNgay = null;
            DateTime? denNgay = null;
            string nhanKy;

            switch (kyChuan)
            {
                case "homnay":
                    tuNgay = homNay;
                    denNgay = homNay.AddDays(1);
                    nhanKy = "Hôm nay";
                    break;
                case "homqua":
                    tuNgay = homNay.AddDays(-1);
                    denNgay = homNay;
                    nhanKy = "Hôm qua";
                    break;
                case "tuannay":
                    var lechThu = ((int)homNay.DayOfWeek + 6) % 7; // Thứ 2 = 0 ... Chủ nhật = 6
                    tuNgay = homNay.AddDays(-lechThu);
                    denNgay = tuNgay.Value.AddDays(7);
                    nhanKy = "Tuần T2–CN";
                    break;
                case "7ngay":
                    tuNgay = homNay.AddDays(-6);
                    denNgay = homNay.AddDays(1);
                    nhanKy = "7 ngày";
                    break;
                case "thangnay":
                    tuNgay = new DateTime(homNay.Year, homNay.Month, 1);
                    denNgay = tuNgay.Value.AddMonths(1);
                    nhanKy = "Tháng này";
                    break;
                case "30ngay":
                    tuNgay = homNay.AddDays(-29);
                    denNgay = homNay.AddDays(1);
                    nhanKy = "30 ngày";
                    break;
                case "namnay":
                    tuNgay = new DateTime(homNay.Year, 1, 1);
                    denNgay = tuNgay.Value.AddYears(1);
                    nhanKy = "Năm nay";
                    break;
                default:
                    kyChuan = "tatca";
                    nhanKy = "Tất cả";
                    break;
            }

            var query = _db.DatPhong
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Where(b => b.TrangThai != "Cancelled");

            if (tuNgay.HasValue && denNgay.HasValue)
            {
                query = query.Where(b => b.NgayTao >= tuNgay.Value && b.NgayTao < denNgay.Value);
            }

            var bookings = await query.ToListAsync();

            ViewBag.KyHienTai = kyChuan;
            ViewBag.NhanKy = nhanKy;
            ViewBag.KhoangThoiGian = (tuNgay.HasValue && denNgay.HasValue)
                ? $"{tuNgay.Value:dd/MM/yyyy} – {denNgay.Value.AddDays(-1):dd/MM/yyyy}"
                : "Toàn bộ thời gian";

            ViewBag.TotalRevenue = bookings.Sum(b => b.TongTien);
            ViewBag.BookingCount = bookings.Count;
            ViewBag.AvgBookingValue = bookings.Any() ? bookings.Average(b => b.TongTien) : 0m;
            ViewBag.BySource = bookings.GroupBy(b => b.NguonDat)
                .Select(g => (g.Key, g.Count(), g.Sum(x => x.TongTien)))
                .OrderByDescending(x => x.Item3)
                .ToList();
            ViewBag.ByRoomType = bookings.SelectMany(b => b.ChiTietDatPhongs)
                .GroupBy(br => br.LoaiPhong?.TenLoaiPhong ?? "Khác")
                .Select(g => (g.Key, g.Sum(x => x.SoLuong), g.Sum(x => x.ThanhTien)))
                .OrderByDescending(x => x.Item3)
                .ToList();
            return View();
        }
    }
}
