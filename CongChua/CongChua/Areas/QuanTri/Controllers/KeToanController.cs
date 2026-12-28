using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class KeToanController : Controller
    {
        private readonly CongChuaContext _db;
        public KeToanController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var payments = await _db.ThanhToan
                .Include(p => p.HoaDon).ThenInclude(i => i!.DatPhong).ThenInclude(b => b!.KhachHang)
                .OrderByDescending(p => p.NgayThanhToan)
                .ToListAsync();
            var employees = await _db.NhanVien.Include(e => e.PhongBan).ToListAsync();
            var invoices = await _db.HoaDon.ToListAsync();

            ViewBag.TotalCollected = payments
                .Where(p => p.TrangThai == "Completed")
                .Sum(p => p.SoTien - p.SoTienDaHoan);
            ViewBag.TotalReceivable = invoices.Sum(i => Math.Max(0, i.TongTien - i.DaThanhToan));
            ViewBag.MonthlyPayroll = employees.Sum(e => e.LuongCoBan);
            ViewBag.NhanViens = employees;
            return View(payments);
        }
    }
}
