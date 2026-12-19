using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class NewsController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public NewsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index(string? category, string? q)
        {
            var query = _db.NewsPosts.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category) && category != "all")
                query = query.Where(n => n.Category == category);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(n => n.Title.Contains(q) || n.Summary.Contains(q));

            var posts = await query.OrderByDescending(n => n.PublishedAt).ToListAsync();
            ViewBag.Category = category ?? "all";
            ViewBag.Query = q;
            return View(posts);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var post = id.HasValue
                ? await _db.NewsPosts.FirstOrDefaultAsync(n => n.NewsPostId == id.Value)
                : await _db.NewsPosts.OrderByDescending(n => n.PublishedAt).FirstOrDefaultAsync();

            if (post == null) return NotFound();
            ViewBag.RelatedPosts = await _db.NewsPosts
                .Where(n => n.NewsPostId != post.NewsPostId)
                .OrderByDescending(n => n.PublishedAt)
                .Take(2)
                .ToListAsync();
            return View(post);
        }
    }
}
