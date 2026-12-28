using CongChua.MoHinhXem;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.TienIch;

namespace CongChua.Controllers
{
    public class DatPhongController : Controller
    {
        private readonly CongChuaContext _db;

        public DatPhongController(CongChuaContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> DanhSach(int? roomId, DateTime? checkin, DateTime? checkout, int? adults, int? children, int? roomsCount)
        {
            var ci = checkin.HasValue && checkin.Value.Date >= DateTime.Today ? checkin.Value.Date : DateTime.Today;
            var co = checkout.HasValue && checkout.Value.Date > ci ? checkout.Value.Date : ci.AddDays(2);
            var nights = Math.Max(1, (co - ci).Days);

            var roomTypes = await _db.LoaiPhong
                .Include(rt => rt.Phongs)
                .Where(rt => rt.HoatDong)
                .OrderBy(rt => rt.GiaCoBan)
                .ToListAsync();

            // Đếm số phòng đang bị giữ trong khoảng ngày [ci, co)
            var overlappingNights = await _db.DemDatPhong
                .Include(n => n.DatPhong)
                .Where(n => n.NgayLuuTru >= ci && n.NgayLuuTru < co
                    && n.DatPhong != null
                    && n.DatPhong.TrangThai != "Cancelled"
                    && n.DatPhong.TrangThai != "CheckedOut")
                .ToListAsync();

            var availableList = new List<MoHinhLoaiPhongTrong>();
            foreach (var rt in roomTypes)
            {
                var totalActive = rt.Phongs.Count(r => r.HoatDong && r.TrangThai != "Maintenance");
                var maxBookedOnAnyNight = 0;
                for (var d = ci; d < co; d = d.AddDays(1))
                {
                    var booked = overlappingNights.Count(n => n.MaLoaiPhong == rt.MaLoaiPhong && n.NgayLuuTru.Date == d);
                    if (booked > maxBookedOnAnyNight) maxBookedOnAnyNight = booked;
                }
                var available = Math.Max(0, totalActive - maxBookedOnAnyNight);
                availableList.Add(new MoHinhLoaiPhongTrong
                {
                    LoaiPhong = rt,
                    TotalPhysicalRooms = totalActive,
                    AvailableRooms = available,
                    Nights = nights,
                    EstimatedTotal = rt.GiaCoBan * nights * 1.1m
                });
            }

            var vm = new MoHinhTimKiemDatPhong
            {
                CheckIn = ci,
                CheckOut = co,
                Adults = Math.Clamp(adults ?? 2, 1, 10),
                Children = Math.Clamp(children ?? 0, 0, 8),
                SelectedRoomTypeId = roomId ?? roomTypes.FirstOrDefault()?.MaLoaiPhong,
                RoomsCount = Math.Clamp(roomsCount ?? 1, 1, 5),
                AvailableRoomTypes = availableList
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ThongTinKhach(int? roomTypeId, DateTime? checkin, DateTime? checkout, int roomsCount = 1, int adults = 2, int children = 0)
        {
            var rt = roomTypeId.HasValue
                ? await _db.LoaiPhong.FirstOrDefaultAsync(r => r.MaLoaiPhong == roomTypeId.Value && r.HoatDong)
                : await _db.LoaiPhong.OrderBy(r => r.GiaCoBan).FirstOrDefaultAsync(r => r.HoatDong);

            if (rt == null) return RedirectToAction(nameof(DanhSach));

            var ci = checkin.HasValue && checkin.Value.Date >= DateTime.Today ? checkin.Value.Date : DateTime.Today;
            var co = checkout.HasValue && checkout.Value.Date > ci ? checkout.Value.Date : ci.AddDays(2);

            var vm = new MoHinhGuiDatPhong
            {
                MaLoaiPhong = rt.MaLoaiPhong,
                CheckIn = ci,
                CheckOut = co,
                RoomsCount = Math.Clamp(roomsCount, 1, 5),
                Adults = Math.Clamp(adults, 1, 10),
                Children = Math.Clamp(children, 0, 8)
            };

            // Tự điền thông tin nếu khách đã đăng nhập
            if (User.Identity?.IsAuthenticated == true)
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var guest = await _db.KhachHang.FirstOrDefaultAsync(g => g.Email == email);
                if (guest != null)
                {
                    vm.FullName = guest.HoTen;
                    vm.Email = guest.Email;
                    vm.Phone = guest.SoDienThoai;
                    vm.SoGiayTo = guest.SoGiayTo;
                    vm.QuocTich = guest.QuocTich;
                }
                else
                {
                    vm.FullName = User.FindFirst("FullName")?.Value ?? "";
                    vm.Email = email ?? "";
                }
            }

            ViewBag.LoaiPhong = rt;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThongTinKhach(MoHinhGuiDatPhong vm)
        {
            var rt = await _db.LoaiPhong.Include(r => r.Phongs).FirstOrDefaultAsync(r => r.MaLoaiPhong == vm.MaLoaiPhong && r.HoatDong);
            if (rt == null)
            {
                TempData["Error"] = "Hạng phòng không tồn tại.";
                return RedirectToAction(nameof(DanhSach));
            }

            if (vm.CheckOut.Date <= vm.CheckIn.Date)
                ModelState.AddModelError(nameof(vm.CheckOut), "Ngày trả phòng phải sau ngày nhận phòng.");

            if (!ModelState.IsValid)
            {
                ViewBag.LoaiPhong = rt;
                return View(vm);
            }

            var nights = Math.Max(1, (vm.CheckOut.Date - vm.CheckIn.Date).Days);
            var subTotal = rt.GiaCoBan * nights * vm.RoomsCount;
            var tax = Math.Round(subTotal * 0.1m, 0);
            var total = subTotal + tax;

            // Tìm hoặc tạo hồ sơ Guest
            var guest = await _db.KhachHang.FirstOrDefaultAsync(g => g.Email.ToLower() == vm.Email.Trim().ToLower());
            if (guest == null)
            {
                int? userId = null;
                if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid)) userId = uid;
                guest = new KhachHang
                {
                    MaNguoiDung = userId,
                    HoTen = vm.FullName.Trim(),
                    Email = vm.Email.Trim(),
                    SoDienThoai = vm.Phone.Trim(),
                    SoGiayTo = vm.SoGiayTo?.Trim(),
                    QuocTich = string.IsNullOrWhiteSpace(vm.QuocTich) ? "Việt Nam" : vm.QuocTich.Trim(),
                    HangThanhVien = "Member",
                    DiemTichLuy = 100
                };
                _db.KhachHang.Add(guest);
                await _db.SaveChangesAsync();
            }
            else
            {
                guest.HoTen = vm.FullName.Trim();
                guest.SoDienThoai = vm.Phone.Trim();
                if (!string.IsNullOrWhiteSpace(vm.SoGiayTo)) guest.SoGiayTo = vm.SoGiayTo.Trim();
            }

            // Gán phòng trống nếu có sẵn
            var candidateRoom = rt.Phongs.FirstOrDefault(r => r.HoatDong && r.TrangThai == "Available");

            var booking = new DatPhong
            {
                MaCode = HamTienIch.TaoMaDatPhong(),
                MaKhachHang = guest.MaKhachHang,
                NgayNhanPhong = vm.CheckIn.Date,
                NgayTraPhong = vm.CheckOut.Date,
                SoNguoiLon = vm.Adults,
                SoTreEm = vm.Children,
                TamTinh = subTotal,
                TienThue = tax,
                TongTien = total,
                TienCoc = 0,
                TrangThai = "Pending",
                NguonDat = "Website Trực tiếp",
                PhuongThucThanhToan = vm.PaymentMethod,
                YeuCauDacBiet = vm.YeuCauDacBiet?.Trim(),
                NgayTao = DateTime.Now
            };
            _db.DatPhong.Add(booking);
            await _db.SaveChangesAsync();

            _db.ChiTietDatPhong.Add(new ChiTietDatPhong
            {
                MaDatPhong = booking.MaDatPhong,
                MaLoaiPhong = rt.MaLoaiPhong,
                MaPhong = candidateRoom?.MaPhong,
                SoLuong = vm.RoomsCount,
                SoDem = nights,
                DonGia = rt.GiaCoBan,
                ThanhTien = subTotal
            });

            // Lưu lịch từng đêm để giữ quỹ phòng
            for (var q = 0; q < vm.RoomsCount; q++)
            {
                for (var d = vm.CheckIn.Date; d < vm.CheckOut.Date; d = d.AddDays(1))
                {
                    _db.DemDatPhong.Add(new DemDatPhong
                    {
                        MaDatPhong = booking.MaDatPhong,
                        MaLoaiPhong = rt.MaLoaiPhong,
                        MaPhong = q == 0 ? candidateRoom?.MaPhong : null,
                        NgayLuuTru = d,
                        GiaDem = rt.GiaCoBan
                    });
                }
            }

            // Tạo hóa đơn dự kiến tương ứng
            _db.HoaDon.Add(new HoaDon
            {
                MaCode = HamTienIch.TaoMaHoaDon(),
                MaDatPhong = booking.MaDatPhong,
                TienPhong = subTotal,
                TienDichVu = 0,
                TienThue = tax,
                TongTien = total,
                DaThanhToan = 0,
                TrangThai = "Unpaid",
                NgayXuat = DateTime.Now
            });

            await _db.SaveChangesAsync();

            var gwMethod = vm.PaymentMethod switch
            {
                "Cổng VNPay" => "VNPay",
                "Ví điện tử MoMo" => "MoMo",
                "Thẻ tín dụng" => "Card",
                "Chuyển khoản QR" => "VietQR",
                _ => null
            };

            if (gwMethod != null)
            {
                return RedirectToAction("ThanhToan", "ThanhToan", new { type = "booking", code = booking.MaCode, method = gwMethod });
            }

            TempData["Success"] = $"Đặt phòng thành công! Mã đặt phòng của quý khách là {booking.MaCode}.";
            return RedirectToAction(nameof(XacNhan), new { code = booking.MaCode });
        }

        [HttpGet]
        public async Task<IActionResult> XacNhan(string? code)
        {
            DatPhong? booking = null;
            if (!string.IsNullOrWhiteSpace(code))
            {
                booking = await _db.DatPhong
                    .Include(b => b.KhachHang)
                    .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                    .FirstOrDefaultAsync(b => b.MaCode == code);
            }
            booking ??= await _db.DatPhong
                .Include(b => b.KhachHang)
                .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .OrderByDescending(b => b.NgayTao)
                .FirstOrDefaultAsync();

            return View(booking);
        }
    }
}
