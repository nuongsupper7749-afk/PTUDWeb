using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("ChiTietDatPhong")]
public partial class ChiTietDatPhong
{
    [Key]
    public int MaChiTiet { get; set; }

    public int MaDatPhong { get; set; }

    public int MaLoaiPhong { get; set; }

    public int? MaPhong { get; set; }

    public int SoLuong { get; set; } = 1;

    public int SoDem { get; set; } = 1;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGia { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ThanhTien { get; set; }

    [ForeignKey(nameof(MaDatPhong))]
    public virtual DatPhong? DatPhong { get; set; }

    [ForeignKey(nameof(MaLoaiPhong))]
    public virtual LoaiPhong? LoaiPhong { get; set; }

    [ForeignKey(nameof(MaPhong))]
    public virtual Phong? Phong { get; set; }
}
