using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class ContactMessage
    {
        public int ContactMessageId { get; set; }

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string Subject { get; set; } = "Yêu cầu tư vấn";

        [Required, MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Review
    {
        public int ReviewId { get; set; }

        [Required, MaxLength(120)]
        public string GuestName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Location { get; set; } = "Việt Nam";

        [Range(1, 5)]
        public int Rating { get; set; } = 5;

        [MaxLength(120)]
        public string RoomStayed { get; set; } = "Deluxe King River View";

        [Required, MaxLength(1500)]
        public string Comment { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class MaintenanceRequest
    {
        public int MaintenanceRequestId { get; set; }
        public int? RoomId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(30)]
        public string Priority { get; set; } = "Trung bình";

        [MaxLength(30)]
        public string Status { get; set; } = "Chờ xử lý";

        [MaxLength(100)]
        public string? AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }

        public Room? Room { get; set; }
    }

    public class HousekeepingTask
    {
        public int HousekeepingTaskId { get; set; }
        public int RoomId { get; set; }

        [MaxLength(100)]
        public string AssignedStaff { get; set; } = "Phạm Thị Thu Hà";

        [MaxLength(40)]
        public string TaskType { get; set; } = "Dọn trả phòng";

        [MaxLength(30)]
        public string Priority { get; set; } = "Bình thường";

        [MaxLength(30)]
        public string Status { get; set; } = "Chờ dọn";

        [MaxLength(300)]
        public string? Notes { get; set; }

        public DateTime ScheduledDate { get; set; } = DateTime.Today;
        public DateTime? CompletedAt { get; set; }

        public Room? Room { get; set; }
    }

    public class RestaurantOrder
    {
        public int RestaurantOrderId { get; set; }

        [Required, MaxLength(120)]
        public string VenueName { get; set; } = "L'Orangerie All-Day Dining";

        [Required, MaxLength(120)]
        public string GuestName { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? TableOrRoom { get; set; }

        public DateTime ReservationTime { get; set; } = DateTime.Now;
        public int GuestsCount { get; set; } = 2;

        [MaxLength(500)]
        public string? OrderItems { get; set; }

        public decimal TotalAmount { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Đã đặt bàn";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class HotelSetting
    {
        public int HotelSettingId { get; set; }

        [Required, MaxLength(80)]
        public string Key { get; set; } = string.Empty;

        [MaxLength(120)]
        public string Label { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Value { get; set; } = string.Empty;
    }

    public class NewsPost
    {
        public int NewsPostId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(60)]
        public string Category { get; set; } = "Trải nghiệm";

        [MaxLength(400)]
        public string Summary { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        [MaxLength(250)]
        public string ImageUrl { get; set; } = "/assets/img/blog-lam-river.jpg";

        [MaxLength(80)]
        public string Author { get; set; } = "Ban Biên Tập Công Chúa";

        public DateTime PublishedAt { get; set; } = DateTime.Today;
    }

    public class Offer
    {
        public int OfferId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(40)]
        public string PromoCode { get; set; } = "CC-WEEKEND";

        [MaxLength(60)]
        public string Badge { get; set; } = "Giảm 20%";

        public decimal PriceFrom { get; set; }

        [MaxLength(400)]
        public string Summary { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;

        [MaxLength(250)]
        public string ImageUrl { get; set; } = "/assets/img/offer-weekend.jpg";

        public DateTime ValidUntil { get; set; } = DateTime.Today.AddMonths(3);
        public bool IsActive { get; set; } = true;
    }
}
