using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Services.Payment;
using CongChua.Utilities;

namespace CongChua.Controllers
{
    public class PaymentController : Controller
    {
        private readonly CongChuaHotelContext _db;
        private readonly IPaymentGatewayService _paymentGateway;
        private readonly PaymentTransactionProcessor _processor;

        public PaymentController(
            CongChuaHotelContext db,
            IPaymentGatewayService paymentGateway,
            PaymentTransactionProcessor processor)
        {
            _db = db;
            _paymentGateway = paymentGateway;
            _processor = processor;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(string type = "booking", string? code = null, int? orderId = null, string? method = null)
        {
            var selectedMethod = string.IsNullOrWhiteSpace(method) ? "VietQR" : method;
            ViewBag.IsMoMoSimulation = _paymentGateway.IsSimulationMode;

            if (string.Equals(type, "service", StringComparison.OrdinalIgnoreCase))
            {
                var order = orderId.HasValue
                    ? await _db.RestaurantOrders.FirstOrDefaultAsync(o => o.RestaurantOrderId == orderId.Value)
                    : await _db.RestaurantOrders.OrderByDescending(o => o.CreatedAt).FirstOrDefaultAsync();

                if (order == null)
                {
                    TempData["Error"] = "Không tìm thấy đơn đặt dịch vụ cần thanh toán cọc.";
                    return RedirectToAction("Dining", "Service");
                }

                var totalEst = order.TotalAmount > 0 ? order.TotalAmount : Math.Max(1000000m, order.GuestsCount * 500000m);
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);

                ViewBag.PaymentType = "service";
                ViewBag.OrderCode = $"SRV-{order.RestaurantOrderId:D5}";
                ViewBag.OrderId = order.RestaurantOrderId;
                ViewBag.CustomerName = order.GuestName;
                ViewBag.CustomerPhone = order.Phone;
                ViewBag.ItemTitle = order.VenueName;
                ViewBag.ItemSubtitle = $"{order.GuestsCount} khách • {order.ReservationTime:dd/MM/yyyy HH:mm}";
                ViewBag.TotalAmount = totalEst;
                ViewBag.AlreadyPaid = order.Status == "Đã đặt cọc" || order.Status == "Đã thanh toán" ? deposit30 : 0m;
                ViewBag.DepositAmount = deposit30;
                ViewBag.SelectedMethod = selectedMethod;
                return View();
            }

            // Default: Room Booking deposit
            var booking = !string.IsNullOrWhiteSpace(code)
                ? await _db.Bookings
                    .Include(b => b.Guest)
                    .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                    .FirstOrDefaultAsync(b => b.BookingCode == code)
                : await _db.Bookings
                    .Include(b => b.Guest)
                    .Include(b => b.BookingRooms).ThenInclude(br => br.RoomType)
                    .OrderByDescending(b => b.CreatedAt)
                    .FirstOrDefaultAsync();

            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy đơn đặt phòng cần thanh toán cọc.";
                return RedirectToAction("Index", "Booking");
            }

            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.BookingId == booking.BookingId);
            var alreadyPaid = invoice?.PaidAmount ?? booking.DepositAmount;
            var remaining = Math.Max(0m, booking.TotalAmount - alreadyPaid);
            var suggestedDeposit = Math.Round(booking.TotalAmount * 0.30m / 1000m) * 1000m;
            if (remaining < suggestedDeposit) suggestedDeposit = remaining;

            var firstRoom = booking.BookingRooms.FirstOrDefault();
            ViewBag.PaymentType = "booking";
            ViewBag.OrderCode = booking.BookingCode;
            ViewBag.BookingId = booking.BookingId;
            ViewBag.CustomerName = booking.Guest?.FullName ?? "Khách lưu trú";
            ViewBag.CustomerPhone = booking.Guest?.Phone ?? "";
            ViewBag.CustomerEmail = booking.Guest?.Email ?? "";
            ViewBag.ItemTitle = firstRoom?.RoomType?.Name ?? "Phòng nghỉ Khách sạn Công Chúa";
            ViewBag.ItemSubtitle = $"{booking.CheckInDate:dd/MM/yyyy} → {booking.CheckOutDate:dd/MM/yyyy} ({firstRoom?.Nights ?? 1} đêm × {firstRoom?.Quantity ?? 1} phòng)";
            ViewBag.TotalAmount = booking.TotalAmount;
            ViewBag.AlreadyPaid = alreadyPaid;
            ViewBag.RemainingAmount = remaining;
            ViewBag.DepositAmount = suggestedDeposit;
            ViewBag.SelectedMethod = selectedMethod;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Process(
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
                var order = await _db.RestaurantOrders.FirstOrDefaultAsync(o => o.RestaurantOrderId == orderId.Value, ct);
                if (order == null)
                {
                    TempData["Error"] = "Đơn dịch vụ không tồn tại.";
                    return RedirectToAction("Dining", "Service");
                }

                var totalEst = order.TotalAmount > 0 ? order.TotalAmount : Math.Max(1000000m, order.GuestsCount * 500000m);
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);
                var payNow = payOption == "full" ? totalEst : deposit30;

                order.TotalAmount = totalEst;
                order.Status = payOption == "full" ? "Đã thanh toán" : "Đã đặt cọc";
                var notePrefix = string.IsNullOrWhiteSpace(order.OrderItems) ? "" : order.OrderItems + " | ";
                order.OrderItems = $"{notePrefix}[Cọc {Function.FormatVnd(payNow)} qua {gwLabel} • Mã GD: {txRef}]";
                if (order.OrderItems.Length > 490) order.OrderItems = order.OrderItems.Substring(0, 490);

                await _db.SaveChangesAsync(ct);

                return RedirectToAction(nameof(Result), new
                {
                    type = "service",
                    code = $"SRV-{order.RestaurantOrderId:D5}",
                    txRef,
                    amount = payNow,
                    total = totalEst,
                    gateway = gwLabel,
                    status = PaymentStatuses.Completed
                });
            }

            // Room Booking payment (VietQR / VNPay / Card)
            var booking = await _db.Bookings
                .Include(b => b.Guest)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode, ct);

            if (booking == null)
            {
                TempData["Error"] = "Không tìm thấy đơn đặt phòng.";
                return RedirectToAction("Index", "Booking");
            }

            var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.BookingId == booking.BookingId, ct);
            if (invoice == null)
            {
                invoice = new Invoice
                {
                    InvoiceCode = Function.GenerateInvoiceCode(),
                    BookingId = booking.BookingId,
                    RoomCharges = booking.SubTotal,
                    ServiceCharges = 0,
                    TaxAmount = booking.TaxAmount,
                    TotalAmount = booking.TotalAmount,
                    PaidAmount = 0,
                    Status = "Unpaid",
                    IssuedAt = DateTime.Now
                };
                _db.Invoices.Add(invoice);
                await _db.SaveChangesAsync(ct);
            }

            var remaining = Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount);
            var deposit30Amt = Math.Round(booking.TotalAmount * 0.30m / 1000m) * 1000m;
            var amountToPay = payOption == "full" ? remaining : Math.Min(remaining, deposit30Amt);

            if (amountToPay > 0)
            {
                _db.Payments.Add(new Payment
                {
                    InvoiceId = invoice.InvoiceId,
                    Amount = amountToPay,
                    PaymentMethod = gwLabel,
                    GatewayName = gateway,
                    TransactionRef = txRef,
                    Status = PaymentStatuses.Completed,
                    PaidAt = DateTime.Now,
                    Notes = payOption == "full"
                        ? $"Thanh toán toàn bộ trực tuyến cho đơn {booking.BookingCode}"
                        : $"Đặt cọc 30% giữ phòng trực tuyến cho đơn {booking.BookingCode}"
                });

                invoice.PaidAmount += amountToPay;
                invoice.Status = invoice.PaidAmount >= invoice.TotalAmount ? "Paid" : "Partial";

                booking.DepositAmount = invoice.PaidAmount;
                booking.PaymentMethod = gwLabel;
                if (booking.Status == "Pending")
                    booking.Status = "Confirmed";

                await _db.SaveChangesAsync(ct);
            }

            return RedirectToAction(nameof(Result), new
            {
                type = "booking",
                code = booking.BookingCode,
                txRef,
                amount = amountToPay,
                total = booking.TotalAmount,
                gateway = gwLabel,
                status = PaymentStatuses.Completed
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
            var redirectUrl = baseUrl != null ? $"{baseUrl}/Payment/MoMoReturn" : null;
            var ipnUrl = baseUrl != null ? $"{baseUrl}/api/payments/momo/ipn" : null;

            PaymentTransaction tx;
            string orderInfo;

            if (string.Equals(paymentType, "service", StringComparison.OrdinalIgnoreCase) && orderId.HasValue)
            {
                var order = await _db.RestaurantOrders.FirstOrDefaultAsync(o => o.RestaurantOrderId == orderId.Value, ct);
                if (order == null)
                {
                    TempData["Error"] = "Đơn dịch vụ không tồn tại.";
                    return RedirectToAction("Dining", "Service");
                }

                var totalEst = order.TotalAmount > 0 ? order.TotalAmount : Math.Max(1000000m, order.GuestsCount * 500000m);
                order.TotalAmount = totalEst;
                var deposit30 = Math.Max(300000m, Math.Round(totalEst * 0.30m / 1000m) * 1000m);
                var payNow = normalizedOption == "full" ? totalEst : deposit30;
                var srvCode = $"SRV-{order.RestaurantOrderId:D5}";

                orderInfo = normalizedOption == "full"
                    ? $"Thanh toan toan bo dich vu {srvCode} - {order.VenueName}"
                    : $"Dat coc 30% dich vu {srvCode} - {order.VenueName}";

                tx = new PaymentTransaction
                {
                    OrderId = momoOrderId,
                    RequestId = requestId,
                    GatewayName = _paymentGateway.GatewayName,
                    TargetType = "Service",
                    RestaurantOrderId = order.RestaurantOrderId,
                    OrderCode = srvCode,
                    PayOption = normalizedOption,
                    Amount = payNow,
                    Status = PaymentStatuses.Pending,
                    ExpiresAt = DateTime.Now.AddMinutes(15),
                    CreatedAt = DateTime.Now
                };
                _db.PaymentTransactions.Add(tx);
                await _db.SaveChangesAsync(ct);
            }
            else
            {
                var booking = await _db.Bookings
                    .Include(b => b.Guest)
                    .FirstOrDefaultAsync(b => b.BookingCode == bookingCode, ct);

                if (booking == null)
                {
                    TempData["Error"] = "Không tìm thấy đơn đặt phòng.";
                    return RedirectToAction("Index", "Booking");
                }

                var invoice = await _db.Invoices.FirstOrDefaultAsync(i => i.BookingId == booking.BookingId, ct);
                if (invoice == null)
                {
                    invoice = new Invoice
                    {
                        InvoiceCode = Function.GenerateInvoiceCode(),
                        BookingId = booking.BookingId,
                        RoomCharges = booking.SubTotal,
                        ServiceCharges = 0,
                        TaxAmount = booking.TaxAmount,
                        TotalAmount = booking.TotalAmount,
                        PaidAmount = 0,
                        Status = "Unpaid",
                        IssuedAt = DateTime.Now
                    };
                    _db.Invoices.Add(invoice);
                    await _db.SaveChangesAsync(ct);
                }

                var remaining = Math.Max(0m, invoice.TotalAmount - invoice.PaidAmount);
                var deposit30Amt = Math.Round(booking.TotalAmount * 0.30m / 1000m) * 1000m;
                var amountToPay = normalizedOption == "full" ? remaining : Math.Min(remaining, deposit30Amt);

                if (amountToPay <= 0)
                {
                    TempData["Success"] = $"Đơn đặt phòng {booking.BookingCode} đã được thanh toán đầy đủ.";
                    return RedirectToAction("Confirmation", "Booking", new { code = booking.BookingCode });
                }

                orderInfo = normalizedOption == "full"
                    ? $"Thanh toan toan bo dat phong {booking.BookingCode}"
                    : $"Dat coc 30% dat phong {booking.BookingCode}";

                // Tạo bản ghi Payment ở trạng thái Pending (KHÔNG cộng PaidAmount trước khi MoMo xác nhận)
                var pendingPayment = new Payment
                {
                    InvoiceId = invoice.InvoiceId,
                    Amount = amountToPay,
                    PaymentMethod = "Ví điện tử MoMo",
                    GatewayName = _paymentGateway.GatewayName,
                    ExternalOrderId = momoOrderId,
                    TransactionRef = momoOrderId,
                    Status = PaymentStatuses.Pending,
                    PaidAt = DateTime.Now,
                    Notes = normalizedOption == "full"
                        ? $"[Chờ Ví MoMo xác nhận] Thanh toán toàn bộ đơn {booking.BookingCode}"
                        : $"[Chờ Ví MoMo xác nhận] Đặt cọc 30% đơn {booking.BookingCode}"
                };
                _db.Payments.Add(pendingPayment);
                await _db.SaveChangesAsync(ct);

                tx = new PaymentTransaction
                {
                    OrderId = momoOrderId,
                    RequestId = requestId,
                    GatewayName = _paymentGateway.GatewayName,
                    TargetType = "Booking",
                    BookingId = booking.BookingId,
                    InvoiceId = invoice.InvoiceId,
                    PaymentId = pendingPayment.PaymentId,
                    OrderCode = booking.BookingCode,
                    PayOption = normalizedOption,
                    Amount = amountToPay,
                    Status = PaymentStatuses.Pending,
                    ExpiresAt = DateTime.Now.AddMinutes(15),
                    CreatedAt = DateTime.Now
                };
                _db.PaymentTransactions.Add(tx);
                await _db.SaveChangesAsync(ct);
            }

            // Gửi yêu cầu khởi tạo giao dịch sang hệ thống Ví điện tử MoMo (External Actor)
            var gatewayResp = await _paymentGateway.CreatePaymentAsync(new CreatePaymentRequest
            {
                OrderId = tx.OrderId,
                RequestId = tx.RequestId,
                Amount = (long)Math.Round(tx.Amount, MidpointRounding.AwayFromZero),
                OrderInfo = orderInfo,
                ExtraData = string.Empty,
                RedirectUrl = redirectUrl,
                IpnUrl = ipnUrl
            }, ct);

            if (!gatewayResp.IsSuccess || string.IsNullOrWhiteSpace(gatewayResp.PayUrl))
            {
                tx.Status = PaymentStatuses.Failed;
                tx.ResultCode = gatewayResp.ResultCode;
                tx.ResultMessage = gatewayResp.Message;
                tx.UpdatedAt = DateTime.Now;

                if (tx.PaymentId.HasValue)
                {
                    var p = await _db.Payments.FindAsync(new object[] { tx.PaymentId.Value }, CancellationToken.None);
                    if (p != null)
                    {
                        p.Status = PaymentStatuses.Failed;
                        p.UpdatedAt = DateTime.Now;
                        p.Notes = $"{p.Notes} | Lỗi khởi tạo Ví MoMo: {gatewayResp.Message}";
                    }
                }
                await _db.SaveChangesAsync(CancellationToken.None);

                TempData["Error"] = gatewayResp.Message;
                return RedirectToAction(nameof(Checkout), new
                {
                    type = paymentType,
                    code = bookingCode,
                    orderId,
                    method = "MoMo"
                });
            }

            tx.PayUrl = gatewayResp.PayUrl;
            tx.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync(ct);

            // Chuyển hướng khách hàng sang giao diện độc lập của Ví điện tử MoMo
            return Redirect(gatewayResp.PayUrl);
        }

        /// <summary>
        /// Return URL khi Ví điện tử MoMo chuyển hướng trình duyệt khách hàng quay lại website khách sạn.
        /// Hệ thống xác thực chữ ký HMAC-SHA256 và đối soát kết quả trước khi hiển thị.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MoMoReturn(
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
            var callback = new PaymentCallbackData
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

            var processResult = await _processor.ProcessCallbackAsync(callback, isIpn: false, ct);
            if (!processResult.Accepted)
            {
                return await RenderTransactionResultAsync(orderId, overrideStatus: PaymentStatuses.Failed, overrideMessage: processResult.Message, ct: ct);
            }

            return RedirectToAction(nameof(TransactionResult), new { orderId });
        }

        [HttpGet]
        public async Task<IActionResult> TransactionResult(string orderId, CancellationToken ct = default)
        {
            return await RenderTransactionResultAsync(orderId, overrideStatus: null, overrideMessage: null, ct: ct);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QueryStatus(string orderId, CancellationToken ct = default)
        {
            var res = await _processor.SyncStatusFromGatewayAsync(orderId, ct);
            if (res.Accepted)
                TempData["Success"] = $"Đã tra cứu trạng thái từ Ví MoMo: {res.Message}";
            else
                TempData["Error"] = res.Message;

            return RedirectToAction(nameof(TransactionResult), new { orderId });
        }

        private async Task<IActionResult> RenderTransactionResultAsync(
            string? orderId,
            string? overrideStatus,
            string? overrideMessage,
            CancellationToken ct)
        {
            var tx = string.IsNullOrWhiteSpace(orderId)
                ? null
                : await _db.PaymentTransactions
                    .Include(t => t.Booking)
                    .Include(t => t.Invoice)
                    .Include(t => t.RestaurantOrder)
                    .FirstOrDefaultAsync(t => t.OrderId == orderId, ct);

            if (tx == null)
            {
                ViewBag.PaymentType = "booking";
                ViewBag.OrderCode = orderId ?? "";
                ViewBag.ExternalOrderId = orderId ?? "";
                ViewBag.TransactionRef = "";
                ViewBag.PaidAmount = 0m;
                ViewBag.TotalAmount = 0m;
                ViewBag.RemainingAmount = 0m;
                ViewBag.Gateway = "Ví điện tử MoMo";
                ViewBag.Status = overrideStatus ?? PaymentStatuses.Failed;
                ViewBag.Message = overrideMessage ?? "Không tìm thấy thông tin giao dịch thanh toán.";
                ViewBag.PaidAt = DateTime.Now;
                ViewBag.IsMoMo = true;
                return View("Result");
            }

            var totalAmount = tx.TargetType == "Service"
                ? (tx.RestaurantOrder?.TotalAmount ?? tx.Amount)
                : (tx.Invoice?.TotalAmount ?? tx.Booking?.TotalAmount ?? tx.Amount);

            var status = overrideStatus ?? tx.Status;
            var paidAmount = status == PaymentStatuses.Completed ? tx.Amount : 0m;
            var remainingAmount = tx.TargetType == "Service"
                ? Math.Max(0m, totalAmount - paidAmount)
                : Math.Max(0m, totalAmount - (tx.Invoice?.PaidAmount ?? 0m));

            ViewBag.PaymentType = tx.TargetType.Equals("Service", StringComparison.OrdinalIgnoreCase) ? "service" : "booking";
            ViewBag.OrderCode = tx.OrderCode;
            ViewBag.ServiceOrderId = tx.RestaurantOrderId;
            ViewBag.ExternalOrderId = tx.OrderId;
            ViewBag.TransactionRef = tx.GatewayTransId ?? tx.OrderId;
            ViewBag.PaidAmount = tx.Amount;
            ViewBag.TotalAmount = totalAmount;
            ViewBag.RemainingAmount = remainingAmount;
            ViewBag.Gateway = "Ví điện tử MoMo";
            ViewBag.Status = status;
            ViewBag.ResultCode = tx.ResultCode;
            ViewBag.Message = overrideMessage ?? tx.ResultMessage ?? "";
            ViewBag.IpnProcessedCount = tx.IpnProcessedCount;
            ViewBag.PaidAt = tx.CompletedAt ?? tx.UpdatedAt ?? tx.CreatedAt;
            ViewBag.IsMoMo = true;
            ViewBag.IsMoMoSimulation = _paymentGateway.IsSimulationMode;
            return View("Result");
        }

        [HttpGet]
        public IActionResult Result(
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
            ViewBag.OrderCode = code;
            ViewBag.TransactionRef = txRef;
            ViewBag.PaidAmount = amount;
            ViewBag.TotalAmount = total;
            ViewBag.RemainingAmount = Math.Max(0m, total - amount);
            ViewBag.Gateway = gateway;
            ViewBag.Status = status;
            ViewBag.Message = message ?? "Giao dịch đã được ghi nhận thành công.";
            ViewBag.PaidAt = DateTime.Now;
            ViewBag.IsMoMo = false;
            return View();
        }
    }
}
