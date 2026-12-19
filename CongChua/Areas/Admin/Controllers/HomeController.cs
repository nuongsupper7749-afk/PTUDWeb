using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class HomeController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public HomeController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var rooms = await _db.Rooms.Include(r => r.RoomType).Include(r => r.Building).OrderBy(r => r.RoomNumber).ToListAsync();
            var bookings = await _db.Bookings
                .Include(b => b.Guest)
                .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
            var invoices = await _db.Invoices.ToListAsync();

            var revenueByType = await _db.BookingRooms
                .Include(br => br.RoomType)
                .Include(br => br.Booking)
                .Where(br => br.Booking != null && br.Booking.Status != "Cancelled")
                .GroupBy(br => br.RoomType != null ? br.RoomType.Name : "Khác")
                .Select(g => new { Label = g.Key, Total = g.Sum(x => x.LineTotal) })
                .ToListAsync();

            var vm = new AdminDashboardVm
            {
                TotalRooms = rooms.Count,
                AvailableRooms = rooms.Count(r => r.Status == "Available"),
                OccupiedRooms = rooms.Count(r => r.Status == "Occupied"),
                DirtyOrMaintenanceRooms = rooms.Count(r => r.Status is "Dirty" or "Cleaning" or "Maintenance"),
                TotalBookings = bookings.Count,
                PendingBookings = bookings.Count(b => b.Status == "Pending"),
                ConfirmedBookings = bookings.Count(b => b.Status == "Confirmed"),
                CheckedInBookings = bookings.Count(b => b.Status == "CheckedIn"),
                TotalGuests = await _db.Guests.CountAsync(),
                TotalEmployees = await _db.Employees.CountAsync(),
                UnreadMessages = await _db.ContactMessages.CountAsync(m => !m.IsRead),
                OpenMaintenance = await _db.MaintenanceRequests.CountAsync(m => m.Status != "Hoàn thành"),
                TotalRevenue = invoices.Sum(i => i.TotalAmount),
                PaidRevenue = invoices.Sum(i => i.PaidAmount),
                RecentBookings = bookings.Take(8).ToList(),
                Rooms = rooms,
                ChartLabels = revenueByType.Select(x => x.Label).ToList(),
                ChartRevenues = revenueByType.Select(x => x.Total).ToList()
            };
            return View(vm);
        }
    }
}
