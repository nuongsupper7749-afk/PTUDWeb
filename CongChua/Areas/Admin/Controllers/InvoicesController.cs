using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Services.Payment;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class InvoicesController : Controller
    {
        private readonly CongChuaHotelContext _db;
        private readonly PaymentTransactionProcessor _processor;

        public InvoicesController(CongChuaHotelContext db, PaymentTransactionProcessor processor)
        {
            _db = db;
            _processor = processor;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Invoices
                .Include(i => i.Booking).ThenInclude(b => b!.Guest)
                .Include(i => i.Payments)
                .OrderByDescending(i => i.IssuedAt)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var inv = await _db.Invoices
                .Include(i => i.Booking).ThenInclude(b => b!.Guest)
                .Include(i => i.Booking).ThenInclude(b => b!.BookingRooms).ThenInclude(br => br.RoomType)
                .Include(i => i.Payments)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);
            if (inv == null) return NotFound();
            ViewBag.MoMoTransactions = await _db.PaymentTransactions
                .Where(t => t.InvoiceId == id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(inv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QueryMoMo(string orderId, int invoiceId, CancellationToken ct)
        {
            var res = await _processor.SyncStatusFromGatewayAsync(orderId, ct);
            if (res.Accepted) TempData["Success"] = $"Tra cứu Ví MoMo ({orderId}): {res.Message}";
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(Details), new { id = invoiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RefundMoMo(int transactionId, int invoiceId, string? reason, CancellationToken ct)
        {
            var (ok, msg) = await _processor.RefundTransactionAsync(transactionId, reason, ct);
            if (ok) TempData["Success"] = msg;
            else TempData["Error"] = msg;
            return RedirectToAction(nameof(Details), new { id = invoiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordPayment(int invoiceId, decimal amount, string paymentMethod, string? notes)
        {
            var inv = await _db.Invoices.FindAsync(invoiceId);
            if (inv == null || amount <= 0)
            {
                TempData["Error"] = "Số tiền thanh toán không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            _db.Payments.Add(new Payment
            {
                InvoiceId = invoiceId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                TransactionRef = $"PAY-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                Notes = notes,
                PaidAt = DateTime.Now
            });
            inv.PaidAmount += amount;
            inv.Status = inv.PaidAmount >= inv.TotalAmount ? "Paid" : "Partial";
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã ghi nhận thanh toán {amount:N0} ₫ cho hóa đơn {inv.InvoiceCode}.";
            return RedirectToAction(nameof(Details), new { id = invoiceId });
        }
    }
}
