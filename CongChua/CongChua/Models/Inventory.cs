using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        [Required, MaxLength(30)]
        public string Sku { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(80)]
        public string Category { get; set; } = "Buồng phòng";

        [MaxLength(30)]
        public string Unit { get; set; } = "Bộ";

        public int QuantityInStock { get; set; }
        public int MinStockLevel { get; set; } = 20;
        public decimal UnitCost { get; set; }
        public int? SupplierId { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public Supplier? Supplier { get; set; }
    }
}
