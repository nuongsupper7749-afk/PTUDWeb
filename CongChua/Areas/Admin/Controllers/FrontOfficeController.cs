using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class FrontOfficeController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public FrontOfficeController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Arrivals = await _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .Include(b => b.BookingRooms).ThenInclude(br => br.Room)
                .Where(b => b.Status == "Confirmed" || b.Status == "Pending")
                .OrderBy(b => b.CheckInDate)
                .ToListAsync();

            ViewBag.InHouse = await _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .Include(b => b.BookingRooms).ThenInclude(br => br.Room)
                .Where(b => b.Status == "CheckedIn")
                .OrderBy(b => b.CheckOutDate)
                .ToListAsync();

            var rooms = await _db.Rooms.Include(r => r.RoomType).Include(r => r.Building).OrderBy(r => r.RoomNumber).ToListAsync();
            return View(rooms);
        }
    }
}
