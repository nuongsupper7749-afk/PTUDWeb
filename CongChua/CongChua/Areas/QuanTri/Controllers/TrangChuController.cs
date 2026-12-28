using CongChua.MoHinhXem;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class TrangChuController : Controller
    {
        private readonly CongChuaContext _db;
        public TrangChuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var rooms = await _db.Phong.Include(r => r.LoaiPhong).Include(r => r.ToaNha).OrderBy(r => r.SoPhong).ToListAsync();
            var bookings = await _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .OrderByDescending(b => b.NgayTao)
                .ToListAsync();
            var invoices = await _db.HoaDon.ToListAsync();

            var revenueByType = await _db.ChiTietDatPhong
                .Include(br => br.LoaiPhong)
                .Include(br => br.DatPhong)
                .Where(br => br.DatPhong != null && br.DatPhong.TrangThai != "Cancelled")
                .GroupBy(br => br.LoaiPhong != null ? br.LoaiPhong.TenLoaiPhong : "Khác")
                .Select(g => new { Label = g.Key, Total = g.Sum(x => x.ThanhTien) })
                .ToListAsync();

            var vm = new MoHinhBangDieuKhienQuanTri
            {
                TotalRooms = rooms.Count,
                AvailableRooms = rooms.Count(r => r.TrangThai == "Available"),
                OccupiedRooms = rooms.Count(r => r.TrangThai == "Occupied"),
                DirtyOrMaintenanceRooms = rooms.Count(r => r.TrangThai is "Dirty" or "Cleaning" or "Maintenance"),
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.TrangThai == "Pending"),
                ConfirmedBookings = bookings.Count(b => b.TrangThai == "Confirmed"),
                CheckedInBookings = bookings.Count(b => b.TrangThai == "CheckedIn"),
                TotalGuests = await _db.KhachHang.CountAsync(),
                TotalEmployees = await _db.NhanVien.CountAsync(),
                UnreadMessages = await _db.TinNhanLienHe.CountAsync(m => !m.DaDoc),
                OpenMaintenance = await _db.YeuCauBaoTri.CountAsync(m => m.TrangThai != "Hoàn thành"),
                TotalRevenue = invoices.Sum(i => i.TongTien),
                PaidRevenue = invoices.Sum(i => i.DaThanhToan),
                RecentBookings = bookings.Take(8).ToList(),
                Rooms = rooms,
                ChartLabels = revenueByType.Select(x => x.Label).ToList(),
                ChartRevenues = revenueByType.Select(x => x.Total).ToList()
            };
            return View(vm);
        }
    }
}
