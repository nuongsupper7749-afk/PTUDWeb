using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

public static class VaiTroGuiTinNhan
{
    public const string KhachHang = "Customer";
    public const string Bot = "Bot";
    public const string QuanLy = "Manager";
    public const string HeThong = "System";
}

[Table("TinNhanTroChuyen")]
public partial class TinNhanTroChuyen
{
    [Key]
    public int MaTinNhan { get; set; }

    public int MaPhien { get; set; }

    [Required, StringLength(20)]
    public string VaiTroNguoiGui { get; set; } = VaiTroGuiTinNhan.KhachHang;

    [Required, StringLength(120)]
    public string TenNguoiGui { get; set; } = string.Empty;

    [Required]
    public string NoiDung { get; set; } = string.Empty;

    public bool LaYeuCauGapQuanLy { get; set; }

    public DateTime NgayGui { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MaPhien))]
    public virtual PhienTroChuyen? PhienTroChuyen { get; set; }
}
