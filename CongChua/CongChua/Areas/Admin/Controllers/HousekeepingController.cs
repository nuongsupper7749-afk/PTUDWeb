using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class HousekeepingController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public HousekeepingController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Tasks = await _db.HousekeepingTasks
                .Include(t => t.Room).ThenInclude(r => r!.RoomType)
                .OrderByDescending(t => t.ScheduledDate)
                .ToListAsync();
            var rooms = await _db.Rooms.Include(r => r.RoomType).Include(r => r.Building).OrderBy(r => r.RoomNumber).ToListAsync();
            return View(rooms);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTask(int roomId, string assignedStaff, string taskType, string priority, string? notes)
        {
            var room = await _db.Rooms.FindAsync(roomId);
            if (room != null)
            {
                room.Status = "Cleaning";
                room.HousekeepingStaff = assignedStaff;
                _db.HousekeepingTasks.Add(new HousekeepingTask
                {
                    RoomId = roomId, AssignedStaff = assignedStaff, TaskType = taskType,
                    Priority = priority, Status = "Đang dọn", Notes = notes, ScheduledDate = DateTime.Today
                });
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã phân công dọn phòng {room.RoomNumber} cho {assignedStaff}.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteRoom(int roomId, int? taskId)
        {
            var room = await _db.Rooms.FindAsync(roomId);
            if (room != null)
            {
                room.Status = "Available";
                if (taskId.HasValue)
                {
                    var t = await _db.HousekeepingTasks.FindAsync(taskId.Value);
                    if (t != null) { t.Status = "Hoàn thành"; t.CompletedAt = DateTime.Now; }
                }
                else
                {
                    var openTasks = await _db.HousekeepingTasks.Where(t => t.RoomId == roomId && t.Status != "Hoàn thành").ToListAsync();
                    foreach (var t in openTasks) { t.Status = "Hoàn thành"; t.CompletedAt = DateTime.Now; }
                }
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Phòng {room.RoomNumber} đã sạch và sẵn sàng đón khách!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
