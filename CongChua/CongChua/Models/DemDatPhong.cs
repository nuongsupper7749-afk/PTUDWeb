using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("DemDatPhong")]
public partial class DemDatPhong
{
    [Key]
    public int MaDemDatPhong { get; set; }

    public int MaDatPhong { get; set; }

    public int MaLoaiPhong { get; set; }

    public int? MaPhong { get; set; }

    public DateTime NgayLuuTru { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiaDem { get; set; }

    [ForeignKey(nameof(MaDatPhong))]
    public virtual DatPhong? DatPhong { get; set; }

    [ForeignKey(nameof(MaLoaiPhong))]
    public virtual LoaiPhong? LoaiPhong { get; set; }

    [ForeignKey(nameof(MaPhong))]
    public virtual Phong? Phong { get; set; }
}
