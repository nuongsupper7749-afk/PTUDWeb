using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        private readonly CongChuaHotelContext _db;

        public ApiController(CongChuaHotelContext db) => _db = db;

        [HttpGet("rooms")]
        public async Task<IActionResult> GetRoomTypes()
        {
            var data = await _db.RoomTypes
                .Where(rt => rt.IsActive)
                .Select(rt => new
                {
                    rt.RoomTypeId,
                    rt.Code,
                    rt.Name,
                    rt.Category,
                    rt.BasePrice,
                    rt.WeekendPrice,
                    rt.AreaSqm,
                    rt.MaxAdults,
                    rt.BedType,
                    rt.ViewType,
                    rt.ImageUrl,
                    AvailableCount = rt.Rooms.Count(r => r.IsActive && r.Status == "Available")
                })
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("availability")]
        public async Task<IActionResult> CheckAvailability(DateTime checkin, DateTime checkout)
        {
            if (checkout.Date <= checkin.Date)
                return BadRequest(new { error = "Ngày trả phòng phải sau ngày nhận phòng." });

            var roomTypes = await _db.RoomTypes.Include(r => r.Rooms).Where(r => r.IsActive).ToListAsync();
            var nights = await _db.BookingRoomNights
                .Include(n => n.Booking)
                .Where(n => n.StayDate >= checkin.Date && n.StayDate < checkout.Date
                    && n.Booking != null && n.Booking.Status != "Cancelled" && n.Booking.Status != "CheckedOut")
                .ToListAsync();

            var result = roomTypes.Select(rt =>
            {
                var total = rt.Rooms.Count(r => r.IsActive && r.Status != "Maintenance");
                var maxUsed = 0;
                for (var d = checkin.Date; d < checkout.Date; d = d.AddDays(1))
                    maxUsed = Math.Max(maxUsed, nights.Count(n => n.RoomTypeId == rt.RoomTypeId && n.StayDate.Date == d));
                return new
                {
                    rt.RoomTypeId,
                    rt.Name,
                    rt.BasePrice,
                    Nights = (checkout.Date - checkin.Date).Days,
                    TotalRooms = total,
                    AvailableRooms = Math.Max(0, total - maxUsed)
                };
            });
            return Ok(result);
        }

        [HttpGet("bookings/{code}")]
        public async Task<IActionResult> LookupBooking(string code)
        {
            var b = await _db.Bookings
                .Include(x => x.Guest)
                .Include(x => x.BookingRooms).ThenInclude(br => br.RoomType)
                .FirstOrDefaultAsync(x => x.BookingCode == code);
            if (b == null) return NotFound(new { error = "Không tìm thấy mã đặt phòng." });

            return Ok(new
            {
                b.BookingCode,
                b.Status,
                b.CheckInDate,
                b.CheckOutDate,
                b.TotalAmount,
                GuestName = b.Guest?.FullName,
                Rooms = b.BookingRooms.Select(br => new { br.RoomType?.Name, br.Quantity, br.Nights, br.LineTotal })
            });
        }
    }
}
