using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("HoaDon")]
public partial class HoaDon
{
    [Key]
    public int MaHoaDon { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    public int MaDatPhong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienPhong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienDichVu { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienThue { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiamGia { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTien { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DaThanhToan { get; set; }

    [Required]
    public string TrangThai { get; set; } = "Unpaid";

    public DateTime NgayXuat { get; set; } = DateTime.Now;

    public string? GhiChu { get; set; }

    [ForeignKey(nameof(MaDatPhong))]
    public virtual DatPhong? DatPhong { get; set; }

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();
}
