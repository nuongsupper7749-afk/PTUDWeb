using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Category { get; set; } = "Vật tư khách sạn";

        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Inventory> InventoryItems { get; set; } = new List<Inventory>();
    }
}
