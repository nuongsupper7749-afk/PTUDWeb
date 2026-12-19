using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class InventoryController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public InventoryController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Suppliers = await _db.Suppliers.ToListAsync();
            return View(await _db.Inventories.Include(i => i.Supplier).OrderBy(i => i.Sku).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Inventory model)
        {
            model.LastUpdated = DateTime.Now;
            _db.Inventories.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm vật tư {model.Name} vào kho.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdjustStock(int id, int delta)
        {
            var item = await _db.Inventories.FindAsync(id);
            if (item != null)
            {
                item.QuantityInStock = Math.Max(0, item.QuantityInStock + delta);
                item.LastUpdated = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(delta >= 0 ? "nhập" : "xuất")} {Math.Abs(delta)} {item.Unit} {item.Name}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
