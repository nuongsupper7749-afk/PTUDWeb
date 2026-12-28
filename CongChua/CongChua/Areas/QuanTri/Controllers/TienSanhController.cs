using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class TienSanhController : Controller
    {
        private readonly CongChuaContext _db;
        public TienSanhController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Arrivals = await _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.Phong)
                .Where(b => b.TrangThai == "Confirmed" || b.TrangThai == "Pending")
                .OrderBy(b => b.NgayNhanPhong)
                .ToListAsync();

            ViewBag.InHouse = await _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.Phong)
                .Where(b => b.TrangThai == "CheckedIn")
                .OrderBy(b => b.NgayTraPhong)
                .ToListAsync();

            var rooms = await _db.Phong.Include(r => r.LoaiPhong).Include(r => r.ToaNha).OrderBy(r => r.SoPhong).ToListAsync();
            return View(rooms);
        }
    }
}
