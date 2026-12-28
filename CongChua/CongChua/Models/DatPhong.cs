using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("DatPhong")]
public partial class DatPhong
{
    [Key]
    public int MaDatPhong { get; set; }

    [Required, StringLength(450)]
    public string MaCode { get; set; } = string.Empty;

    public int MaKhachHang { get; set; }

    public DateTime NgayNhanPhong { get; set; }

    public DateTime NgayTraPhong { get; set; }

    public int SoNguoiLon { get; set; } = 2;

    public int SoTreEm { get; set; } = 0;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TamTinh { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienThue { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal GiamGia { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTien { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TienCoc { get; set; }

    [Required]
    public string TrangThai { get; set; } = "Pending";

    [Required]
    public string NguonDat { get; set; } = "Website Trực tiếp";

    [Required]
    public string PhuongThucThanhToan { get; set; } = "Thanh toán tại khách sạn";

    public string? YeuCauDacBiet { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime? NgayCapNhat { get; set; }

    [ForeignKey(nameof(MaKhachHang))]
    public virtual KhachHang? KhachHang { get; set; }

    public virtual ICollection<ChiTietDatPhong> ChiTietDatPhongs { get; set; } = new List<ChiTietDatPhong>();
    public virtual ICollection<DemDatPhong> DemDatPhongs { get; set; } = new List<DemDatPhong>();
    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();
}
