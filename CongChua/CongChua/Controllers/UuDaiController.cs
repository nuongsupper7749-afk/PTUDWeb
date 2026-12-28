using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class UuDaiController : Controller
    {
        private readonly CongChuaContext _db;

        public UuDaiController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var offers = await _db.UuDai.Where(o => o.HoatDong).OrderBy(o => o.MaUuDai).ToListAsync();
            return View(offers);
        }

        public async Task<IActionResult> ChiTiet(int? id)
        {
            var offer = id.HasValue
                ? await _db.UuDai.FirstOrDefaultAsync(o => o.MaUuDai == id.Value)
                : await _db.UuDai.FirstOrDefaultAsync(o => o.HoatDong);

            if (offer == null) return NotFound();
            return View(offer);
        }
    }
}
