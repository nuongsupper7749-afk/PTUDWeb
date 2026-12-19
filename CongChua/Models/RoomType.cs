using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }

        [Required, MaxLength(30)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(60)]
        public string Category { get; set; } = "Deluxe";

        public decimal BasePrice { get; set; }
        public decimal WeekendPrice { get; set; }
        public int AreaSqm { get; set; } = 42;
        public int MaxAdults { get; set; } = 2;
        public int MaxChildren { get; set; } = 1;

        [MaxLength(120)]
        public string BedType { get; set; } = "1 giường King (2m × 2m)";

        [MaxLength(120)]
        public string ViewType { get; set; } = "Hướng sông Lam";

        [MaxLength(500)]
        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        [MaxLength(500)]
        public string? Amenities { get; set; }

        [MaxLength(250)]
        public string ImageUrl { get; set; } = "/assets/img/room-deluxe-king.jpg";

        public bool IsFeatured { get; set; } = true;
        public bool IsActive { get; set; } = true;

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        public ICollection<BookingRoom> BookingRooms { get; set; } = new List<BookingRoom>();
    }
}
