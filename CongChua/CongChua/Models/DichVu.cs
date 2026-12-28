using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("DichVu")]
public partial class DichVu
{
    [Key]
    public int MaDichVu { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenDichVu { get; set; } = string.Empty;

    [Required]
    public string DanhMuc { get; set; } = "Dining";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGia { get; set; }

    [Required]
    public string DonVi { get; set; } = "Lượt";

    [Required]
    public string GioMoCua { get; set; } = "06:00 - 22:00";

    [Required]
    public string ViTri { get; set; } = "Tầng 1 — Tòa A";

    public string? MoTa { get; set; }

    [Required]
    public string DuongDanAnh { get; set; } = "/assets/img/dining-lorangerie.jpg";

    public bool HoatDong { get; set; } = true;
}
