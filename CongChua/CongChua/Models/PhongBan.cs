using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("PhongBan")]
public partial class PhongBan
{
    [Key]
    public int MaPhongBan { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenPhongBan { get; set; } = string.Empty;

    public string? TruongPhong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal NganSachThang { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();
}
