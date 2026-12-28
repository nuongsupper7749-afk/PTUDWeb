using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("NhaCungCap")]
public partial class NhaCungCap
{
    [Key]
    public int MaNhaCungCap { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenNhaCungCap { get; set; } = string.Empty;

    [Required]
    public string DanhMuc { get; set; } = "Đồ dùng buồng phòng";

    public string? NguoiLienHe { get; set; }

    [Required]
    public string SoDienThoai { get; set; } = string.Empty;

    [StringLength(450)]
    public string? Email { get; set; }

    public string? DiaChi { get; set; }

    public bool HoatDong { get; set; } = true;

    public virtual ICollection<KhoVatTu> KhoVatTus { get; set; } = new List<KhoVatTu>();
}
