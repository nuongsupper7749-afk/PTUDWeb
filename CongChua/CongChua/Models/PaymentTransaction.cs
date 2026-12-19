using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    /// <summary>
    /// Lưu vết phiên giao dịch giữa Hệ thống Khách sạn Công Chúa và Tác nhân Ví điện tử bên ngoài (MoMo).
    /// Áp dụng cho cả Đặt phòng (Booking) và Đặt dịch vụ (RestaurantOrder), hỗ trợ đặt cọc (deposit) và toàn bộ (full).
    /// </summary>
    public class PaymentTransaction
    {
        public int PaymentTransactionId { get; set; }

        [Required, MaxLength(100)]
        public string OrderId { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string RequestId { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string GatewayName { get; set; } = "MoMo";

        /// <summary>Booking hoặc Service</summary>
        [Required, MaxLength(20)]
        public string TargetType { get; set; } = "Booking";

        public int? BookingId { get; set; }
        public int? InvoiceId { get; set; }
        public int? RestaurantOrderId { get; set; }
        public int? PaymentId { get; set; }

        [Required, MaxLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        /// <summary>deposit hoặc full</summary>
        [Required, MaxLength(20)]
        public string PayOption { get; set; } = "deposit";

        public decimal Amount { get; set; }

        /// <summary>Pending, Completed, Failed, Cancelled, Refunded</summary>
        [Required, MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [MaxLength(1000)]
        public string? PayUrl { get; set; }

        [MaxLength(100)]
        public string? GatewayTransId { get; set; }

        public int? ResultCode { get; set; }

        [MaxLength(500)]
        public string? ResultMessage { get; set; }

        public int IpnProcessedCount { get; set; } = 0;

        [MaxLength(100)]
        public string? RefundTransId { get; set; }

        public decimal RefundAmount { get; set; } = 0m;

        [MaxLength(300)]
        public string? RefundReason { get; set; }

        public DateTime ExpiresAt { get; set; } = DateTime.Now.AddMinutes(15);
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? RefundedAt { get; set; }

        public Booking? Booking { get; set; }
        public Invoice? Invoice { get; set; }
        public RestaurantOrder? RestaurantOrder { get; set; }
        public Payment? Payment { get; set; }
    }
}
