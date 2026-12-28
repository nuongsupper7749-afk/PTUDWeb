using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class PhongController : Controller
    {
        private readonly CongChuaContext _db;
        public PhongController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach(string? status, int? buildingId, int? roomTypeId)
        {
            var query = _db.Phong.Include(r => r.ToaNha).Include(r => r.Tang).Include(r => r.LoaiPhong).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status) && status != "All") query = query.Where(r => r.TrangThai == status);
            if (buildingId.HasValue) query = query.Where(r => r.MaToaNha == buildingId.Value);
            if (roomTypeId.HasValue) query = query.Where(r => r.MaLoaiPhong == roomTypeId.Value);

            ViewBag.Buildings = await _db.ToaNha.ToListAsync();
            ViewBag.RoomTypes = await _db.LoaiPhong.ToListAsync();
            ViewBag.Status = status ?? "All";
            ViewBag.MaToaNha = buildingId;
            ViewBag.MaLoaiPhong = roomTypeId;
            return View(await query.OrderBy(r => r.SoPhong).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var room = await _db.Phong
                .Include(r => r.ToaNha).Include(r => r.Tang).Include(r => r.LoaiPhong)
                .FirstOrDefaultAsync(r => r.MaPhong == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> TaoMoi()
        {
            ViewBag.Buildings = await _db.ToaNha.ToListAsync();
            ViewBag.Tangs = await _db.Tang.Include(f => f.ToaNha).ToListAsync();
            ViewBag.RoomTypes = await _db.LoaiPhong.ToListAsync();
            return View(new Phong());
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(Phong room)
        {
            if (await _db.Phong.AnyAsync(r => r.SoPhong == room.SoPhong))
                ModelState.AddModelError(nameof(room.SoPhong), "Số phòng này đã tồn tại.");

            if (!ModelState.IsValid)
            {
                ViewBag.Buildings = await _db.ToaNha.ToListAsync();
                ViewBag.Tangs = await _db.Tang.Include(f => f.ToaNha).ToListAsync();
                ViewBag.RoomTypes = await _db.LoaiPhong.ToListAsync();
                return View(room);
            }

            _db.Phong.Add(room);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm phòng {room.SoPhong} thành công.";
            return RedirectToAction(nameof(DanhSach));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> ChinhSua(int id)
        {
            var room = await _db.Phong.FindAsync(id);
            if (room == null) return NotFound();
            ViewBag.Buildings = await _db.ToaNha.ToListAsync();
            ViewBag.Tangs = await _db.Tang.Include(f => f.ToaNha).ToListAsync();
            ViewBag.RoomTypes = await _db.LoaiPhong.ToListAsync();
            return View(room);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChinhSua(int id, Phong room)
        {
            if (id != room.MaPhong) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.Buildings = await _db.ToaNha.ToListAsync();
                ViewBag.Tangs = await _db.Tang.Include(f => f.ToaNha).ToListAsync();
                ViewBag.RoomTypes = await _db.LoaiPhong.ToListAsync();
                return View(room);
            }
            _db.Update(room);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật phòng {room.SoPhong}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatNhanhTrangThai(int id, string status)
        {
            var room = await _db.Phong.FindAsync(id);
            if (room != null)
            {
                room.TrangThai = status;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã chuyển trạng thái phòng {room.SoPhong} sang {status}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var room = await _db.Phong.FindAsync(id);
            if (room != null)
            {
                _db.Phong.Remove(room);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa phòng {room.SoPhong}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
