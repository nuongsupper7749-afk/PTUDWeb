using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class RoomController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public RoomController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index(string? category, decimal? maxPrice, int? guests)
        {
            var query = _db.RoomTypes
                .Include(rt => rt.Rooms)
                .Where(rt => rt.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(category) && category != "all")
                query = query.Where(rt => rt.Category.ToLower() == category.ToLower());

            if (maxPrice.HasValue && maxPrice.Value > 0)
                query = query.Where(rt => rt.BasePrice <= maxPrice.Value);

            if (guests.HasValue && guests.Value > 0)
                query = query.Where(rt => rt.MaxAdults >= guests.Value);

            var list = await query.OrderBy(rt => rt.BasePrice).ToListAsync();
            ViewBag.Category = category ?? "all";
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Guests = guests;
            return View(list);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var roomType = id.HasValue
                ? await _db.RoomTypes.Include(rt => rt.Rooms).FirstOrDefaultAsync(rt => rt.RoomTypeId == id.Value && rt.IsActive)
                : await _db.RoomTypes.Include(rt => rt.Rooms).OrderBy(rt => rt.BasePrice).FirstOrDefaultAsync(rt => rt.IsActive);

            if (roomType == null) return NotFound();

            ViewBag.RoomId = roomType.RoomTypeId;
            ViewBag.AvailableCount = roomType.Rooms.Count(r => r.IsActive && r.Status == "Available");
            ViewBag.OtherRooms = await _db.RoomTypes
                .Where(rt => rt.IsActive && rt.RoomTypeId != roomType.RoomTypeId)
                .OrderBy(rt => rt.BasePrice)
                .Take(2)
                .ToListAsync();

            return View(roomType);
        }
    }
}
