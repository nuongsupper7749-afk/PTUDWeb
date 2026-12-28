using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("NguoiDung")]
public partial class NguoiDung
{
    [Key]
    public int MaNguoiDung { get; set; }

    [Required, StringLength(450)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required, StringLength(450)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string MatKhauMaHoa { get; set; } = string.Empty;

    [Required]
    public string HoTen { get; set; } = string.Empty;

    public string? SoDienThoai { get; set; }

    public bool HoatDong { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public DateTime? DangNhapCuoi { get; set; }

    public virtual ICollection<NguoiDungVaiTro> NguoiDungVaiTros { get; set; } = new List<NguoiDungVaiTro>();
    public virtual ICollection<KhachHang> KhachHangs { get; set; } = new List<KhachHang>();
}
