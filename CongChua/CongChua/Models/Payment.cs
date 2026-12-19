using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public decimal Amount { get; set; }

        [Required, MaxLength(60)]
        public string PaymentMethod { get; set; } = "Chuyển khoản QR";

        [MaxLength(80)]
        public string? TransactionRef { get; set; }

        /// <summary>Pending, Completed, Failed, Cancelled, Refunded</summary>
        [MaxLength(30)]
        public string Status { get; set; } = "Completed";

        [MaxLength(50)]
        public string? GatewayName { get; set; }

        [MaxLength(100)]
        public string? ExternalOrderId { get; set; }

        [MaxLength(100)]
        public string? ExternalTransId { get; set; }

        [MaxLength(100)]
        public string? RefundTransId { get; set; }

        public decimal RefundedAmount { get; set; } = 0m;

        public DateTime PaidAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public string? Notes { get; set; }

        public Invoice? Invoice { get; set; }
    }
}
