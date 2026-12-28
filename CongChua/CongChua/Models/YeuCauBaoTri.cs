using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("YeuCauBaoTri")]
public partial class YeuCauBaoTri
{
    [Key]
    public int MaBaoTri { get; set; }

    public int? MaPhong { get; set; }

    [Required]
    public string TieuDe { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    [Required]
    public string DoUuTien { get; set; } = "Trung bình";

    [Required]
    public string TrangThai { get; set; } = "Mới tiếp nhận";

    public string? NguoiXuLy { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime? NgayHoanThanh { get; set; }

    [ForeignKey(nameof(MaPhong))]
    public virtual Phong? Phong { get; set; }
}
