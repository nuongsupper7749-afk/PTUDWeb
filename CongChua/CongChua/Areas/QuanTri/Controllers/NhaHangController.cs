using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class NhaHangController : Controller
    {
        private readonly CongChuaContext _db;
        public NhaHangController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Venues = await _db.DichVu.Where(s => s.DanhMuc == "Dining").ToListAsync();
            return View(await _db.DonNhaHang.OrderByDescending(o => o.NgayTao).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoDon(DonNhaHang order)
        {
            order.NgayTao = DateTime.Now;
            _db.DonNhaHang.Add(order);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo đơn đặt bàn / ẩm thực cho khách {order.TenKhach}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string status)
        {
            var o = await _db.DonNhaHang.FindAsync(id);
            if (o != null)
            {
                o.TrangThai = status;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật đơn F&B #{id} → {status}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
