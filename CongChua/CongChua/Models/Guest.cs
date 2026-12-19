using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Guest
    {
        public int GuestId { get; set; }
        public int? UserId { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? IdNumber { get; set; }

        [MaxLength(80)]
        public string Nationality { get; set; } = "Việt Nam";

        [MaxLength(250)]
        public string? Address { get; set; }

        /// <summary>Member, Silver, Gold, Platinum</summary>
        [MaxLength(30)]
        public string LoyaltyTier { get; set; } = "Member";

        public int LoyaltyPoints { get; set; } = 0;

        [MaxLength(300)]
        public string? Preferences { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
