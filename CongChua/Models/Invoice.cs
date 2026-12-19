using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        [Required, MaxLength(30)]
        public string InvoiceCode { get; set; } = string.Empty;

        public int BookingId { get; set; }
        public decimal RoomCharges { get; set; }
        public decimal ServiceCharges { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }

        /// <summary>Unpaid, Partial, Paid, Refunded</summary>
        [Required, MaxLength(30)]
        public string Status { get; set; } = "Unpaid";

        public DateTime IssuedAt { get; set; } = DateTime.Now;
        public string? Notes { get; set; }

        public Booking? Booking { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
