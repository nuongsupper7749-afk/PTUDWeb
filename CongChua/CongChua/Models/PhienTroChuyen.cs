using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

public static class TrangThaiPhienTroChuyen
{
    public const string BotXuLy = "BotHandling";
    public const string ChoQuanLy = "WaitingManager";
    public const string QuanLyXuLy = "ManagerHandling";
    public const string DaDong = "Closed";
}

[Table("PhienTroChuyen")]
public partial class PhienTroChuyen
{
    [Key]
    public int MaPhien { get; set; }

    [Required, StringLength(64)]
    public string MaPhienCode { get; set; } = string.Empty;

    public int? MaNguoiDung { get; set; }

    [Required, StringLength(120)]
    public string TenKhach { get; set; } = "Khách hàng";

    [StringLength(150)]
    public string? EmailKhach { get; set; }

    [StringLength(30)]
    public string? SoDienThoai { get; set; }

    [Required, StringLength(30)]
    public string TrangThai { get; set; } = TrangThaiPhienTroChuyen.BotXuLy;

    [StringLength(255)]
    public string? LyDoChuyenQuanLy { get; set; }

    public int? MaQuanLyPhuTrach { get; set; }

    [StringLength(300)]
    public string? TinNhanCuoi { get; set; }

    public int ChuaDocQuanLy { get; set; }

    public DateTime NgayTao { get; set; } = DateTime.Now;
    public DateTime NgayCapNhat { get; set; } = DateTime.Now;
    public DateTime? NgayChuyenQuanLy { get; set; }
    public DateTime? NgayDong { get; set; }

    [ForeignKey(nameof(MaNguoiDung))]
    public virtual NguoiDung? NguoiDung { get; set; }

    [ForeignKey(nameof(MaQuanLyPhuTrach))]
    public virtual NguoiDung? QuanLyPhuTrach { get; set; }

    public virtual ICollection<TinNhanTroChuyen> TinNhanTroChuyens { get; set; } = new List<TinNhanTroChuyen>();
}
