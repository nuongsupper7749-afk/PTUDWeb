using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class AccountingController : Controller
    {
        private readonly CongChuaHotelContext _db;
        public AccountingController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var payments = await _db.Payments
                .Include(p => p.Invoice).ThenInclude(i => i!.Booking).ThenInclude(b => b!.Guest)
                .OrderByDescending(p => p.PaidAt)
                .ToListAsync();
            var employees = await _db.Employees.Include(e => e.Department).ToListAsync();
            var invoices = await _db.Invoices.ToListAsync();

            ViewBag.TotalCollected = payments
                .Where(p => p.Status == "Completed")
                .Sum(p => p.Amount - p.RefundedAmount);
            ViewBag.TotalReceivable = invoices.Sum(i => Math.Max(0, i.TotalAmount - i.PaidAmount));
            ViewBag.MonthlyPayroll = employees.Sum(e => e.BaseSalary);
            ViewBag.Employees = employees;
            return View(payments);
        }
    }
}
