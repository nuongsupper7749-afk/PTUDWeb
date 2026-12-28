using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("Phong")]
public partial class Phong
{
    [Key]
    public int MaPhong { get; set; }

    [Required, StringLength(450)]
    public string SoPhong { get; set; } = string.Empty;

    public int MaToaNha { get; set; }

    public int MaTang { get; set; }

    public int MaLoaiPhong { get; set; }

    [Required]
    public string TrangThai { get; set; } = "Available";

    public string? NhanVienBuongPhong { get; set; }

    public string? GhiChu { get; set; }

    public bool HoatDong { get; set; } = true;

    [ForeignKey(nameof(MaToaNha))]
    public virtual ToaNha? ToaNha { get; set; }

    [ForeignKey(nameof(MaTang))]
    public virtual Tang? Tang { get; set; }

    [ForeignKey(nameof(MaLoaiPhong))]
    public virtual LoaiPhong? LoaiPhong { get; set; }

    public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();
    public virtual ICollection<DemDatPhong> DemDatPhongs { get; set; } = new List<DemDatPhong>();
    public virtual ICollection<CongViecBuongPhong> CongViecBuongPhongs { get; set; } = new List<CongViecBuongPhong>();
    public virtual ICollection<YeuCauBaoTri> YeuCauBaoTris { get; set; } = new List<YeuCauBaoTri>();
}
