namespace CongChua.Services.Payment
{
    public static class PaymentStatuses
    {
        public const string Pending = "Pending";
        public const string Completed = "Completed";
        public const string Failed = "Failed";
        public const string Cancelled = "Cancelled";
        public const string Refunded = "Refunded";
    }

    public class CreatePaymentRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string ExtraData { get; set; } = string.Empty;
        public string? RedirectUrl { get; set; }
        public string? IpnUrl { get; set; }
        public int? ExpireMinutes { get; set; }
    }

    public class CreatePaymentResponse
    {
        public bool IsSuccess { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PayUrl { get; set; }
        public string? QrCodeUrl { get; set; }
        public string? Deeplink { get; set; }
        public bool IsConnectionError { get; set; }
    }

    public class PaymentCallbackData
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
        public string PayType { get; set; } = string.Empty;
        public long ResponseTime { get; set; }
        public string ExtraData { get; set; } = string.Empty;
        public string Signature { get; set; } = string.Empty;
    }

    public class PaymentQueryRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
    }

    public class PaymentQueryResponse
    {
        public bool IsReachable { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public long Amount { get; set; }
        public long TransId { get; set; }
        public int ResultCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class PaymentRefundRequest
    {
        public string RefundOrderId { get; set; } = string.Empty;
        public string RequestId { get; set; } = string.Empty;
        public long OriginalTransId { get; set; }
        public long Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class PaymentRefundResponse
    {
        public bool IsSuccess { get; set; }
        public bool IsConnectionError { get; set; }
        public int ResultCode { get; set; }
        public long RefundTransId { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class CallbackProcessResult
    {
        public bool Accepted { get; set; }
        public bool AlreadyProcessed { get; set; }
        public int HttpStatusCode { get; set; } = 200;
        public string Status { get; set; } = PaymentStatuses.Pending;
        public string Message { get; set; } = string.Empty;
        public string? OrderCode { get; set; }
        public string? TargetType { get; set; }
    }
}
