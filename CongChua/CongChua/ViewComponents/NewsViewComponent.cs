using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class NewsViewComponent : ViewComponent
    {
        private readonly CongChuaHotelContext _db;
        public NewsViewComponent(CongChuaHotelContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var news = await _db.NewsPosts
                .OrderByDescending(n => n.PublishedAt)
                .Take(count)
                .ToListAsync();
            return View(news);
        }
    }
}
