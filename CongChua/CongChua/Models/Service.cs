using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Service
    {
        public int ServiceId { get; set; }

        [Required, MaxLength(30)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        /// <summary>Dining, Spa, Wellness, Events, Transport</summary>
        [Required, MaxLength(60)]
        public string Category { get; set; } = "Dining";

        public decimal Price { get; set; }

        [MaxLength(40)]
        public string Unit { get; set; } = "Lượt";

        [MaxLength(80)]
        public string OpeningHours { get; set; } = "06:30 - 22:30";

        [MaxLength(120)]
        public string Location { get; set; } = "Tầng 1 — Tòa A";

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(250)]
        public string ImageUrl { get; set; } = "/assets/img/dining-lorangerie.jpg";

        public bool IsActive { get; set; } = true;
    }
}
