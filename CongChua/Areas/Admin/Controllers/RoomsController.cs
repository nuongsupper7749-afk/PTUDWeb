using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class RoomsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public RoomsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index(string? status, int? buildingId, int? roomTypeId)
        {
            var query = _db.Rooms.Include(r => r.Building).Include(r => r.Floor).Include(r => r.RoomType).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status) && status != "All") query = query.Where(r => r.Status == status);
            if (buildingId.HasValue) query = query.Where(r => r.BuildingId == buildingId.Value);
            if (roomTypeId.HasValue) query = query.Where(r => r.RoomTypeId == roomTypeId.Value);

            ViewBag.Buildings = await _db.Buildings.ToListAsync();
            ViewBag.RoomTypes = await _db.RoomTypes.ToListAsync();
            ViewBag.Status = status ?? "All";
            ViewBag.BuildingId = buildingId;
            ViewBag.RoomTypeId = roomTypeId;
            return View(await query.OrderBy(r => r.RoomNumber).ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var room = await _db.Rooms
                .Include(r => r.Building).Include(r => r.Floor).Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == id);
            if (room == null) return NotFound();
            return View(room);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Buildings = await _db.Buildings.ToListAsync();
            ViewBag.Floors = await _db.Floors.Include(f => f.Building).ToListAsync();
            ViewBag.RoomTypes = await _db.RoomTypes.ToListAsync();
            return View(new Room());
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (await _db.Rooms.AnyAsync(r => r.RoomNumber == room.RoomNumber))
                ModelState.AddModelError(nameof(room.RoomNumber), "Số phòng này đã tồn tại.");

            if (!ModelState.IsValid)
            {
                ViewBag.Buildings = await _db.Buildings.ToListAsync();
                ViewBag.Floors = await _db.Floors.Include(f => f.Building).ToListAsync();
                ViewBag.RoomTypes = await _db.RoomTypes.ToListAsync();
                return View(room);
            }

            _db.Rooms.Add(room);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm phòng {room.RoomNumber} thành công.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var room = await _db.Rooms.FindAsync(id);
            if (room == null) return NotFound();
            ViewBag.Buildings = await _db.Buildings.ToListAsync();
            ViewBag.Floors = await _db.Floors.Include(f => f.Building).ToListAsync();
            ViewBag.RoomTypes = await _db.RoomTypes.ToListAsync();
            return View(room);
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.RoomId) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.Buildings = await _db.Buildings.ToListAsync();
                ViewBag.Floors = await _db.Floors.Include(f => f.Building).ToListAsync();
                ViewBag.RoomTypes = await _db.RoomTypes.ToListAsync();
                return View(room);
            }
            _db.Update(room);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã cập nhật phòng {room.RoomNumber}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickStatus(int id, string status)
        {
            var room = await _db.Rooms.FindAsync(id);
            if (room != null)
            {
                room.Status = status;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã chuyển trạng thái phòng {room.RoomNumber} sang {status}.";
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _db.Rooms.FindAsync(id);
            if (room != null)
            {
                _db.Rooms.Remove(room);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa phòng {room.RoomNumber}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
