using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("KhachHang")]
public partial class KhachHang
{
    [Key]
    public int MaKhachHang { get; set; }

    public int? MaNguoiDung { get; set; }

    [Required]
    public string HoTen { get; set; } = string.Empty;

    [Required, StringLength(450)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string SoDienThoai { get; set; } = string.Empty;

    public string? SoGiayTo { get; set; }

    [Required]
    public string QuocTich { get; set; } = "Việt Nam";

    public string? DiaChi { get; set; }

    [Required]
    public string HangThanhVien { get; set; } = "Member";

    public int DiemTichLuy { get; set; } = 0;

    public string? SoThich { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MaNguoiDung))]
    public virtual NguoiDung? NguoiDung { get; set; }

    public virtual ICollection<DatPhong> DatPhongs { get; set; } = new List<DatPhong>();
}
