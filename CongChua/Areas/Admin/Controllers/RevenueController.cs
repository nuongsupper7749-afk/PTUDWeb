using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class RevenueController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public RevenueController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var bookings = await _db.Bookings
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .Where(b => b.Status != "Cancelled")
                .ToListAsync();

            ViewBag.TotalRevenue = bookings.Sum(b => b.TotalAmount);
            ViewBag.BookingCount = bookings.Count;
            ViewBag.AvgBookingValue = bookings.Any() ? bookings.Average(b => b.TotalAmount) : 0m;
            ViewBag.BySource = bookings.GroupBy(b => b.Source).Select(g => (g.Key, g.Count(), g.Sum(x => x.TotalAmount))).ToList();
            ViewBag.ByRoomType = bookings.SelectMany(b => b.BookingRooms)
                .GroupBy(br => br.RoomType?.Name ?? "Khác")
                .Select(g => (g.Key, g.Sum(x => x.Quantity), g.Sum(x => x.LineTotal)))
                .OrderByDescending(x => x.Item3)
                .ToList();
            return View();
        }
    }
}
