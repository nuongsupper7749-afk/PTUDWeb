using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class ThanhPhanDichVuViewComponent : ViewComponent
    {
        private readonly CongChuaContext _db;
        public ThanhPhanDichVuViewComponent(CongChuaContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 4)
        {
            var services = await _db.DichVu
                .Where(s => s.HoatDong)
                .Take(count)
                .ToListAsync();
            return View(services);
        }
    }
}
