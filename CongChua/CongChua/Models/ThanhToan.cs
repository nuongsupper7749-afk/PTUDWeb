using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("ThanhToan")]
public partial class ThanhToan
{
    [Key]
    public int MaThanhToan { get; set; }

    public int MaHoaDon { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SoTien { get; set; }

    [Required, StringLength(60)]
    public string PhuongThuc { get; set; } = "Chuyển khoản QR";

    [StringLength(80)]
    public string? MaGiaoDich { get; set; }

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = "Completed";

    [StringLength(50)]
    public string? CongThanhToan { get; set; }

    [StringLength(100)]
    public string? MaDonNgoai { get; set; }

    [StringLength(100)]
    public string? MaGiaoDichNgoai { get; set; }

    [StringLength(100)]
    public string? MaGiaoDichHoan { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal SoTienDaHoan { get; set; } = 0m;

    public DateTime NgayThanhToan { get; set; } = DateTime.Now;

    public DateTime? NgayCapNhat { get; set; }

    public string? GhiChu { get; set; }

    [ForeignKey(nameof(MaHoaDon))]
    public virtual HoaDon? HoaDon { get; set; }

    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();
}
