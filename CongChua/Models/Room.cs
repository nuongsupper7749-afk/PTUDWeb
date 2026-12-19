using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        [Required, MaxLength(20)]
        public string RoomNumber { get; set; } = string.Empty;

        public int BuildingId { get; set; }
        public int FloorId { get; set; }
        public int RoomTypeId { get; set; }

        /// <summary>Available, Occupied, Reserved, Dirty, Cleaning, Maintenance</summary>
        [Required, MaxLength(30)]
        public string Status { get; set; } = "Available";

        [MaxLength(100)]
        public string? HousekeepingStaff { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public Building? Building { get; set; }
        public Floor? Floor { get; set; }
        public RoomType? RoomType { get; set; }
        public ICollection<BookingRoom> BookingRooms { get; set; } = new List<BookingRoom>();
    }
}
