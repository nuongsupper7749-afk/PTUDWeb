using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class TinTucController : Controller
    {
        private readonly CongChuaContext _db;

        public TinTucController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach(string? category, string? q)
        {
            var query = _db.TinTuc.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category) && category != "all")
                query = query.Where(n => n.DanhMuc == category);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(n => n.TieuDe.Contains(q) || n.TomTat.Contains(q));

            var posts = await query.OrderByDescending(n => n.NgayDang).ToListAsync();
            ViewBag.Category = category ?? "all";
            ViewBag.Query = q;
            return View(posts);
        }

        public async Task<IActionResult> ChiTiet(int? id)
        {
            var post = id.HasValue
                ? await _db.TinTuc.FirstOrDefaultAsync(n => n.MaTinTuc == id.Value)
                : await _db.TinTuc.OrderByDescending(n => n.NgayDang).FirstOrDefaultAsync();

            if (post == null) return NotFound();
            ViewBag.RelatedPosts = await _db.TinTuc
                .Where(n => n.MaTinTuc != post.MaTinTuc)
                .OrderByDescending(n => n.NgayDang)
                .Take(2)
                .ToListAsync();
            return View(post);
        }
    }
}
