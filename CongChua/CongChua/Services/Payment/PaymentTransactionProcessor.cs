using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Utilities;

namespace CongChua.Services.Payment
{
    /// <summary>
    /// Xử lý nghiệp vụ đối soát kết quả thanh toán từ Ví điện tử MoMo (IPN Callback, Return URL, Query, Refund).
    /// Đảm bảo: xác thực chữ ký, kiểm tra mã đơn hàng & số tiền, chống xử lý trùng lặp (Idempotency).
    /// </summary>
    public class PaymentTransactionProcessor
    {
        private readonly CongChuaHotelContext _db;
        private readonly IPaymentGatewayService _gateway;
        private readonly ILogger<PaymentTransactionProcessor> _logger;

        public PaymentTransactionProcessor(
            CongChuaHotelContext db,
            IPaymentGatewayService gateway,
            ILogger<PaymentTransactionProcessor> logger)
        {
            _db = db;
            _gateway = gateway;
            _logger = logger;
        }

        public async Task<CallbackProcessResult> ProcessCallbackAsync(
            PaymentCallbackData callback,
            bool isIpn,
            CancellationToken ct = default)
        {
            // 1. Xác thực chữ ký giao dịch (Chống giả mạo kết quả thanh toán)
            if (!_gateway.VerifyCallbackSignature(callback))
            {
                _logger.LogWarning("Từ chối callback MoMo do sai chữ ký HMAC. OrderId={OrderId}", callback.OrderId);
                return new CallbackProcessResult
                {
                    Accepted = false,
                    HttpStatusCode = 400,
                    Status = PaymentStatuses.Failed,
                    Message = "Chữ ký giao dịch không hợp lệ (nghi ngờ giả mạo kết quả thanh toán)."
                };
            }

            // 2. Kiểm tra mã đơn hàng giao dịch tồn tại trong CSDL
            var tx = await _db.PaymentTransactions
                .Include(t => t.Booking)
                .Include(t => t.Invoice)
                .Include(t => t.RestaurantOrder)
                .Include(t => t.Payment)
                .FirstOrDefaultAsync(t => t.OrderId == callback.OrderId, ct);

            if (tx == null)
            {
                _logger.LogWarning("Không tìm thấy PaymentTransaction cho OrderId={OrderId}", callback.OrderId);
                return new CallbackProcessResult
                {
                    Accepted = false,
                    HttpStatusCode = 404,
                    Status = PaymentStatuses.Failed,
                    Message = "Không tìm thấy mã giao dịch trên hệ thống khách sạn."
                };
            }

            // 3. Kiểm tra khớp số tiền (Chống sửa đổi số tiền thanh toán)
            var expectedAmount = (long)Math.Round(tx.Amount, MidpointRounding.AwayFromZero);
            if (callback.Amount != expectedAmount)
            {
                _logger.LogWarning(
                    "Sai lệch số tiền giao dịch MoMo! OrderId={OrderId}, Expected={Expected}, Actual={Actual}",
                    tx.OrderId, expectedAmount, callback.Amount);

                return new CallbackProcessResult
                {
                    Accepted = false,
                    HttpStatusCode = 400,
                    Status = tx.Status,
                    OrderCode = tx.OrderCode,
                    TargetType = tx.TargetType,
                    Message = $"Sai lệch số tiền giao dịch (kỳ vọng {expectedAmount:N0} ₫, nhận {callback.Amount:N0} ₫)."
                };
            }

            // 4. Chống xử lý trùng lặp (Idempotency)
            if (tx.Status is PaymentStatuses.Completed or PaymentStatuses.Refunded)
            {
                if (isIpn)
                {
                    tx.IpnProcessedCount += 1;
                    tx.UpdatedAt = DateTime.Now;
                    await _db.SaveChangesAsync(ct);
                }

                return new CallbackProcessResult
                {
                    Accepted = true,
                    AlreadyProcessed = true,
                    HttpStatusCode = 200,
                    Status = tx.Status,
                    OrderCode = tx.OrderCode,
                    TargetType = tx.TargetType,
                    Message = "Giao dịch đã được xử lý trước đó (bỏ qua cập nhật trùng lặp)."
                };
            }

            // 5. Cập nhật trạng thái dựa trên ResultCode hợp lệ từ Ví điện tử MoMo
            var now = DateTime.Now;
            tx.GatewayTransId = callback.TransId > 0 ? callback.TransId.ToString() : tx.GatewayTransId;
            tx.ResultCode = callback.ResultCode;
            tx.ResultMessage = string.IsNullOrWhiteSpace(callback.Message) ? MapResultMessage(callback.ResultCode) : callback.Message;
            tx.UpdatedAt = now;
            if (isIpn) tx.IpnProcessedCount += 1;

            if (callback.ResultCode == 0)
            {
                await ApplySuccessAsync(tx, now, ct);
            }
            else if (callback.ResultCode == 1006)
            {
                ApplyNonSuccess(tx, PaymentStatuses.Cancelled, now);
            }
            else if (callback.ResultCode == 1000)
            {
                tx.Status = PaymentStatuses.Pending;
            }
            else
            {
                // Bao gồm 1001 (thất bại), 1005 (hết hạn), v.v.
                ApplyNonSuccess(tx, PaymentStatuses.Failed, now);
            }

            await _db.SaveChangesAsync(ct);

            return new CallbackProcessResult
            {
                Accepted = true,
                AlreadyProcessed = false,
                HttpStatusCode = 200,
                Status = tx.Status,
                OrderCode = tx.OrderCode,
                TargetType = tx.TargetType,
                Message = tx.ResultMessage ?? "Đã cập nhật trạng thái giao dịch."
            };
        }

        public async Task<CallbackProcessResult> SyncStatusFromGatewayAsync(string orderId, CancellationToken ct = default)
        {
            var tx = await _db.PaymentTransactions
                .Include(t => t.Booking)
                .Include(t => t.Invoice)
                .Include(t => t.RestaurantOrder)
                .Include(t => t.Payment)
                .FirstOrDefaultAsync(t => t.OrderId == orderId, ct);

            if (tx == null)
            {
                return new CallbackProcessResult
                {
                    Accepted = false,
                    HttpStatusCode = 404,
                    Status = PaymentStatuses.Failed,
                    Message = "Không tìm thấy giao dịch cần tra cứu."
                };
            }

            var queryResp = await _gateway.QueryTransactionStatusAsync(new PaymentQueryRequest
            {
                OrderId = tx.OrderId,
                RequestId = $"QRY-{DateTime.Now:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}"
            }, ct);

            if (!queryResp.IsReachable)
            {
                return new CallbackProcessResult
                {
                    Accepted = false,
                    HttpStatusCode = 503,
                    Status = tx.Status,
                    OrderCode = tx.OrderCode,
                    TargetType = tx.TargetType,
                    Message = queryResp.Message
                };
            }

            if (tx.Status is PaymentStatuses.Completed or PaymentStatuses.Refunded)
            {
                return new CallbackProcessResult
                {
                    Accepted = true,
                    AlreadyProcessed = true,
                    HttpStatusCode = 200,
                    Status = tx.Status,
                    OrderCode = tx.OrderCode,
                    TargetType = tx.TargetType,
                    Message = $"Trạng thái hiện tại: {tx.Status}."
                };
            }

            var now = DateTime.Now;
            tx.ResultCode = queryResp.ResultCode;
            tx.ResultMessage = string.IsNullOrWhiteSpace(queryResp.Message) ? MapResultMessage(queryResp.ResultCode) : queryResp.Message;
            if (queryResp.TransId > 0) tx.GatewayTransId = queryResp.TransId.ToString();
            tx.UpdatedAt = now;

            if (queryResp.ResultCode == 0)
            {
                var expectedAmount = (long)Math.Round(tx.Amount, MidpointRounding.AwayFromZero);
                if (queryResp.Amount != expectedAmount)
                {
                    return new CallbackProcessResult
                    {
                        Accepted = false,
                        HttpStatusCode = 400,
                        Status = tx.Status,
                        OrderCode = tx.OrderCode,
                        TargetType = tx.TargetType,
                        Message = "Số tiền tra cứu từ Ví MoMo không khớp với hóa đơn."
                    };
                }
                await ApplySuccessAsync(tx, now, ct);
            }
            else if (queryResp.ResultCode == 1006)
            {
                ApplyNonSuccess(tx, PaymentStatuses.Cancelled, now);
            }
            else if (queryResp.ResultCode == 1000)
            {
                tx.Status = PaymentStatuses.Pending;
            }
            else
            {
                ApplyNonSuccess(tx, PaymentStatuses.Failed, now);
            }

            await _db.SaveChangesAsync(ct);

            return new CallbackProcessResult
            {
                Accepted = true,
                HttpStatusCode = 200,
                Status = tx.Status,
                OrderCode = tx.OrderCode,
                TargetType = tx.TargetType,
                Message = tx.ResultMessage ?? "Đã đồng bộ trạng thái từ Ví MoMo."
            };
        }

        public async Task<(bool Success, string Message)> RefundTransactionAsync(
            int paymentTransactionId,
            string? reason,
            CancellationToken ct = default)
        {
            var tx = await _db.PaymentTransactions
                .Include(t => t.Booking)
                .Include(t => t.Invoice)
                .Include(t => t.RestaurantOrder)
                .Include(t => t.Payment)
                .FirstOrDefaultAsync(t => t.PaymentTransactionId == paymentTransactionId, ct);

            if (tx == null)
                return (false, "Không tìm thấy giao dịch Ví MoMo cần hoàn tiền.");

            if (tx.Status != PaymentStatuses.Completed)
                return (false, $"Chỉ có thể hoàn tiền giao dịch ở trạng thái Completed (hiện tại: {tx.Status}).");

            if (!long.TryParse(tx.GatewayTransId, out var originalTransId) || originalTransId <= 0)
                return (false, "Giao dịch không có mã giao dịch MoMo (TransId) hợp lệ để hoàn tiền.");

            var refundAmount = tx.Amount - tx.RefundAmount;
            if (refundAmount <= 0)
                return (false, "Giao dịch này đã được hoàn tiền toàn bộ trước đó.");

            var refundOrderId = $"RF-{tx.OrderId}-{Random.Shared.Next(100, 999)}";
            var refundReason = string.IsNullOrWhiteSpace(reason)
                ? $"Hoàn tiền hủy đơn {tx.OrderCode}"
                : reason.Trim();

            var resp = await _gateway.RefundTransactionAsync(new PaymentRefundRequest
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
            tx.Status = PaymentStatuses.Refunded;
            tx.RefundAmount += refundAmount;
            tx.RefundTransId = resp.RefundTransId.ToString();
            tx.RefundReason = refundReason;
            tx.RefundedAt = now;
            tx.UpdatedAt = now;
            tx.ResultMessage = $"Đã hoàn tiền {Function.FormatVnd(refundAmount)} qua Ví MoMo (Mã hoàn: {resp.RefundTransId}).";

            if (tx.Payment != null)
            {
                tx.Payment.Status = PaymentStatuses.Refunded;
                tx.Payment.RefundedAmount += refundAmount;
                tx.Payment.RefundTransId = resp.RefundTransId.ToString();
                tx.Payment.UpdatedAt = now;
                tx.Payment.Notes = $"{tx.Payment.Notes} | Hoàn tiền MoMo #{resp.RefundTransId}: {refundReason}";
            }

            if (tx.Invoice != null)
            {
                tx.Invoice.PaidAmount = Math.Max(0m, tx.Invoice.PaidAmount - refundAmount);
                tx.Invoice.Status = tx.Invoice.PaidAmount <= 0
                    ? PaymentStatuses.Refunded
                    : (tx.Invoice.PaidAmount >= tx.Invoice.TotalAmount ? "Paid" : "Partial");
            }

            if (tx.Booking != null)
            {
                tx.Booking.DepositAmount = tx.Invoice?.PaidAmount ?? Math.Max(0m, tx.Booking.DepositAmount - refundAmount);
                tx.Booking.UpdatedAt = now;
            }

            if (tx.RestaurantOrder != null)
            {
                tx.RestaurantOrder.Status = "Đã hoàn tiền";
            }

            await _db.SaveChangesAsync(ct);
            return (true, $"Đã hoàn tiền {Function.FormatVnd(refundAmount)} qua Ví điện tử MoMo thành công (Mã GD hoàn: {resp.RefundTransId}).");
        }

        private async Task ApplySuccessAsync(PaymentTransaction tx, DateTime now, CancellationToken ct)
        {
            tx.Status = PaymentStatuses.Completed;
            tx.CompletedAt = now;

            if (string.Equals(tx.TargetType, "Service", StringComparison.OrdinalIgnoreCase))
            {
                var order = tx.RestaurantOrder ?? (tx.RestaurantOrderId.HasValue
                    ? await _db.RestaurantOrders.FirstOrDefaultAsync(o => o.RestaurantOrderId == tx.RestaurantOrderId.Value, ct)
                    : null);

                if (order != null)
                {
                    order.Status = tx.PayOption == "full" ? "Đã thanh toán" : "Đã đặt cọc";
                    var prefix = string.IsNullOrWhiteSpace(order.OrderItems) ? "" : order.OrderItems + " | ";
                    order.OrderItems = $"{prefix}[MoMo {Function.FormatVnd(tx.Amount)} • Mã GD: {tx.GatewayTransId ?? tx.OrderId}]";
                    if (order.OrderItems.Length > 490) order.OrderItems = order.OrderItems[..490];
                }
                return;
            }

            // Booking payment
            var invoice = tx.Invoice ?? (tx.InvoiceId.HasValue
                ? await _db.Invoices.FirstOrDefaultAsync(i => i.InvoiceId == tx.InvoiceId.Value, ct)
                : null);
            var booking = tx.Booking ?? (tx.BookingId.HasValue
                ? await _db.Bookings.FirstOrDefaultAsync(b => b.BookingId == tx.BookingId.Value, ct)
                : null);

            if (tx.Payment != null)
            {
                tx.Payment.Status = PaymentStatuses.Completed;
                tx.Payment.ExternalTransId = tx.GatewayTransId;
                tx.Payment.TransactionRef = tx.GatewayTransId ?? tx.OrderId;
                tx.Payment.PaidAt = now;
                tx.Payment.UpdatedAt = now;
            }
            else if (invoice != null)
            {
                var payment = new Models.Payment
                {
                    InvoiceId = invoice.InvoiceId,
                    Amount = tx.Amount,
                    PaymentMethod = "Ví điện tử MoMo",
                    GatewayName = tx.GatewayName,
                    ExternalOrderId = tx.OrderId,
                    ExternalTransId = tx.GatewayTransId,
                    TransactionRef = tx.GatewayTransId ?? tx.OrderId,
                    Status = PaymentStatuses.Completed,
                    PaidAt = now,
                    UpdatedAt = now,
                    Notes = tx.PayOption == "full"
                        ? $"Thanh toán toàn bộ qua Ví điện tử MoMo cho đơn {tx.OrderCode}"
                        : $"Đặt cọc 30% qua Ví điện tử MoMo cho đơn {tx.OrderCode}"
                };
                _db.Payments.Add(payment);
                await _db.SaveChangesAsync(ct);
                tx.PaymentId = payment.PaymentId;
            }

            if (invoice != null)
            {
                invoice.PaidAmount += tx.Amount;
                invoice.Status = invoice.PaidAmount >= invoice.TotalAmount ? "Paid" : "Partial";
            }

            if (booking != null)
            {
                booking.DepositAmount = invoice?.PaidAmount ?? (booking.DepositAmount + tx.Amount);
                booking.PaymentMethod = "Ví điện tử MoMo";
                booking.UpdatedAt = now;
                if (booking.Status == "Pending")
                    booking.Status = "Confirmed";
            }
        }

        private static void ApplyNonSuccess(PaymentTransaction tx, string targetStatus, DateTime now)
        {
            tx.Status = targetStatus;
            if (tx.Payment != null)
            {
                tx.Payment.Status = targetStatus;
                tx.Payment.ExternalTransId = tx.GatewayTransId;
                tx.Payment.UpdatedAt = now;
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
