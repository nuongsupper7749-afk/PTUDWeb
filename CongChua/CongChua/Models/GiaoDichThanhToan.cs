using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("GiaoDichThanhToan")]
public partial class GiaoDichThanhToan
{
    [Key]
    public int MaGiaoDichTT { get; set; }

    [Required, StringLength(100)]
    public string MaDonGiaoDich { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string MaYeuCau { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string CongThanhToan { get; set; } = "MoMo";

    [Required, StringLength(20)]
    public string LoaiDoiTuong { get; set; } = "Booking";

    public int? MaDatPhong { get; set; }
    public int? MaHoaDon { get; set; }
    public int? MaDonNhaHang { get; set; }
    public int? MaThanhToan { get; set; }

    [Required, StringLength(50)]
    public string MaDonHang { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string HinhThucThanhToan { get; set; } = "deposit";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SoTien { get; set; }

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = "Pending";

    [StringLength(1000)]
    public string? DuongDanThanhToan { get; set; }

    [StringLength(100)]
    public string? MaGiaoDichCong { get; set; }

    public int? MaKetQua { get; set; }

    [StringLength(500)]
    public string? ThongDiepKetQua { get; set; }

    public int SoLanNhanIPN { get; set; } = 0;

    [StringLength(100)]
    public string? MaGiaoDichHoan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SoTienHoan { get; set; } = 0m;

    [StringLength(300)]
    public string? LyDoHoan { get; set; }

    public DateTime ThoiGianHetHan { get; set; } = DateTime.Now.AddMinutes(15);
    public DateTime NgayTao { get; set; } = DateTime.Now;
    public DateTime? NgayCapNhat { get; set; }
    public DateTime? NgayHoanThanh { get; set; }
    public DateTime? NgayHoanTien { get; set; }

    [ForeignKey(nameof(MaDatPhong))]
    public virtual DatPhong? DatPhong { get; set; }

    [ForeignKey(nameof(MaHoaDon))]
    public virtual HoaDon? HoaDon { get; set; }

    [ForeignKey(nameof(MaDonNhaHang))]
    public virtual DonNhaHang? DonNhaHang { get; set; }

    [ForeignKey(nameof(MaThanhToan))]
    public virtual ThanhToan? ThanhToan { get; set; }
}
