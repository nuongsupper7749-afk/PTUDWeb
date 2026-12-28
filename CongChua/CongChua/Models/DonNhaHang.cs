using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("DonNhaHang")]
public partial class DonNhaHang
{
    [Key]
    public int MaDonNhaHang { get; set; }

    [Required]
    public string TenDiaDiem { get; set; } = "L'Orangerie All-Day Dining";

    [Required]
    public string TenKhach { get; set; } = string.Empty;

    [Required]
    public string SoDienThoai { get; set; } = string.Empty;

    public string? BanHoacPhong { get; set; }

    public DateTime ThoiGianDat { get; set; } = DateTime.Now;

    public int SoKhach { get; set; } = 2;

    public string? DanhSachMon { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal TongTien { get; set; }

    [Required]
    public string TrangThai { get; set; } = "Đã xác nhận";

    public DateTime NgayTao { get; set; } = DateTime.Now;

    public virtual ICollection<GiaoDichThanhToan> GiaoDichThanhToans { get; set; } = new List<GiaoDichThanhToan>();
}
