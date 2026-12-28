using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.TienIch;

namespace CongChua.DichVuHeThong.ThanhToan
{
    /// <summary>
    /// Xử lý nghiệp vụ đối soát kết quả thanh toán từ Ví điện tử MoMo (IPN Callback, Return URL, Query, Refund).
    /// Đảm bảo: xác thực chữ ký, kiểm tra mã đơn hàng & số tiền, chống xử lý trùng lặp (Idempotency).
    /// </summary>
    public class BoXuLyGiaoDichThanhToan
    {
        private readonly CongChuaContext _db;
        private readonly IDichVuCongThanhToan _gateway;
        private readonly ILogger<BoXuLyGiaoDichThanhToan> _logger;

        public BoXuLyGiaoDichThanhToan(
            CongChuaContext db,
            IDichVuCongThanhToan gateway,
            ILogger<BoXuLyGiaoDichThanhToan> logger)
        {
            _db = db;
            _gateway = gateway;
            _logger = logger;
        }

        public async Task<KetQuaXuLyPhanHoi> XuLyPhanHoiAsync(
            DuLieuPhanHoiThanhToan callback,
            bool isIpn,
            CancellationToken ct = default)
        {
            // 1. Xác thực chữ ký giao dịch (Chống giả mạo kết quả thanh toán)
            if (!_gateway.XacThucChuKyPhanHoi(callback))
            {
                _logger.LogWarning("Từ chối callback MoMo do sai chữ ký HMAC. OrderId={OrderId}", callback.OrderId);
                return new KetQuaXuLyPhanHoi
                {
                    Accepted = false,
                    HttpStatusCode = 400,
                    Status = TrangThaiThanhToan.Failed,
                    Message = "Chữ ký giao dịch không hợp lệ (nghi ngờ giả mạo kết quả thanh toán)."
                };
            }

            // 2. Kiểm tra mã đơn hàng giao dịch tồn tại trong CSDL
            var tx = await _db.GiaoDichThanhToan
                .Include(t => t.DatPhong)
                .Include(t => t.HoaDon)
                .Include(t => t.DonNhaHang)
                .Include(t => t.ThanhToan)
                .FirstOrDefaultAsync(t => t.MaDonGiaoDich == callback.OrderId, ct);

            if (tx == null)
            {
                _logger.LogWarning("Không tìm thấy PaymentTransaction cho OrderId={OrderId}", callback.OrderId);
                return new KetQuaXuLyPhanHoi
                {
                    Accepted = false,
                    HttpStatusCode = 404,
                    Status = TrangThaiThanhToan.Failed,
                    Message = "Không tìm thấy mã giao dịch trên hệ thống khách sạn."
                };
            }

            // 3. Kiểm tra khớp số tiền (Chống sửa đổi số tiền thanh toán)
            var expectedAmount = (long)Math.Round(tx.SoTien, MidpointRounding.AwayFromZero);
            if (callback.Amount != expectedAmount)
            {
                _logger.LogWarning(
                    "Sai lệch số tiền giao dịch MoMo! OrderId={OrderId}, Expected={Expected}, Actual={Actual}",
                    tx.MaDonGiaoDich, expectedAmount, callback.Amount);

                return new KetQuaXuLyPhanHoi
                {
                    Accepted = false,
                    HttpStatusCode = 400,
                    Status = tx.TrangThai,
                    MaDonHang = tx.MaDonHang,
                    LoaiDoiTuong = tx.LoaiDoiTuong,
                    Message = $"Sai lệch số tiền giao dịch (kỳ vọng {expectedAmount:N0} ₫, nhận {callback.Amount:N0} ₫)."
                };
            }

            // 4. Chống xử lý trùng lặp (Idempotency)
            if (tx.TrangThai is TrangThaiThanhToan.Completed or TrangThaiThanhToan.Refunded)
            {
                if (isIpn)
                {
                    tx.SoLanNhanIPN += 1;
                    tx.NgayCapNhat = DateTime.Now;
                    await _db.SaveChangesAsync(ct);
                }

                return new KetQuaXuLyPhanHoi
                {
                    Accepted = true,
                    AlreadyProcessed = true,
                    HttpStatusCode = 200,
                    Status = tx.TrangThai,
                    MaDonHang = tx.MaDonHang,
                    LoaiDoiTuong = tx.LoaiDoiTuong,
                    Message = "Giao dịch đã được xử lý trước đó (bỏ qua cập nhật trùng lặp)."
                };
            }

            // 5. Cập nhật trạng thái dựa trên ResultCode hợp lệ từ Ví điện tử MoMo
            var now = DateTime.Now;
            tx.MaGiaoDichCong = callback.TransId > 0 ? callback.TransId.ToString() : tx.MaGiaoDichCong;
            tx.MaKetQua = callback.ResultCode;
            tx.ThongDiepKetQua = string.IsNullOrWhiteSpace(callback.Message) ? MapResultMessage(callback.ResultCode) : callback.Message;
            tx.NgayCapNhat = now;
            if (isIpn) tx.SoLanNhanIPN += 1;

            if (callback.ResultCode == 0)
            {
                await ApplySuccessAsync(tx, now, ct);
            }
            else if (callback.ResultCode == 1006)
            {
                ApplyNonSuccess(tx, TrangThaiThanhToan.Cancelled, now);
            }
            else if (callback.ResultCode == 1000)
            {
                tx.TrangThai = TrangThaiThanhToan.Pending;
            }
            else
            {
                // Bao gồm 1001 (thất bại), 1005 (hết hạn), v.v.
                ApplyNonSuccess(tx, TrangThaiThanhToan.Failed, now);
            }

            await _db.SaveChangesAsync(ct);

            return new KetQuaXuLyPhanHoi
            {
                Accepted = true,
                AlreadyProcessed = false,
                HttpStatusCode = 200,
                Status = tx.TrangThai,
                MaDonHang = tx.MaDonHang,
                LoaiDoiTuong = tx.LoaiDoiTuong,
                Message = tx.ThongDiepKetQua ?? "Đã cập nhật trạng thái giao dịch."
            };
        }

        public async Task<KetQuaXuLyPhanHoi> SyncStatusFromGatewayAsync(string orderId, CancellationToken ct = default)
        {
            var tx = await _db.GiaoDichThanhToan
                .Include(t => t.DatPhong)
                .Include(t => t.HoaDon)
                .Include(t => t.DonNhaHang)
                .Include(t => t.ThanhToan)
                .FirstOrDefaultAsync(t => t.MaDonGiaoDich == orderId, ct);

            if (tx == null)
            {
                return new KetQuaXuLyPhanHoi
                {
                    Accepted = false,
                    HttpStatusCode = 404,
                    Status = TrangThaiThanhToan.Failed,
                    Message = "Không tìm thấy giao dịch cần tra cứu."
                };
            }

            var queryResp = await _gateway.TraCuuTrangThaiGiaoDichAsync(new YeuCauTraCuuThanhToan
            {
                OrderId = tx.MaDonGiaoDich,
                RequestId = $"QRY-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}"
            }, ct);

            if (!queryResp.IsReachable)
            {
                return new KetQuaXuLyPhanHoi
                {
                    Accepted = false,
                    HttpStatusCode = 503,
                    Status = tx.TrangThai,
                    MaDonHang = tx.MaDonHang,
                    LoaiDoiTuong = tx.LoaiDoiTuong,
                    Message = queryResp.Message
                };
            }

            if (tx.TrangThai is TrangThaiThanhToan.Completed or TrangThaiThanhToan.Refunded)
            {
                return new KetQuaXuLyPhanHoi
                {
                    Accepted = true,
                    AlreadyProcessed = true,
                    HttpStatusCode = 200,
                    Status = tx.TrangThai,
                    MaDonHang = tx.MaDonHang,
                    LoaiDoiTuong = tx.LoaiDoiTuong,
                    Message = $"Trạng thái hiện tại: {tx.TrangThai}."
                };
            }

            var now = DateTime.Now;
            tx.MaKetQua = queryResp.ResultCode;
            tx.ThongDiepKetQua = string.IsNullOrWhiteSpace(queryResp.Message) ? MapResultMessage(queryResp.ResultCode) : queryResp.Message;
            if (queryResp.TransId > 0) tx.MaGiaoDichCong = queryResp.TransId.ToString();
            tx.NgayCapNhat = now;

            if (queryResp.ResultCode == 0)
            {
                var expectedAmount = (long)Math.Round(tx.SoTien, MidpointRounding.AwayFromZero);
                if (queryResp.Amount != expectedAmount)
                {
                    return new KetQuaXuLyPhanHoi
                    {
                        Accepted = false,
                        HttpStatusCode = 400,
                        Status = tx.TrangThai,
                        MaDonHang = tx.MaDonHang,
                        LoaiDoiTuong = tx.LoaiDoiTuong,
                        Message = "Số tiền tra cứu từ Ví MoMo không khớp với hóa đơn."
                    };
                }
                await ApplySuccessAsync(tx, now, ct);
            }
            else if (queryResp.ResultCode == 1006)
            {
                ApplyNonSuccess(tx, TrangThaiThanhToan.Cancelled, now);
            }
            else if (queryResp.ResultCode == 1000)
            {
                tx.TrangThai = TrangThaiThanhToan.Pending;
            }
            else
            {
                ApplyNonSuccess(tx, TrangThaiThanhToan.Failed, now);
            }

            await _db.SaveChangesAsync(ct);

            return new KetQuaXuLyPhanHoi
            {
                Accepted = true,
                HttpStatusCode = 200,
                Status = tx.TrangThai,
                MaDonHang = tx.MaDonHang,
                LoaiDoiTuong = tx.LoaiDoiTuong,
                Message = tx.ThongDiepKetQua ?? "Đã đồng bộ trạng thái từ Ví MoMo."
            };
        }

        public async Task<(bool Success, string Message)> HoanTienGiaoDichAsync(
            int paymentTransactionId,
            string? reason,
            CancellationToken ct = default)
        {
            var tx = await _db.GiaoDichThanhToan
                .Include(t => t.DatPhong)
                .Include(t => t.HoaDon)
                .Include(t => t.DonNhaHang)
                .Include(t => t.ThanhToan)
                .FirstOrDefaultAsync(t => t.MaGiaoDichTT == paymentTransactionId, ct);

            if (tx == null)
                return (false, "Không tìm thấy giao dịch Ví MoMo cần hoàn tiền.");

            if (tx.TrangThai != TrangThaiThanhToan.Completed)
                return (false, $"Chỉ có thể hoàn tiền giao dịch ở trạng thái Completed (hiện tại: {tx.TrangThai}).");

            if (!long.TryParse(tx.MaGiaoDichCong, out var originalTransId) || originalTransId <= 0)
                return (false, "Giao dịch không có mã giao dịch MoMo (TransId) hợp lệ để hoàn tiền.");

            var refundAmount = tx.SoTien - tx.SoTienHoan;
            if (refundAmount <= 0)
                return (false, "Giao dịch này đã được hoàn tiền toàn bộ trước đó.");

            var refundOrderId = $"RF-{tx.MaDonGiaoDich}-{Random.Shared.Next(100, 999)}";
            var refundReason = string.IsNullOrWhiteSpace(reason)
                ? $"Hoàn tiền hủy đơn {tx.MaDonHang}"
                : reason.Trim();

            var resp = await _gateway.HoanTienGiaoDichAsync(new YeuCauHoanTien
            {
                RefundOrderId = refundOrderId,
                RequestId = refundOrderId,
                OriginalTransId = originalTransId,
                Amount = (long)Math.Round(refundAmount, MidpointRounding.AwayFromZero),
                Description = refundReason
            }, ct);

            if (!resp.IsSuccess)
                return (false, $"Ví MoMo từ chối hoàn tiền: {resp.Message} (Code {resp.ResultCode}).");

            var now = DateTime.Now;
            tx.TrangThai = TrangThaiThanhToan.Refunded;
            tx.SoTienHoan += refundAmount;
            tx.MaGiaoDichHoan = resp.MaGiaoDichHoan.ToString();
            tx.LyDoHoan = refundReason;
            tx.NgayHoanTien = now;
            tx.NgayCapNhat = now;
            tx.ThongDiepKetQua = $"Đã hoàn tiền {HamTienIch.DinhDangTienVnd(refundAmount)} qua Ví MoMo (Mã hoàn: {resp.MaGiaoDichHoan}).";

            if (tx.ThanhToan != null)
            {
                tx.ThanhToan.TrangThai = TrangThaiThanhToan.Refunded;
                tx.ThanhToan.SoTienDaHoan += refundAmount;
                tx.ThanhToan.MaGiaoDichHoan = resp.MaGiaoDichHoan.ToString();
                tx.ThanhToan.NgayCapNhat = now;
                tx.ThanhToan.GhiChu = $"{tx.ThanhToan.GhiChu} | Hoàn tiền MoMo #{resp.MaGiaoDichHoan}: {refundReason}";
            }

            if (tx.HoaDon != null)
            {
                tx.HoaDon.DaThanhToan = Math.Max(0m, tx.HoaDon.DaThanhToan - refundAmount);
                tx.HoaDon.TrangThai = tx.HoaDon.DaThanhToan <= 0
                    ? TrangThaiThanhToan.Refunded
                    : (tx.HoaDon.DaThanhToan >= tx.HoaDon.TongTien ? "Paid" : "Partial");
            }

            if (tx.DatPhong != null)
            {
                tx.DatPhong.TienCoc = tx.HoaDon?.DaThanhToan ?? Math.Max(0m, tx.DatPhong.TienCoc - refundAmount);
                tx.DatPhong.NgayCapNhat = now;
            }

            if (tx.DonNhaHang != null)
            {
                tx.DonNhaHang.TrangThai = "Đã hoàn tiền";
            }

            await _db.SaveChangesAsync(ct);
            return (true, $"Đã hoàn tiền {HamTienIch.DinhDangTienVnd(refundAmount)} qua Ví điện tử MoMo thành công (Mã GD hoàn: {resp.MaGiaoDichHoan}).");
        }

        private async Task ApplySuccessAsync(GiaoDichThanhToan tx, DateTime now, CancellationToken ct)
        {
            tx.TrangThai = TrangThaiThanhToan.Completed;
            tx.NgayHoanThanh = now;

            if (string.Equals(tx.LoaiDoiTuong, "Service", StringComparison.OrdinalIgnoreCase))
            {
                var order = tx.DonNhaHang ?? (tx.MaDonNhaHang.HasValue
                    ? await _db.DonNhaHang.FirstOrDefaultAsync(o => o.MaDonNhaHang == tx.MaDonNhaHang.Value, ct)
                    : null);

                if (order != null)
                {
                    order.TrangThai = tx.HinhThucThanhToan == "full" ? "Đã thanh toán" : "Đã đặt cọc";
                    var prefix = string.IsNullOrWhiteSpace(order.DanhSachMon) ? "" : order.DanhSachMon + " | ";
                    order.DanhSachMon = $"{prefix}[MoMo {HamTienIch.DinhDangTienVnd(tx.SoTien)} • Mã GD: {tx.MaGiaoDichCong ?? tx.MaDonGiaoDich}]";
                    if (order.DanhSachMon.Length > 490) order.DanhSachMon = order.DanhSachMon[..490];
                }
                return;
            }

            // Booking payment
            var invoice = tx.HoaDon ?? (tx.MaHoaDon.HasValue
                ? await _db.HoaDon.FirstOrDefaultAsync(i => i.MaHoaDon == tx.MaHoaDon.Value, ct)
                : null);
            var booking = tx.DatPhong ?? (tx.MaDatPhong.HasValue
                ? await _db.DatPhong.FirstOrDefaultAsync(b => b.MaDatPhong == tx.MaDatPhong.Value, ct)
                : null);

            if (tx.ThanhToan != null)
            {
                tx.ThanhToan.TrangThai = TrangThaiThanhToan.Completed;
                tx.ThanhToan.MaGiaoDichNgoai = tx.MaGiaoDichCong;
                tx.ThanhToan.MaGiaoDich = tx.MaGiaoDichCong ?? tx.MaDonGiaoDich;
                tx.ThanhToan.NgayThanhToan = now;
                tx.ThanhToan.NgayCapNhat = now;
            }
            else if (invoice != null)
            {
                var payment = new Models.ThanhToan
                {
                    MaHoaDon = invoice.MaHoaDon,
                    SoTien = tx.SoTien,
                    PhuongThuc = "Ví điện tử MoMo",
                    CongThanhToan = tx.CongThanhToan,
                    MaDonNgoai = tx.MaDonGiaoDich,
                    MaGiaoDichNgoai = tx.MaGiaoDichCong,
                    MaGiaoDich = tx.MaGiaoDichCong ?? tx.MaDonGiaoDich,
                    TrangThai = TrangThaiThanhToan.Completed,
                    NgayThanhToan = now,
                    NgayCapNhat = now,
                    GhiChu = tx.HinhThucThanhToan == "full"
                        ? $"Thanh toán toàn bộ qua Ví điện tử MoMo cho đơn {tx.MaDonHang}"
                        : $"Đặt cọc 30% qua Ví điện tử MoMo cho đơn {tx.MaDonHang}"
                };
                _db.ThanhToan.Add(payment);
                await _db.SaveChangesAsync(ct);
                tx.MaThanhToan = payment.MaThanhToan;
            }

            if (invoice != null)
            {
                invoice.DaThanhToan += tx.SoTien;
                invoice.TrangThai = invoice.DaThanhToan >= invoice.TongTien ? "Paid" : "Partial";
            }

            if (booking != null)
            {
                booking.TienCoc = invoice?.DaThanhToan ?? (booking.TienCoc + tx.SoTien);
                booking.PhuongThucThanhToan = "Ví điện tử MoMo";
                booking.NgayCapNhat = now;
                if (booking.TrangThai == "Pending")
                    booking.TrangThai = "Confirmed";
            }
        }

        private static void ApplyNonSuccess(GiaoDichThanhToan tx, string targetStatus, DateTime now)
        {
            tx.TrangThai = targetStatus;
            if (tx.ThanhToan != null)
            {
                tx.ThanhToan.TrangThai = targetStatus;
                tx.ThanhToan.MaGiaoDichNgoai = tx.MaGiaoDichCong;
                tx.ThanhToan.NgayCapNhat = now;
            }
        }

        private static string MapResultMessage(int resultCode) => resultCode switch
        {
            0 => "Giao dịch thành công.",
            1000 => "Giao dịch đang chờ khách hàng xác nhận trên Ví MoMo.",
            1001 => "Thanh toán thất bại do tài khoản người dùng không đủ tiền hoặc lỗi ví.",
            1005 => "Giao dịch đã hết hạn thanh toán.",
            1006 => "Khách hàng đã hủy giao dịch trên Ví MoMo.",
            _ => $"Giao dịch không thành công (Mã lỗi MoMo: {resultCode})."
        };
    }
}
