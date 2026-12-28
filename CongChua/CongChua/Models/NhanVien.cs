using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("NhanVien")]
public partial class NhanVien
{
    [Key]
    public int MaNhanVien { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string HoTen { get; set; } = string.Empty;

    public int MaPhongBan { get; set; }

    [Required]
    public string ChucVu { get; set; } = string.Empty;

    [Required, StringLength(450)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string SoDienThoai { get; set; } = string.Empty;

    public string? DiaChi { get; set; }

    [Required]
    public string CaLamViec { get; set; } = "Ca Sáng (07:00 - 15:00)";

    [Column(TypeName = "decimal(18, 2)")]
    public decimal LuongCoBan { get; set; }

    public DateTime NgayVaoLam { get; set; } = DateTime.Today;

    [Required]
    public string TrangThai { get; set; } = "Đang làm việc";

    [ForeignKey(nameof(MaPhongBan))]
    public virtual PhongBan? PhongBan { get; set; }
}
