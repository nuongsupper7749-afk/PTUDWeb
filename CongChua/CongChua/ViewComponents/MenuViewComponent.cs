using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly CongChuaHotelContext _db;
        public MenuViewComponent(CongChuaHotelContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var settings = await _db.HotelSettings.ToDictionaryAsync(s => s.Key, s => s.Value);
            return View(settings);
        }
    }
}
