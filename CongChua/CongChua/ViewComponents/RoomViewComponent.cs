using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class RoomViewComponent : ViewComponent
    {
        private readonly CongChuaHotelContext _db;
        public RoomViewComponent(CongChuaHotelContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var rooms = await _db.RoomTypes
                .Where(r => r.IsActive)
                .OrderBy(r => r.BasePrice)
                .Take(count)
                .ToListAsync();
            return View(rooms);
        }
    }
}
