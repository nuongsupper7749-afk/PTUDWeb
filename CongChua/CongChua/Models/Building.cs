using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Building
    {
        public int BuildingId { get; set; }

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        public int TotalFloors { get; set; } = 5;

        [MaxLength(100)]
        public string ManagerName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Đang vận hành";

        [MaxLength(300)]
        public string? Description { get; set; }

        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
