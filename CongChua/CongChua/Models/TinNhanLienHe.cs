using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("TinNhanLienHe")]
public partial class TinNhanLienHe
{
    [Key]
    public int MaTinNhan { get; set; }

    [Required]
    public string HoTen { get; set; } = string.Empty;

    [Required, StringLength(450)]
    public string Email { get; set; } = string.Empty;

    public string? SoDienThoai { get; set; }

    [Required]
    public string TieuDe { get; set; } = string.Empty;

    [Required]
    public string NoiDung { get; set; } = string.Empty;

    public bool DaDoc { get; set; } = false;

    public DateTime NgayTao { get; set; } = DateTime.Now;
}
