using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("LoaiPhong")]
public partial class LoaiPhong
{
    [Key]
    public int MaLoaiPhong { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenLoaiPhong { get; set; } = string.Empty;

    [Required]
    public string PhanHang { get; set; } = "Deluxe";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaCoBan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaCuoiTuan { get; set; }

    public int DienTich { get; set; } = 42;

    public int SoNguoiLon { get; set; } = 2;

    public int SoTreEm { get; set; } = 1;

    [Required]
    public string LoaiGiuong { get; set; } = "1 giường King (2m × 2m)";

    [Required]
    public string HuongNhin { get; set; } = "Hướng sông Lam";

    public string? MoTaNgan { get; set; }

    public string? MoTa { get; set; }

    public string? TienNghi { get; set; }

    [Required]
    public string DuongDanAnh { get; set; } = "/assets/img/room-deluxe-king.jpg";

    public bool NoiBat { get; set; } = true;

    public bool HoatDong { get; set; } = true;

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
    public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();
    public virtual ICollection<DemDatPhong> DemDatPhongs { get; set; } = new List<DemDatPhong>();
}
