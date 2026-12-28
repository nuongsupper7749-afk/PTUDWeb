using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("UuDai")]
public partial class UuDai
{
    [Key]
    public int MaUuDai { get; set; }

    [Required]
    public string TieuDe { get; set; } = string.Empty;

    [Required]
    public string MaKhuyenMai { get; set; } = string.Empty;

    [Required]
    public string Nhan { get; set; } = "Ưu đãi đặc biệt";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaTu { get; set; }

    [Required]
    public string TomTat { get; set; } = string.Empty;

    [Required]
    public string ChiTiet { get; set; } = string.Empty;

    [Required]
    public string DuongDanAnh { get; set; } = "/assets/img/offer-weekend.jpg";

    public DateTime HanSuDung { get; set; } = DateTime.Today.AddMonths(3);

    public bool HoatDong { get; set; } = true;
}
