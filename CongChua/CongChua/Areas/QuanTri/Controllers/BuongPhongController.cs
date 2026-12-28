using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class BuongPhongController : Controller
    {
        private readonly CongChuaContext _db;
        public BuongPhongController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Tasks = await _db.CongViecBuongPhong
                .Include(t => t.Phong).ThenInclude(r => r!.LoaiPhong)
                .OrderByDescending(t => t.NgayLenLich)
                .ToListAsync();
            var rooms = await _db.Phong.Include(r => r.LoaiPhong).Include(r => r.ToaNha).OrderBy(r => r.SoPhong).ToListAsync();
            return View(rooms);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoCongViec(int roomId, string assignedStaff, string taskType, string priority, string? notes)
        {
            var room = await _db.Phong.FindAsync(roomId);
            if (room != null)
            {
                room.TrangThai = "Cleaning";
                room.NhanVienBuongPhong = assignedStaff;
                _db.CongViecBuongPhong.Add(new CongViecBuongPhong
                {
                    MaPhong = roomId, NhanVienPhuTrach = assignedStaff, LoaiCongViec = taskType,
                    DoUuTien = priority, TrangThai = "Đang dọn", GhiChu = notes, NgayLenLich = DateTime.Today
                });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã phân công dọn phòng {room.SoPhong} cho {assignedStaff}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoanThanhDonPhong(int roomId, int? taskId)
        {
            var room = await _db.Phong.FindAsync(roomId);
            if (room != null)
            {
                room.TrangThai = "Available";
                if (taskId.HasValue)
                {
                    var t = await _db.CongViecBuongPhong.FindAsync(taskId.Value);
                    if (t != null) { t.TrangThai = "Hoàn thành"; t.NgayHoanThanh = DateTime.Now; }
                }
                else
                {
                    var openTasks = await _db.CongViecBuongPhong.Where(t => t.MaPhong == roomId && t.TrangThai != "Hoàn thành").ToListAsync();
                    foreach (var t in openTasks) { t.TrangThai = "Hoàn thành"; t.NgayHoanThanh = DateTime.Now; }
                }
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Phòng {room.SoPhong} đã sạch và sẵn sàng đón khách!";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
