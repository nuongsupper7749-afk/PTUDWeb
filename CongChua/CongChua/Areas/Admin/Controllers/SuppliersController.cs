using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class SuppliersController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public SuppliersController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index() =>
            View(await _db.Suppliers.Include(s => s.InventoryItems).OrderBy(s => s.Code).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.Code)) model.Code = "NCC-" + Random.Shared.Next(10, 99);
            _db.Suppliers.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm nhà cung cấp {model.Name}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
