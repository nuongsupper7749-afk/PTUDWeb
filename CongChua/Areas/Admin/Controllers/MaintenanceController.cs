using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class MaintenanceController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public MaintenanceController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Rooms = await _db.Rooms.OrderBy(r => r.RoomNumber).ToListAsync();
            return View(await _db.MaintenanceRequests.Include(m => m.Room).OrderByDescending(m => m.CreatedAt).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaintenanceRequest model)
        {
            model.CreatedAt = DateTime.Now;
            _db.MaintenanceRequests.Add(model);
            if (model.RoomId.HasValue)
            {
                var room = await _db.Rooms.FindAsync(model.RoomId.Value);
                if (room != null && model.Priority == "Khẩn cấp") room.Status = "Maintenance";
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã tạo phiếu bảo trì: {model.Title}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var req = await _db.MaintenanceRequests.Include(m => m.Room).FirstOrDefaultAsync(m => m.MaintenanceRequestId == id);
            if (req != null)
            {
                req.Status = "Hoàn thành";
                req.CompletedAt = DateTime.Now;
                if (req.Room != null && req.Room.Status == "Maintenance") req.Room.Status = "Available";
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã hoàn tất phiếu bảo trì #{id}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
