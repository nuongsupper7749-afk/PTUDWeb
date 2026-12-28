using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("CongViecBuongPhong")]
public partial class CongViecBuongPhong
{
    [Key]
    public int MaCongViec { get; set; }

    public int MaPhong { get; set; }

    [Required]
    public string NhanVienPhuTrach { get; set; } = string.Empty;

    [Required]
    public string LoaiCongViec { get; set; } = "Dọn trả phòng";

    [Required]
    public string DoUuTien { get; set; } = "Bình thường";

    [Required]
    public string TrangThai { get; set; } = "Chờ dọn";

    public string? GhiChu { get; set; }

    public DateTime NgayLenLich { get; set; } = DateTime.Today;

    public DateTime? NgayHoanThanh { get; set; }

    [ForeignKey(nameof(MaPhong))]
    public virtual Phong? Phong { get; set; }
}
