using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.DichVuHeThong.ThanhToan;
using CongChua.TienIch;

namespace CongChua.Controllers
{
    public class ThanhToanController : Controller
    {
        private readonly CongChuaContext _db;
        private readonly IDichVuCongThanhToan _paymentGateway;
        private readonly BoXuLyGiaoDichThanhToan _processor;

        public ThanhToanController(
            CongChuaContext db,
            IDichVuCongThanhToan paymentGateway,
            BoXuLyGiaoDichThanhToan processor)
        {
            _db = db;
            _paymentGateway = paymentGateway;
            _processor = processor;
        }

        [HttpGet]
        public async Task<IActionResult> ThanhToan(string type = "booking", string? code = null, int? orderId = null, string? method = null)
        {
            var selectedMethod = string.IsNullOrWhiteSpace(method) ? "VietQR" : method;
            ViewBag.IsMoMoSimulation = _paymentGateway.IsSimulationMode;

            if (string.Equals(type, "service", StringComparison.OrdinalIgnoreCase))
            {
                var order = orderId.HasValue
                    ? await _db.DonNhaHang.FirstOrDefaultAsync(o => o.MaDonNhaHang == orderId.Value)
                    : await _db.DonNhaHang.OrderByDescending(o => o.NgayTao).FirstOrDefaultAsync();

                if (order == null)
                {
                    TempData["Error"] = "Không tìm thấy đơn đặt dịch vụ cần thanh toán cọc.";
                    return RedirectToAction("AmThuc", "DichVu");
                }

                var totalEst = order.TongTien > 0 ? order.TongTien : Math.Max(1000000m, order.SoKhach * 500000m);
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);

                ViewBag.PaymentType = "service";
                ViewBag.MaDonHang = $"SRV-{order.MaDonNhaHang:D5}";
                ViewBag.OrderId = order.MaDonNhaHang;
                ViewBag.TenKhach = order.TenKhach;
                ViewBag.SoDienThoai = order.SoDienThoai;
                ViewBag.ItemTitle = order.TenDiaDiem;
                ViewBag.ItemSubtitle = $"{order.SoKhach} khách • {order.ThoiGianDat:dd/MM/yyyy HH:mm}";
                ViewBag.TongTien = totalEst;
                ViewBag.AlreadyPaid = order.TrangThai == "Đã đặt cọc" || order.TrangThai == "Đã thanh toán" ? deposit30 : 0m;
                ViewBag.TienCoc = deposit30;
                ViewBag.SelectedMethod = selectedMethod;
                return View();
            }

            // Default: Room Booking deposit
            var booking = !string.IsNullOrWhiteSpace(code)
                ? await _db.DatPhong
                    .Include(b => b.KhachHang)
                    .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                    .FirstOrDefaultAsync(b => b.MaCode == code)
                : await _db.DatPhong
                    .Include(b => b.KhachHang)
                    .Include(b => b.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                    .OrderByDescending(b => b.NgayTao)
                    .FirstOrDefaultAsync();

            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy đơn đặt phòng cần thanh toán cọc.";
                return RedirectToAction("DanhSach", "DatPhong");
            }

            var invoice = await _db.HoaDon.FirstOrDefaultAsync(i => i.MaDatPhong == booking.MaDatPhong);
            var alreadyPaid = invoice?.DaThanhToan ?? booking.TienCoc;
            var remaining = Math.Max(0m, booking.TongTien - alreadyPaid);
            var suggestedDeposit = Math.Round(booking.TongTien * 0.30m / 1000m) * 1000m;
            if (remaining < suggestedDeposit) suggestedDeposit = remaining;

            var firstRoom = booking.ChiTietDatPhongs.FirstOrDefault();
            ViewBag.PaymentType = "booking";
            ViewBag.MaDonHang = booking.MaCode;
            ViewBag.MaDatPhong = booking.MaDatPhong;
            ViewBag.TenKhach = booking.KhachHang?.HoTen ?? "Khách lưu trú";
            ViewBag.SoDienThoai = booking.KhachHang?.SoDienThoai ?? "";
            ViewBag.EmailKhach = booking.KhachHang?.Email ?? "";
            ViewBag.ItemTitle = firstRoom?.LoaiPhong?.TenLoaiPhong ?? "Phòng nghỉ Khách sạn Công Chúa";
            ViewBag.ItemSubtitle = $"{booking.NgayNhanPhong:dd/MM/yyyy} → {booking.NgayTraPhong:dd/MM/yyyy} ({firstRoom?.SoDem ?? 1} đêm × {firstRoom?.SoLuong ?? 1} phòng)";
            ViewBag.TongTien = booking.TongTien;
            ViewBag.AlreadyPaid = alreadyPaid;
            ViewBag.RemainingAmount = remaining;
            ViewBag.TienCoc = suggestedDeposit;
            ViewBag.SelectedMethod = selectedMethod;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XuLy(
            string paymentType,
            string? bookingCode,
            int? orderId,
            string gateway,
            string payOption,
            string? bankName,
            string? cardLast4,
            CancellationToken ct = default)
        {
            // =====================================================================
            // LUỒNG TÁC NHÂN BÊN NGOÀI: VÍ ĐIỆN TỬ MOMO (KHÔNG TỰ XÁC NHẬN THÀNH CÔNG)
            // =====================================================================
            if (string.Equals(gateway, "MoMo", StringComparison.OrdinalIgnoreCase))
            {
                return await InitiateMoMoPaymentAsync(paymentType, bookingCode, orderId, payOption, ct);
            }

            // Các phương thức thanh toán khác giữ nguyên hoạt động hiện tại
            var gwCode = gateway switch
            {
                "VNPay" => "VNP",
                "Card" => "CARD",
                _ => "VQR"
            };
            var gwLabel = gateway switch
            {
                "VNPay" => string.IsNullOrWhiteSpace(bankName) ? "Cổng VNPay" : $"Cổng VNPay ({bankName})",
                "Card" => string.IsNullOrWhiteSpace(cardLast4) ? "Thẻ Visa/MasterCard" : $"Thẻ Visa/MasterCard (**** {cardLast4})",
                _ => "Chuyển khoản VietQR"
            };
            var txRef = $"{gwCode}-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}";

            if (string.Equals(paymentType, "service", StringComparison.OrdinalIgnoreCase) && orderId.HasValue)
            {
                var order = await _db.DonNhaHang.FirstOrDefaultAsync(o => o.MaDonNhaHang == orderId.Value, ct);
                if (order == null)
                {
                    TempData["Error"] = "Đơn dịch vụ không tồn tại.";
                    return RedirectToAction("AmThuc", "DichVu");
                }

                var totalEst = order.TongTien > 0 ? order.TongTien : Math.Max(1000000m, order.SoKhach * 500000m);
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);
                var payNow = payOption == "full" ? totalEst : deposit30;

                order.TongTien = totalEst;
                order.TrangThai = payOption == "full" ? "Đã thanh toán" : "Đã đặt cọc";
                var notePrefix = string.IsNullOrWhiteSpace(order.DanhSachMon) ? "" : order.DanhSachMon + " | ";
                order.DanhSachMon = $"{notePrefix}[Cọc {HamTienIch.DinhDangTienVnd(payNow)} qua {gwLabel} • Mã GD: {txRef}]";
                if (order.DanhSachMon.Length > 490) order.DanhSachMon = order.DanhSachMon.Substring(0, 490);

                await _db.SaveChangesAsync(ct);

                return RedirectToAction(nameof(KetQua), new
                {
                    type = "service",
                    code = $"SRV-{order.MaDonNhaHang:D5}",
                    txRef,
                    amount = payNow,
                    total = totalEst,
                    gateway = gwLabel,
                    status = TrangThaiThanhToan.Completed
                });
            }

            // Room Booking payment (VietQR / VNPay / Card)
            var booking = await _db.DatPhong
                .Include(b => b.KhachHang)
                .FirstOrDefaultAsync(b => b.MaCode == bookingCode, ct);

            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy đơn đặt phòng.";
                return RedirectToAction("DanhSach", "DatPhong");
            }

            var invoice = await _db.HoaDon.FirstOrDefaultAsync(i => i.MaDatPhong == booking.MaDatPhong, ct);
            if (invoice == null)
            {
                invoice = new HoaDon
                {
                    MaCode = HamTienIch.TaoMaHoaDon(),
                    MaDatPhong = booking.MaDatPhong,
                    TienPhong = booking.TamTinh,
                    TienDichVu = 0,
                    TienThue = booking.TienThue,
                    TongTien = booking.TongTien,
                    DaThanhToan = 0,
                    TrangThai = "Unpaid",
                    NgayXuat = DateTime.Now
                };
                _db.HoaDon.Add(invoice);
                await _db.SaveChangesAsync(ct);
            }

            var remaining = Math.Max(0m, invoice.TongTien - invoice.DaThanhToan);
            var deposit30Amt = Math.Round(booking.TongTien * 0.30m / 1000m) * 1000m;
            var amountToPay = payOption == "full" ? remaining : Math.Min(remaining, deposit30Amt);

            if (amountToPay > 0)
            {
                _db.ThanhToan.Add(new ThanhToan
                {
                    MaHoaDon = invoice.MaHoaDon,
                    SoTien = amountToPay,
                    PhuongThuc = gwLabel,
                    CongThanhToan = gateway,
                    MaGiaoDich = txRef,
                    TrangThai = TrangThaiThanhToan.Completed,
                    NgayThanhToan = DateTime.Now,
                    GhiChu = payOption == "full"
                        ? $"Thanh toán toàn bộ trực tuyến cho đơn {booking.MaCode}"
                        : $"Đặt cọc 30% giữ phòng trực tuyến cho đơn {booking.MaCode}"
                });

                invoice.DaThanhToan += amountToPay;
                invoice.TrangThai = invoice.DaThanhToan >= invoice.TongTien ? "Paid" : "Partial";

                booking.TienCoc = invoice.DaThanhToan;
                booking.PhuongThucThanhToan = gwLabel;
                if (booking.TrangThai == "Pending")
                    booking.TrangThai = "Confirmed";

                await _db.SaveChangesAsync(ct);
            }

            return RedirectToAction(nameof(KetQua), new
            {
                type = "booking",
                code = booking.MaCode,
                txRef,
                amount = amountToPay,
                total = booking.TongTien,
                gateway = gwLabel,
                status = TrangThaiThanhToan.Completed
            });
        }

        private async Task<IActionResult> InitiateMoMoPaymentAsync(
            string paymentType,
            string? bookingCode,
            int? orderId,
            string payOption,
            CancellationToken ct)
        {
            var normalizedOption = string.Equals(payOption, "full", StringComparison.OrdinalIgnoreCase) ? "full" : "deposit";
            var momoOrderId = $"CC-MOMO-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
            var requestId = $"REQ-{momoOrderId}";

            string? baseUrl = Request?.Host.HasValue == true ? $"{Request.Scheme}://{Request.Host}" : null;
            var redirectUrl = baseUrl != null ? $"{baseUrl}/ThanhToan/KetQuaMoMo" : null;
            var ipnUrl = baseUrl != null ? $"{baseUrl}/api/thanh-toan/momo/ipn" : null;

            GiaoDichThanhToan tx;
            string orderInfo;

            if (string.Equals(paymentType, "service", StringComparison.OrdinalIgnoreCase) && orderId.HasValue)
            {
                var order = await _db.DonNhaHang.FirstOrDefaultAsync(o => o.MaDonNhaHang == orderId.Value, ct);
                if (order == null)
                {
                    TempData["Error"] = "Đơn dịch vụ không tồn tại.";
                    return RedirectToAction("AmThuc", "DichVu");
                }

                var totalEst = order.TongTien > 0 ? order.TongTien : Math.Max(1000000m, order.SoKhach * 500000m);
                order.TongTien = totalEst;
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);
                var payNow = normalizedOption == "full" ? totalEst : deposit30;
                var srvCode = $"SRV-{order.MaDonNhaHang:D5}";

                orderInfo = normalizedOption == "full"
                    ? $"Thanh toan toan bo dich vu {srvCode} - {order.TenDiaDiem}"
                    : $"Dat coc 30% dich vu {srvCode} - {order.TenDiaDiem}";

                tx = new GiaoDichThanhToan
                {
                    MaDonGiaoDich = momoOrderId,
                    MaYeuCau = requestId,
                    CongThanhToan = _paymentGateway.GatewayName,
                    LoaiDoiTuong = "Service",
                    MaDonNhaHang = order.MaDonNhaHang,
                    MaDonHang = srvCode,
                    HinhThucThanhToan = normalizedOption,
                    SoTien = payNow,
                    TrangThai = TrangThaiThanhToan.Pending,
                    ThoiGianHetHan = DateTime.Now.AddMinutes(15),
                    NgayTao = DateTime.Now
                };
                _db.GiaoDichThanhToan.Add(tx);
                await _db.SaveChangesAsync(ct);
            }
            else
            {
                var booking = await _db.DatPhong
                    .Include(b => b.KhachHang)
                    .FirstOrDefaultAsync(b => b.MaCode == bookingCode, ct);

                if (booking == null)
                {
                    TempData["Error"] = "Không tìm thấy đơn đặt phòng.";
                    return RedirectToAction("DanhSach", "DatPhong");
                }

                var invoice = await _db.HoaDon.FirstOrDefaultAsync(i => i.MaDatPhong == booking.MaDatPhong, ct);
                if (invoice == null)
                {
                    invoice = new HoaDon
                    {
                        MaCode = HamTienIch.TaoMaHoaDon(),
                        MaDatPhong = booking.MaDatPhong,
                        TienPhong = booking.TamTinh,
                        TienDichVu = 0,
                        TienThue = booking.TienThue,
                        TongTien = booking.TongTien,
                        DaThanhToan = 0,
                        TrangThai = "Unpaid",
                        NgayXuat = DateTime.Now
                    };
                    _db.HoaDon.Add(invoice);
                    await _db.SaveChangesAsync(ct);
                }

                var remaining = Math.Max(0m, invoice.TongTien - invoice.DaThanhToan);
                var deposit30Amt = Math.Round(booking.TongTien * 0.30m / 1000m) * 1000m;
                var amountToPay = normalizedOption == "full" ? remaining : Math.Min(remaining, deposit30Amt);

                if (amountToPay <= 0)
                {
                    TempData["Success"] = $"Đơn đặt phòng {booking.MaCode} đã được thanh toán đầy đủ.";
                    return RedirectToAction("XacNhan", "DatPhong", new { code = booking.MaCode });
                }

                orderInfo = normalizedOption == "full"
                    ? $"Thanh toan toan bo dat phong {booking.MaCode}"
                    : $"Dat coc 30% dat phong {booking.MaCode}";

                // Tạo bản ghi Payment ở trạng thái Pending (KHÔNG cộng PaidAmount trước khi MoMo xác nhận)
                var pendingPayment = new ThanhToan
                {
                    MaHoaDon = invoice.MaHoaDon,
                    SoTien = amountToPay,
                    PhuongThuc = "Ví điện tử MoMo",
                    CongThanhToan = _paymentGateway.GatewayName,
                    MaDonNgoai = momoOrderId,
                    MaGiaoDich = momoOrderId,
                    TrangThai = TrangThaiThanhToan.Pending,
                    NgayThanhToan = DateTime.Now,
                    GhiChu = normalizedOption == "full"
                        ? $"[Chờ Ví MoMo xác nhận] Thanh toán toàn bộ đơn {booking.MaCode}"
                        : $"[Chờ Ví MoMo xác nhận] Đặt cọc 30% đơn {booking.MaCode}"
                };
                _db.ThanhToan.Add(pendingPayment);
                await _db.SaveChangesAsync(ct);

                tx = new GiaoDichThanhToan
                {
                    MaDonGiaoDich = momoOrderId,
                    MaYeuCau = requestId,
                    CongThanhToan = _paymentGateway.GatewayName,
                    LoaiDoiTuong = "Booking",
                    MaDatPhong = booking.MaDatPhong,
                    MaHoaDon = invoice.MaHoaDon,
                    MaThanhToan = pendingPayment.MaThanhToan,
                    MaDonHang = booking.MaCode,
                    HinhThucThanhToan = normalizedOption,
                    SoTien = amountToPay,
                    TrangThai = TrangThaiThanhToan.Pending,
                    ThoiGianHetHan = DateTime.Now.AddMinutes(15),
                    NgayTao = DateTime.Now
                };
                _db.GiaoDichThanhToan.Add(tx);
                await _db.SaveChangesAsync(ct);
            }

            // Gửi yêu cầu khởi tạo giao dịch sang hệ thống Ví điện tử MoMo (External Actor)
            var gatewayResp = await _paymentGateway.TaoGiaoDichThanhToanAsync(new YeuCauTaoThanhToan
            {
                OrderId = tx.MaDonGiaoDich,
                RequestId = tx.MaYeuCau,
                Amount = (long)Math.Round(tx.SoTien, MidpointRounding.AwayFromZero),
                OrderInfo = orderInfo,
                ExtraData = string.Empty,
                RedirectUrl = redirectUrl,
                IpnUrl = ipnUrl
            }, ct);

            if (!gatewayResp.IsSuccess || string.IsNullOrWhiteSpace(gatewayResp.PayUrl))
            {
                tx.TrangThai = TrangThaiThanhToan.Failed;
                tx.MaKetQua = gatewayResp.ResultCode;
                tx.ThongDiepKetQua = gatewayResp.Message;
                tx.NgayCapNhat = DateTime.Now;

                if (tx.MaThanhToan.HasValue)
                {
                    var p = await _db.ThanhToan.FindAsync(new object[] { tx.MaThanhToan.Value }, CancellationToken.None);
                    if (p != null)
                    {
                        p.TrangThai = TrangThaiThanhToan.Failed;
                        p.NgayCapNhat = DateTime.Now;
                        p.GhiChu = $"{p.GhiChu} | Lỗi khởi tạo Ví MoMo: {gatewayResp.Message}";
                    }
                }
                await _db.SaveChangesAsync(CancellationToken.None);

                TempData["Error"] = gatewayResp.Message;
                return RedirectToAction(nameof(ThanhToan), new
                {
                    type = paymentType,
                    code = bookingCode,
                    orderId,
                    method = "MoMo"
                });
            }

            tx.DuongDanThanhToan = gatewayResp.PayUrl;
            tx.NgayCapNhat = DateTime.Now;
            await _db.SaveChangesAsync(ct);

            // Chuyển hướng khách hàng sang giao diện độc lập của Ví điện tử MoMo
            return Redirect(gatewayResp.PayUrl);
        }

        /// <summary>
        /// Return URL khi Ví điện tử MoMo chuyển hướng trình duyệt khách hàng quay lại website khách sạn.
        /// Hệ thống xác thực chữ ký HMAC-SHA256 và đối soát kết quả trước khi hiển thị.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> KetQuaMoMo(
            string partnerCode,
            string orderId,
            string requestId,
            long amount,
            string? orderInfo,
            string? orderType,
            long transId,
            int resultCode,
            string? message,
            string? payType,
            long responseTime,
            string? extraData,
            string signature,
            CancellationToken ct = default)
        {
            var callback = new DuLieuPhanHoiThanhToan
            {
                PartnerCode = partnerCode ?? string.Empty,
                OrderId = orderId ?? string.Empty,
                RequestId = requestId ?? string.Empty,
                Amount = amount,
                OrderInfo = orderInfo ?? string.Empty,
                OrderType = orderType ?? "momo_wallet",
                TransId = transId,
                ResultCode = resultCode,
                Message = message ?? string.Empty,
                PayType = payType ?? string.Empty,
                ResponseTime = responseTime,
                ExtraData = extraData ?? string.Empty,
                Signature = signature ?? string.Empty
            };

            var processResult = await _processor.XuLyPhanHoiAsync(callback, isIpn: false, ct);
            if (!processResult.Accepted)
            {
                return await RenderTransactionResultAsync(orderId, overrideStatus: TrangThaiThanhToan.Failed, overrideMessage: processResult.Message, ct: ct);
            }

            return RedirectToAction(nameof(KetQuaGiaoDich), new { orderId });
        }

        [HttpGet]
        public async Task<IActionResult> KetQuaGiaoDich(string orderId, CancellationToken ct = default)
        {
            return await RenderTransactionResultAsync(orderId, overrideStatus: null, overrideMessage: null, ct: ct);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraCuuTrangThai(string orderId, CancellationToken ct = default)
        {
            var res = await _processor.SyncStatusFromGatewayAsync(orderId, ct);
            if (res.Accepted)
                TempData["Success"] = $"Đã tra cứu trạng thái từ Ví MoMo: {res.Message}";
            else
                TempData["Error"] = res.Message;

            return RedirectToAction(nameof(KetQuaGiaoDich), new { orderId });
        }

        private async Task<IActionResult> RenderTransactionResultAsync(
            string? orderId,
            string? overrideStatus,
            string? overrideMessage,
            CancellationToken ct)
        {
            var tx = string.IsNullOrWhiteSpace(orderId)
                ? null
                : await _db.GiaoDichThanhToan
                    .Include(t => t.DatPhong)
                    .Include(t => t.HoaDon)
                    .Include(t => t.DonNhaHang)
                    .FirstOrDefaultAsync(t => t.MaDonGiaoDich == orderId, ct);

            if (tx == null)
            {
                ViewBag.PaymentType = "booking";
                ViewBag.MaDonHang = orderId ?? "";
                ViewBag.MaDonNgoai = orderId ?? "";
                ViewBag.MaGiaoDich = "";
                ViewBag.DaThanhToan = 0m;
                ViewBag.TongTien = 0m;
                ViewBag.RemainingAmount = 0m;
                ViewBag.Gateway = "Ví điện tử MoMo";
                ViewBag.Status = overrideStatus ?? TrangThaiThanhToan.Failed;
                ViewBag.Message = overrideMessage ?? "Không tìm thấy thông tin giao dịch thanh toán.";
                ViewBag.NgayThanhToan = DateTime.Now;
                ViewBag.IsMoMo = true;
                return View("KetQua");
            }

            var totalAmount = tx.LoaiDoiTuong == "Service"
                ? (tx.DonNhaHang?.TongTien ?? tx.SoTien)
                : (tx.HoaDon?.TongTien ?? tx.DatPhong?.TongTien ?? tx.SoTien);

            var status = overrideStatus ?? tx.TrangThai;
            var paidAmount = status == TrangThaiThanhToan.Completed ? tx.SoTien : 0m;
            var remainingAmount = tx.LoaiDoiTuong == "Service"
                ? Math.Max(0m, totalAmount - paidAmount)
                : Math.Max(0m, totalAmount - (tx.HoaDon?.DaThanhToan ?? 0m));

            ViewBag.PaymentType = tx.LoaiDoiTuong.Equals("Service", StringComparison.OrdinalIgnoreCase) ? "service" : "booking";
            ViewBag.MaDonHang = tx.MaDonHang;
            ViewBag.ServiceOrderId = tx.MaDonNhaHang;
            ViewBag.MaDonNgoai = tx.MaDonGiaoDich;
            ViewBag.MaGiaoDich = tx.MaGiaoDichCong ?? tx.MaDonGiaoDich;
            ViewBag.DaThanhToan = tx.SoTien;
            ViewBag.TongTien = totalAmount;
            ViewBag.RemainingAmount = remainingAmount;
            ViewBag.Gateway = "Ví điện tử MoMo";
            ViewBag.Status = status;
            ViewBag.ResultCode = tx.MaKetQua;
            ViewBag.Message = overrideMessage ?? tx.ThongDiepKetQua ?? "";
            ViewBag.SoLanNhanIPN = tx.SoLanNhanIPN;
            ViewBag.NgayThanhToan = tx.NgayHoanThanh ?? tx.NgayCapNhat ?? tx.NgayTao;
            ViewBag.IsMoMo = true;
            ViewBag.IsMoMoSimulation = _paymentGateway.IsSimulationMode;
            return View("KetQua");
        }

        [HttpGet]
        public IActionResult KetQua(
            string type,
            string code,
            string txRef,
            decimal amount,
            decimal total,
            string gateway,
            string status = "Completed",
            string? message = null)
        {
            ViewBag.PaymentType = type;
            ViewBag.MaDonHang = code;
            ViewBag.MaGiaoDich = txRef;
            ViewBag.DaThanhToan = amount;
            ViewBag.TongTien = total;
            ViewBag.RemainingAmount = Math.Max(0m, total - amount);
            ViewBag.Gateway = gateway;
            ViewBag.Status = status;
            ViewBag.Message = message ?? "Giao dịch đã được ghi nhận thành công.";
            ViewBag.NgayThanhToan = DateTime.Now;
            ViewBag.IsMoMo = false;
            return View();
        }
    }
}
