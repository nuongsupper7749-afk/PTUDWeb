using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Floor
    {
        public int FloorId { get; set; }
        public int BuildingId { get; set; }
        public int FloorNumber { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        public Building? Building { get; set; }
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
