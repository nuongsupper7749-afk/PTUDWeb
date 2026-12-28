using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("ToaNha")]
public partial class ToaNha
{
    [Key]
    public int MaToaNha { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenToaNha { get; set; } = string.Empty;

    public int TongSoTang { get; set; }

    [Required]
    public string TenQuanLy { get; set; } = string.Empty;

    [Required]
    public string TrangThai { get; set; } = "Đang vận hành";

    public string? MoTa { get; set; }

    public virtual ICollection<Tang> Tangs { get; set; } = new List<Tang>();
    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
