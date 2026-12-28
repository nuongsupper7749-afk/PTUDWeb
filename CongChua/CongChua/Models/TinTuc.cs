using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("TinTuc")]
public partial class TinTuc
{
    [Key]
    public int MaTinTuc { get; set; }

    [Required]
    public string TieuDe { get; set; } = string.Empty;

    [Required]
    public string DanhMuc { get; set; } = "Điểm đến";

    [Required]
    public string TomTat { get; set; } = string.Empty;

    [Required]
    public string NoiDung { get; set; } = string.Empty;

    [Required]
    public string DuongDanAnh { get; set; } = "/assets/img/blog-lam-river.jpg";

    [Required]
    public string TacGia { get; set; } = "Ban Biên Tập Công Chúa";

    public DateTime NgayDang { get; set; } = DateTime.Today;
}
