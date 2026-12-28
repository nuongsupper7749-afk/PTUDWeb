using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.DichVuHeThong.ThanhToan;
using CongChua.TienIch;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager,Staff")]
    public class DatPhongController : Controller
    {
        private readonly CongChuaContext _db;
        private readonly BoXuLyGiaoDichThanhToan _processor;

        public DatPhongController(CongChuaContext db, BoXuLyGiaoDichThanhToan processor)
        {
            _db = db;
            _processor = processor;
        }

        public async Task<IActionResult> DanhSach(string? q, string? status)
        {
            var query = _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.Phong)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var k = q.Trim().ToLower();
                query = query.Where(b => b.MaCode.ToLower().Contains(k)
                    || (b.KhachHang != null && (b.KhachHang.HoTen.ToLower().Contains(k) || b.KhachHang.SoDienThoai.Contains(k) || b.KhachHang.Email.ToLower().Contains(k))));
            }
            if (!string.IsNullOrWhiteSpace(status) && status != "All")
                query = query.Where(b => b.TrangThai == status);

            ViewBag.Query = q;
            ViewBag.Status = status ?? "All";
            ViewBag.RoomTypes = await _db.LoaiPhong.Where(r => r.HoatDong).OrderBy(r => r.GiaCoBan).ToListAsync();
            return View(await query.OrderByDescending(b => b.NgayTao).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var booking = await _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.Phong)
                .Include(b => b.HoaDons).ThenInclude(i => i.ThanhToans)
                .FirstOrDefaultAsync(b => b.MaDatPhong == id);
            if (booking == null) return NotFound();

            ViewBag.AvailableRooms = await _db.Phong.Include(r => r.LoaiPhong).Where(r => r.HoatDong).OrderBy(r => r.SoPhong).ToListAsync();
            ViewBag.MoMoTransactions = await _db.GiaoDichThanhToan
                .Where(t => t.MaDatPhong == id)
                .OrderByDescending(t => t.NgayTao)
                .ToListAsync();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoanTienMoMo(int transactionId, int bookingId, string? reason, CancellationToken ct)
        {
            var (ok, msg) = await _processor.HoanTienGiaoDichAsync(transactionId, reason, ct);
            if (ok) TempData["Success"] = msg;
            else TempData["Error"] = msg;
            return RedirectToAction(nameof(ChiTiet), new { id = bookingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TaoMoi(string fullName, string email, string phone, int roomTypeId, DateTime checkIn, DateTime checkOut, int quantity = 1, string? source = "Khách lẻ tại quầy", string? specialRequests = null)
        {
            var rt = await _db.LoaiPhong.Include(r => r.Phongs).FirstOrDefaultAsync(r => r.MaLoaiPhong == roomTypeId);
            if (rt == null || checkOut <= checkIn)
            {
                TempData["Error"] = "Thông tin hạng phòng hoặc ngày lưu trú không hợp lệ.";
                return RedirectToAction(nameof(DanhSach));
            }

            var guest = await _db.KhachHang.FirstOrDefaultAsync(g => g.Email.ToLower() == email.Trim().ToLower());
            if (guest == null)
            {
                guest = new KhachHang { HoTen = fullName.Trim(), Email = email.Trim(), SoDienThoai = phone.Trim(), HangThanhVien = "Member" };
                _db.KhachHang.Add(guest);
                await _db.SaveChangesAsync();
            }

            var nights = Math.Max(1, (checkOut.Date - checkIn.Date).Days);
            var sub = rt.GiaCoBan * nights * Math.Max(1, quantity);
            var tax = Math.Round(sub * 0.1m, 0);
            var candidate = rt.Phongs.FirstOrDefault(r => r.TrangThai == "Available");

            var booking = new DatPhong
            {
                MaCode = HamTienIch.TaoMaDatPhong(),
                MaKhachHang = guest.MaKhachHang,
                NgayNhanPhong = checkIn.Date,
                NgayTraPhong = checkOut.Date,
                TamTinh = sub, TienThue = tax, TongTien = sub + tax,
                TrangThai = "Confirmed", NguonDat = source ?? "Khách lẻ tại quầy",
                YeuCauDacBiet = specialRequests
            };
            _db.DatPhong.Add(booking);
            await _db.SaveChangesAsync();

            _db.ChiTietDatPhong.Add(new ChiTietDatPhong
            {
                MaDatPhong = booking.MaDatPhong, MaLoaiPhong = rt.MaLoaiPhong, MaPhong = candidate?.MaPhong,
                SoLuong = Math.Max(1, quantity), SoDem = nights, DonGia = rt.GiaCoBan, ThanhTien = sub
            });
            _db.HoaDon.Add(new HoaDon
            {
                MaCode = HamTienIch.TaoMaHoaDon(), MaDatPhong = booking.MaDatPhong,
                TienPhong = sub, TienThue = tax, TongTien = sub + tax, TrangThai = "Unpaid"
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Đã tạo đơn đặt phòng {booking.MaCode}.";
            return RedirectToAction(nameof(DanhSach));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, string status, int? assignRoomId = null, bool autoRefundMoMo = false, CancellationToken ct = default)
        {
            var booking = await _db.DatPhong
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.Phong)
                .FirstOrDefaultAsync(b => b.MaDatPhong == id);
            if (booking == null) return NotFound();

            booking.TrangThai = status;
            booking.NgayCapNhat = DateTime.Now;

            var br = booking.ChiTietDatPhongs.FirstOrDefault();
            if (br != null && assignRoomId.HasValue)
            {
                br.MaPhong = assignRoomId.Value;
                br.Phong = await _db.Phong.FindAsync(assignRoomId.Value);
            }

            if (br?.Phong != null)
            {
                if (status == "Confirmed") br.Phong.TrangThai = "Reserved";
                else if (status == "CheckedIn") br.Phong.TrangThai = "Occupied";
                else if (status == "CheckedOut")
                {
                    br.Phong.TrangThai = "Dirty";
                    _db.CongViecBuongPhong.Add(new CongViecBuongPhong
                    {
                        MaPhong = br.Phong.MaPhong,
                        NhanVienPhuTrach = br.Phong.NhanVienBuongPhong ?? "Phạm Thị Thu Hà",
                        LoaiCongViec = "Dọn trả phòng",
                        DoUuTien = "Cao",
                        TrangThai = "Chờ dọn",
                        GhiChu = $"Phòng vừa trả từ đơn {booking.MaCode}"
                    });
                }
                else if (status == "Cancelled" && br.Phong.TrangThai == "Reserved") br.Phong.TrangThai = "Available";
            }

            await _db.SaveChangesAsync(ct);

            var refundMsg = string.Empty;
            if (status == "Cancelled" && autoRefundMoMo)
            {
                var momoTxs = await _db.GiaoDichThanhToan
                    .Where(t => t.MaDatPhong == id && t.TrangThai == TrangThaiThanhToan.Completed)
                    .ToListAsync(ct);

                foreach (var tx in momoTxs)
                {
                    var (ok, msg) = await _processor.HoanTienGiaoDichAsync(tx.MaGiaoDichTT, $"Hoàn tiền do hủy đơn {booking.MaCode}", ct);
                    refundMsg += ok ? $" {msg}" : $" [Lỗi hoàn tiền: {msg}]";
                }
            }

            TempData["Success"] = $"Đã cập nhật đơn {booking.MaCode} → {HamTienIch.ThongTinTrangThaiDatPhong(status).Label}.{refundMsg}";
            return RedirectToAction(nameof(DanhSach));
        }
    }
}
