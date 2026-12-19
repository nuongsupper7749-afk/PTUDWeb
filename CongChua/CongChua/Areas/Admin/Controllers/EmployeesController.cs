using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class EmployeesController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public EmployeesController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index(int? departmentId)
        {
            var query = _db.Employees.Include(e => e.Department).AsQueryable();
            if (departmentId.HasValue) query = query.Where(e => e.DepartmentId == departmentId.Value);
            ViewBag.Departments = await _db.Departments.ToListAsync();
            ViewBag.DepartmentId = departmentId;
            return View(await query.OrderBy(e => e.EmployeeCode).ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee model)
        {
            if (string.IsNullOrWhiteSpace(model.FullName))
            {
                TempData["Error"] = "Vui lòng nhập họ tên nhân viên.";
                return RedirectToAction(nameof(Index));
            }
            if (string.IsNullOrWhiteSpace(model.EmployeeCode)) model.EmployeeCode = "NV-" + Random.Shared.Next(100, 999);
            _db.Employees.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Đã thêm nhân sự {model.FullName}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp != null)
            {
                _db.Employees.Remove(emp);
                await _db.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa nhân sự {emp.FullName}.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
