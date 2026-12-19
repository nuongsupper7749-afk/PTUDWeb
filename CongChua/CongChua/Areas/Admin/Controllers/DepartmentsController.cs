using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class DepartmentsController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public DepartmentsController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index() =>
            View(await _db.Departments.Include(d => d.Employees).OrderBy(d => d.Code).ToListAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department model)
        {
            if (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Vui lòng nhập mã và tên bộ phận.";
                return RedirectToAction(nameof(Index));
            }
            _db.Departments.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm bộ phận {model.Name}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
