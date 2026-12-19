using System.Security.Cryptography;
using System.Text;

namespace MoMoMockGateway.Models
{
    public class GatewayOptions
    {
        public string EnvironmentBanner { get; set; } = "MÔI TRƯỜNG MÔ PHỎNG (MOCK MOMO GATEWAY) — KHÔNG DÙNG TRONG PRODUCTION";
        public string PartnerCode { get; set; } = "MOMO_CONGCHUA_SIM";
        public string AccessKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public int DefaultExpireMinutes { get; set; } = 15;
    }

    public class MoMoCreateRequest
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string PartnerName { get; set; } = "Khách sạn Công Chúa 5★";
        public string StoreId { get; set; } = "CongChuaHotel";
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public string OrderInfo { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string IpnUrl { get; set; } = string.Empty;
        public string Lang { get; set; } = "vi";
        public string ExtraData { get; set; } = string.Empty;
        public string RequestType { get; set; } = "captureWallet";
        public string Signature { get; set; } = string.Empty;
        public int? ExpireMinutes { get; set; }
    }

    public class MoMoQueryRequest
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string Lang { get; set; } = "vi";
        public string Signature { get; set; } = string.Empty;
    }

    public class MoMoRefundRequest
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public long TransId { get; set; }
        public string Lang { get; set; } = "vi";
        public string Description { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    public class MoMoIpnPayload
    {
        public string PartnerCode { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string OrderType { get; set; } = "momo_wallet";
        public long TransId { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string PayType { get; set; } = "qr";
        public long ResponseTime { get; set; }
        public string ExtraData { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    public class IpnDeliveryLog
    {
        public DateTime SentAt { get; set; } = DateTime.Now;
        public string TargetUrl { get; set; } = string.Empty;
        public int? HttpStatus { get; set; }
        public string Note { get; set; } = string.Empty;
        public string ResponseSnippet { get; set; } = string.Empty;
    }

    public class MockWalletTransaction
    {
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public string PartnerCode { get; set; } = string.Empty;
        public string PartnerName { get; set; } = "Khách sạn Công Chúa 5★";
        public long Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string IpnUrl { get; set; } = string.Empty;
        public string ExtraData { get; set; } = string.Empty;
        public string RequestType { get; set; } = "captureWallet";
        public long TransId { get; set; }
        public int ResultCode { get; set; } = 1000; // 1000 = Pending / Initiated
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Cancelled, Expired, Refunded
        public string Message { get; set; } = "Giao dịch đã được khởi tạo, đang chờ khách hàng xác nhận trên Ví MoMo.";
        public long RefundedAmount { get; set; }
        public long? LastRefundTransId { get; set; }
        public string? RefundReason { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ExpiresAt { get; set; } = DateTime.Now.AddMinutes(15);
        public DateTime? UpdatedAt { get; set; }
        public List<IpnDeliveryLog> IpnLogs { get; set; } = new();
    }

    public static class MoMoSignatureHelper
    {
        public static string ComputeHmacSha256(string rawData, string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var dataBytes = Encoding.UTF8.GetBytes(rawData);
            using var hmac = new HMACSHA256(keyBytes);
            var hash = hmac.ComputeHash(dataBytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        public static bool FixedTimeEquals(string a, string b)
        {
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
            var ba = Encoding.UTF8.GetBytes(a.Trim().ToLowerInvariant());
            var bb = Encoding.UTF8.GetBytes(b.Trim().ToLowerInvariant());
            return ba.Length == bb.Length && CryptographicOperations.FixedTimeEquals(ba, bb);
        }

        public static string BuildCreateRawSignature(string accessKey, MoMoCreateRequest req)
            => $"accessKey={accessKey}&amount={req.Amount}&extraData={req.ExtraData}&ipnUrl={req.IpnUrl}&orderId={req.OrderId}&orderInfo={req.OrderInfo}&partnerCode={req.PartnerCode}&redirectUrl={req.RedirectUrl}&requestId={req.RequestId}&requestType={req.RequestType}";

        public static string BuildQueryRawSignature(string accessKey, MoMoQueryRequest req)
            => $"accessKey={accessKey}&orderId={req.OrderId}&partnerCode={req.PartnerCode}&requestId={req.RequestId}";

        public static string BuildRefundRawSignature(string accessKey, MoMoRefundRequest req)
            => $"accessKey={accessKey}&amount={req.Amount}&description={req.Description}&orderId={req.OrderId}&partnerCode={req.PartnerCode}&requestId={req.RequestId}&transId={req.TransId}";

        public static string BuildIpnRawSignature(string accessKey, MoMoIpnPayload ipn)
            => $"accessKey={accessKey}&amount={ipn.Amount}&extraData={ipn.ExtraData}&message={ipn.Message}&orderId={ipn.OrderId}&orderInfo={ipn.OrderInfo}&orderType={ipn.OrderType}&partnerCode={ipn.PartnerCode}&payType={ipn.PayType}&requestId={ipn.RequestId}&responseTime={ipn.ResponseTime}&resultCode={ipn.ResultCode}&transId={ipn.TransId}";
    }
}
