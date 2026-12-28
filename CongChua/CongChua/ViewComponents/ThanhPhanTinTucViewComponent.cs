using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class ThanhPhanTinTucViewComponent : ViewComponent
    {
        private readonly CongChuaContext _db;
        public ThanhPhanTinTucViewComponent(CongChuaContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var news = await _db.TinTuc
                .OrderByDescending(n => n.NgayDang)
                .Take(count)
                .ToListAsync();
            return View(news);
        }
    }
}
