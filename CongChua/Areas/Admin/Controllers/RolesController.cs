using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RolesController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public RolesController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.Permissions = await _db.Permissions.OrderBy(p => p.Module).ToListAsync();
            var roles = await _db.Roles
                .Include(r => r.UserRoles)
                .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
                .ToListAsync();
            return View(roles);
        }
    }
}
