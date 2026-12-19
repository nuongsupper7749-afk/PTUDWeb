using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class ServiceViewComponent : ViewComponent
    {
        private readonly CongChuaHotelContext _db;
        public ServiceViewComponent(CongChuaHotelContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 4)
        {
            var services = await _db.Services
                .Where(s => s.IsActive)
                .Take(count)
                .ToListAsync();
            return View(services);
        }
    }
}
