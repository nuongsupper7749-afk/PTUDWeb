using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin")]
    public class CaiDatController : Controller
    {
        private readonly CongChuaContext _db;
        public CaiDatController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.TinNhanTroChuyens = await _db.TinNhanLienHe.OrderByDescending(m => m.NgayTao).Take(20).ToListAsync();
            return View(await _db.CaiDatKhachSan.OrderBy(s => s.MaCaiDat).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Luu(Dictionary<string, string> settings)
        {
            foreach (var (key, val) in settings)
            {
                var item = await _db.CaiDatKhachSan.FirstOrDefaultAsync(s => s.Khoa == key);
                if (item != null) item.GiaTri = val?.Trim() ?? "";
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Đã lưu cấu hình hệ thống Khách sạn Công Chúa.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DanhDauDaDoc(int id)
        {
            var msg = await _db.TinNhanLienHe.FindAsync(id);
            if (msg != null)
            {
                msg.DaDoc = true;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
