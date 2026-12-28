using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.DichVuHeThong.ThanhToan;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class HoaDonController : Controller
    {
        private readonly CongChuaContext _db;
        private readonly BoXuLyGiaoDichThanhToan _processor;

        public HoaDonController(CongChuaContext db, BoXuLyGiaoDichThanhToan processor)
        {
            _db = db;
            _processor = processor;
        }

        public async Task<IActionResult> DanhSach()
        {
            var list = await _db.HoaDon
                .Include(i => i.DatPhong).ThenInclude(b => b!.KhachHang)
                .Include(i => i.ThanhToans)
                .OrderByDescending(i => i.NgayXuat)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var inv = await _db.HoaDon
                .Include(i => i.DatPhong).ThenInclude(b => b!.KhachHang)
                .Include(i => i.DatPhong).ThenInclude(b => b!.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Include(i => i.ThanhToans)
                .FirstOrDefaultAsync(i => i.MaHoaDon == id);
            if (inv == null) return NotFound();
            ViewBag.MoMoTransactions = await _db.GiaoDichThanhToan
                .Where(t => t.MaHoaDon == id)
                .OrderByDescending(t => t.NgayTao)
                .ToListAsync();
            return View(inv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraCuuMoMo(string orderId, int invoiceId, CancellationToken ct)
        {
            var res = await _processor.SyncStatusFromGatewayAsync(orderId, ct);
            if (res.Accepted) TempData["Success"] = $"Tra cứu Ví MoMo ({orderId}): {res.Message}";
            else TempData["Error"] = res.Message;
            return RedirectToAction(nameof(ChiTiet), new { id = invoiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoanTienMoMo(int transactionId, int invoiceId, string? reason, CancellationToken ct)
        {
            var (ok, msg) = await _processor.HoanTienGiaoDichAsync(transactionId, reason, ct);
            if (ok) TempData["Success"] = msg;
            else TempData["Error"] = msg;
            return RedirectToAction(nameof(ChiTiet), new { id = invoiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GhiNhanThanhToan(int invoiceId, decimal amount, string paymentMethod, string? notes)
        {
            var inv = await _db.HoaDon.FindAsync(invoiceId);
            if (inv == null || amount <= 0)
            {
                TempData["Error"] = "Số tiền thanh toán không hợp lệ.";
                return RedirectToAction(nameof(DanhSach));
            }

            _db.ThanhToan.Add(new ThanhToan
            {
                MaHoaDon = invoiceId,
                SoTien = amount,
                PhuongThuc = paymentMethod,
                MaGiaoDich = $"PAY-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
                GhiChu = notes,
                NgayThanhToan = DateTime.Now
            });
            inv.DaThanhToan += amount;
            inv.TrangThai = inv.DaThanhToan >= inv.TongTien ? "Paid" : "Partial";
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã ghi nhận thanh toán {amount:N0} ₫ cho hóa đơn {inv.MaCode}.";
            return RedirectToAction(nameof(ChiTiet), new { id = invoiceId });
        }
    }
}
