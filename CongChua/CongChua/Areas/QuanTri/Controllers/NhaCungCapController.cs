using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class NhaCungCapController : Controller
    {
        private readonly CongChuaContext _db;
        public NhaCungCapController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach() =>
            View(await _db.NhaCungCap.Include(s => s.KhoVatTus).OrderBy(s => s.MaCode).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(NhaCungCap model)
        {
            if (string.IsNullOrWhiteSpace(model.MaCode)) model.MaCode = "NCC-" + Random.Shared.Next(10, 99);
            _db.NhaCungCap.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm nhà cung cấp {model.TenNhaCungCap}.";
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
