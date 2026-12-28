using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin")]
    public class VaiTroController : Controller
    {
        private readonly CongChuaContext _db;
        public VaiTroController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.Permissions = await _db.Quyen.OrderBy(p => p.PhanHe).ToListAsync();
            var roles = await _db.VaiTro
                .Include(r => r.NguoiDungVaiTros)
                .Include(r => r.VaiTroQuyens).ThenInclude(rp => rp.Quyen)
                .ToListAsync();
            return View(roles);
        }
    }
}
