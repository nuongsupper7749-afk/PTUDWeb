using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class OfferController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public OfferController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var offers = await _db.Offers.Where(o => o.IsActive).OrderBy(o => o.OfferId).ToListAsync();
            return View(offers);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var offer = id.HasValue
                ? await _db.Offers.FirstOrDefaultAsync(o => o.OfferId == id.Value)
                : await _db.Offers.FirstOrDefaultAsync(o => o.IsActive);

            if (offer == null) return NotFound();
            return View(offer);
        }
    }
}
