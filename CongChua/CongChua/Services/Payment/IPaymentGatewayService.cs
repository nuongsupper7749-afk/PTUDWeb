namespace CongChua.Services.Payment
{
    /// <summary>
    /// Giao diện chuẩn giao tiếp giữa Hệ thống Quản lý Khách sạn và Tác nhân Ví điện tử bên ngoài (MoMo).
    /// </summary>
    public interface IPaymentGatewayService
    {
        string GatewayName { get; }
        bool IsSimulationMode { get; }

        /// <summary>Gửi yêu cầu khởi tạo giao dịch thanh toán sang Ví điện tử.</summary>
        Task<CreatePaymentResponse> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken ct = default);

        /// <summary>Xác thực chữ ký HMAC-SHA256 từ IPN Callback hoặc Return URL của Ví điện tử.</summary>
        bool VerifyCallbackSignature(PaymentCallbackData callback);

        /// <summary>Tra cứu trạng thái giao dịch trực tiếp từ Ví điện tử.</summary>
        Task<PaymentQueryResponse> QueryTransactionStatusAsync(PaymentQueryRequest request, CancellationToken ct = default);

        /// <summary>Gửi yêu cầu hoàn tiền sang Ví điện tử khi hủy đặt phòng.</summary>
        Task<PaymentRefundResponse> RefundTransactionAsync(PaymentRefundRequest request, CancellationToken ct = default);

        /// <summary>Tính chữ ký HMAC-SHA256 theo SecretKey hiện tại.</summary>
        string ComputeHmacSha256(string rawData);
    }
}
