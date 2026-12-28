using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class ToaNhaController : Controller
    {
        private readonly CongChuaContext _db;
        public ToaNhaController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            var list = await _db.ToaNha.Include(b => b.Tangs).Include(b => b.Phongs).OrderBy(b => b.MaCode).ToListAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(ToaNha model)
        {
            if (string.IsNullOrWhiteSpace(model.MaCode) || string.IsNullOrWhiteSpace(model.TenToaNha))
            {
                TempData["Error"] = "Vui lòng nhập mã và tên tòa nhà.";
                return RedirectToAction(nameof(DanhSach));
            }
            _db.ToaNha.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm tòa nhà {model.TenToaNha}.";
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
