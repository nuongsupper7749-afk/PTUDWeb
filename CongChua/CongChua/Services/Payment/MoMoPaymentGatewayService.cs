using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace CongChua.Services.Payment
{
    /// <summary>
    /// Triển khai giao tiếp HTTP API với Ví điện tử MoMo (hỗ trợ cả MoMo Sandbox thật và MoMoMockGateway độc lập trên localhost).
    /// </summary>
    public class MoMoPaymentGatewayService : IPaymentGatewayService
    {
        private readonly HttpClient _httpClient;
        private readonly MoMoOptions _options;
        private readonly ILogger<MoMoPaymentGatewayService> _logger;

        private static readonly JsonSerializerOptions JsonOpt = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        public MoMoPaymentGatewayService(
            HttpClient httpClient,
            IOptions<MoMoOptions> options,
            ILogger<MoMoPaymentGatewayService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
            _httpClient.Timeout = TimeSpan.FromSeconds(Math.Clamp(_options.TimeoutSeconds, 3, 60));
        }

        public string GatewayName => "MoMo";
        public bool IsSimulationMode => _options.IsSimulation;

        public string ComputeHmacSha256(string rawData)
        {
            var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);
            var dataBytes = Encoding.UTF8.GetBytes(rawData);
            using var hmac = new HMACSHA256(keyBytes);
            return Convert.ToHexString(hmac.ComputeHash(dataBytes)).ToLowerInvariant();
        }

        public async Task<CreatePaymentResponse> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_options.PartnerCode)
                || string.IsNullOrWhiteSpace(_options.AccessKey)
                || string.IsNullOrWhiteSpace(_options.SecretKey))
            {
                return new CreatePaymentResponse
                {
                    IsSuccess = false,
                    ResultCode = -1,
                    Message = "Chưa cấu hình đầy đủ MoMo:PartnerCode, MoMo:AccessKey hoặc MoMo:SecretKey (hãy dùng User Secrets hoặc Biến môi trường)."
                };
            }

            var redirectUrl = string.IsNullOrWhiteSpace(request.RedirectUrl) ? _options.RedirectUrl : request.RedirectUrl;
            var ipnUrl = string.IsNullOrWhiteSpace(request.IpnUrl) ? _options.IpnUrl : request.IpnUrl;
            var extraData = request.ExtraData ?? string.Empty;

            var rawSignature =
                $"accessKey={_options.AccessKey}" +
                $"&amount={request.Amount}" +
                $"&extraData={extraData}" +
                $"&ipnUrl={ipnUrl}" +
                $"&orderId={request.OrderId}" +
                $"&orderInfo={request.OrderInfo}" +
                $"&partnerCode={_options.PartnerCode}" +
                $"&redirectUrl={redirectUrl}" +
                $"&requestId={request.RequestId}" +
                $"&requestType={_options.RequestType}";

            var signature = ComputeHmacSha256(rawSignature);

            var payload = new
            {
                partnerCode = _options.PartnerCode,
                partnerName = _options.PartnerName,
                storeId = _options.StoreId,
                requestId = request.RequestId,
                amount = request.Amount,
                orderId = request.OrderId,
                orderInfo = request.OrderInfo,
                redirectUrl,
                ipnUrl,
                lang = "vi",
                extraData,
                requestType = _options.RequestType,
                signature,
                expireMinutes = request.ExpireMinutes ?? _options.ExpireMinutes
            };

            try
            {
                var url = $"{_options.Endpoint.TrimEnd('/')}/v2/gateway/api/create";
                using var resp = await _httpClient.PostAsJsonAsync(url, payload, JsonOpt, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);

                if (string.IsNullOrWhiteSpace(body))
                {
                    return new CreatePaymentResponse
                    {
                        IsSuccess = false,
                        ResultCode = (int)resp.StatusCode,
                        Message = "Ví điện tử MoMo trả về phản hồi rỗng."
                    };
                }

                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                var resultCode = root.TryGetProperty("resultCode", out var rc) ? rc.GetInt32() : -1;
                var message = root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "" : "";
                var payUrl = root.TryGetProperty("payUrl", out var pu) ? pu.GetString() : null;
                var qrCodeUrl = root.TryGetProperty("qrCodeUrl", out var qr) ? qr.GetString() : null;
                var deeplink = root.TryGetProperty("deeplink", out var dl) ? dl.GetString() : null;

                return new CreatePaymentResponse
                {
                    IsSuccess = resp.IsSuccessStatusCode && resultCode == 0 && !string.IsNullOrWhiteSpace(payUrl),
                    ResultCode = resultCode,
                    Message = string.IsNullOrWhiteSpace(message) ? "Khởi tạo giao dịch thành công." : message,
                    PayUrl = payUrl,
                    QrCodeUrl = qrCodeUrl,
                    Deeplink = deeplink
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "Không thể kết nối đến hệ thống Ví điện tử MoMo tại {Endpoint}", _options.Endpoint);
                return new CreatePaymentResponse
                {
                    IsSuccess = false,
                    IsConnectionError = true,
                    ResultCode = -503,
                    Message = "Không thể kết nối đến hệ thống Ví điện tử MoMo. Vui lòng kiểm tra dịch vụ ví hoặc chọn phương thức thanh toán khác."
                };
            }
        }

        public bool VerifyCallbackSignature(PaymentCallbackData callback)
        {
            if (callback == null
                || string.IsNullOrWhiteSpace(callback.Signature)
                || string.IsNullOrWhiteSpace(_options.AccessKey)
                || string.IsNullOrWhiteSpace(_options.SecretKey))
            {
                return false;
            }

            if (!string.Equals(callback.PartnerCode, _options.PartnerCode, StringComparison.Ordinal))
            {
                return false;
            }

            var rawSignature =
                $"accessKey={_options.AccessKey}" +
                $"&amount={callback.Amount}" +
                $"&extraData={callback.ExtraData ?? string.Empty}" +
                $"&message={callback.Message ?? string.Empty}" +
                $"&orderId={callback.OrderId}" +
                $"&orderInfo={callback.OrderInfo ?? string.Empty}" +
                $"&orderType={callback.OrderType ?? string.Empty}" +
                $"&partnerCode={callback.PartnerCode}" +
                $"&payType={callback.PayType ?? string.Empty}" +
                $"&requestId={callback.RequestId}" +
                $"&responseTime={callback.ResponseTime}" +
                $"&resultCode={callback.ResultCode}" +
                $"&transId={callback.TransId}";

            var expected = ComputeHmacSha256(rawSignature);
            var a = Encoding.UTF8.GetBytes(callback.Signature.Trim().ToLowerInvariant());
            var b = Encoding.UTF8.GetBytes(expected);
            return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
        }

        public async Task<PaymentQueryResponse> QueryTransactionStatusAsync(PaymentQueryRequest request, CancellationToken ct = default)
        {
            var rawSignature =
                $"accessKey={_options.AccessKey}" +
                $"&orderId={request.OrderId}" +
                $"&partnerCode={_options.PartnerCode}" +
                $"&requestId={request.RequestId}";

            var payload = new
            {
                partnerCode = _options.PartnerCode,
                requestId = request.RequestId,
                orderId = request.OrderId,
                lang = "vi",
                signature = ComputeHmacSha256(rawSignature)
            };

            try
            {
                var url = $"{_options.Endpoint.TrimEnd('/')}/v2/gateway/api/query";
                using var resp = await _httpClient.PostAsJsonAsync(url, payload, JsonOpt, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                return new PaymentQueryResponse
                {
                    IsReachable = true,
                    OrderId = request.OrderId,
                    Amount = root.TryGetProperty("amount", out var am) ? am.GetInt64() : 0,
                    TransId = root.TryGetProperty("transId", out var tr) ? tr.GetInt64() : 0,
                    ResultCode = root.TryGetProperty("resultCode", out var rc) ? rc.GetInt32() : -1,
                    Message = root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "" : ""
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "Lỗi tra cứu trạng thái giao dịch {OrderId} từ Ví MoMo", request.OrderId);
                return new PaymentQueryResponse
                {
                    IsReachable = false,
                    OrderId = request.OrderId,
                    ResultCode = -503,
                    Message = "Không thể kết nối đến Ví điện tử MoMo để tra cứu trạng thái."
                };
            }
        }

        public async Task<PaymentRefundResponse> RefundTransactionAsync(PaymentRefundRequest request, CancellationToken ct = default)
        {
            var desc = request.Description ?? string.Empty;
            var rawSignature =
                $"accessKey={_options.AccessKey}" +
                $"&amount={request.Amount}" +
                $"&description={desc}" +
                $"&orderId={request.RefundOrderId}" +
                $"&partnerCode={_options.PartnerCode}" +
                $"&requestId={request.RequestId}" +
                $"&transId={request.OriginalTransId}";

            var payload = new
            {
                partnerCode = _options.PartnerCode,
                orderId = request.RefundOrderId,
                requestId = request.RequestId,
                amount = request.Amount,
                transId = request.OriginalTransId,
                lang = "vi",
                description = desc,
                signature = ComputeHmacSha256(rawSignature)
            };

            try
            {
                var url = $"{_options.Endpoint.TrimEnd('/')}/v2/gateway/api/refund";
                using var resp = await _httpClient.PostAsJsonAsync(url, payload, JsonOpt, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                var resultCode = root.TryGetProperty("resultCode", out var rc) ? rc.GetInt32() : -1;
                var message = root.TryGetProperty("message", out var msg) ? msg.GetString() ?? "" : "";
                var refundTransId = root.TryGetProperty("transId", out var tr) ? tr.GetInt64() : 0;

                return new PaymentRefundResponse
                {
                    IsSuccess = resp.IsSuccessStatusCode && resultCode == 0,
                    ResultCode = resultCode,
                    RefundTransId = refundTransId,
                    Message = message
                };
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                _logger.LogError(ex, "Mất kết nối Ví MoMo khi gửi yêu cầu hoàn tiền TransId={TransId}", request.OriginalTransId);
                return new PaymentRefundResponse
                {
                    IsSuccess = false,
                    IsConnectionError = true,
                    ResultCode = -503,
                    Message = "Không thể kết nối đến Ví điện tử MoMo để xử lý hoàn tiền."
                };
            }
        }
    }
}
