using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [Required, MaxLength(30)]
        public string BookingCode { get; set; } = string.Empty;

        public int GuestId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int Adults { get; set; } = 2;
        public int Children { get; set; } = 0;

        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DepositAmount { get; set; }

        /// <summary>Pending, Confirmed, CheckedIn, CheckedOut, Cancelled</summary>
        [Required, MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [MaxLength(60)]
        public string Source { get; set; } = "Website Trực tiếp";

        [MaxLength(60)]
        public string PaymentMethod { get; set; } = "Thanh toán tại khách sạn";

        [MaxLength(500)]
        public string? SpecialRequests { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public Guest? Guest { get; set; }
        public ICollection<BookingRoom> BookingRooms { get; set; } = new List<BookingRoom>();
        public ICollection<BookingRoomNight> BookingRoomNights { get; set; } = new List<BookingRoomNight>();
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
