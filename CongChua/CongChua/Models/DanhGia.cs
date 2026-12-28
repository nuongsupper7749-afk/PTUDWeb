using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("DanhGia")]
public partial class DanhGia
{
    [Key]
    public int MaDanhGia { get; set; }

    [Required]
    public string TenKhach { get; set; } = string.Empty;

    [Required]
    public string DiaDiem { get; set; } = "Hà Nội";

    public int DiemDanhGia { get; set; } = 5;

    [Required]
    public string PhongDaO { get; set; } = "Deluxe King River View";

    [Required]
    public string BinhLuan { get; set; } = string.Empty;

    public bool DaDuyet { get; set; } = true;

    public DateTime NgayTao { get; set; } = DateTime.Now;
}
