using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class KhoVatTuController : Controller
    {
        private readonly CongChuaContext _db;
        public KhoVatTuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Suppliers = await _db.NhaCungCap.ToListAsync();
            return View(await _db.KhoVatTu.Include(i => i.NhaCungCap).OrderBy(i => i.MaSku).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(KhoVatTu model)
        {
            model.CapNhatCuoi = DateTime.Now;
            _db.KhoVatTu.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm vật tư {model.TenVatTu} vào kho.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DieuChinhTonKho(int id, int delta)
        {
            var item = await _db.KhoVatTu.FindAsync(id);
            if (item != null)
            {
                item.SoLuongTon = Math.Max(0, item.SoLuongTon + delta);
                item.CapNhatCuoi = DateTime.Now;
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã {(delta >= 0 ? "nhập" : "xuất")} {Math.Abs(delta)} {item.DonVi} {item.TenVatTu}.";
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
