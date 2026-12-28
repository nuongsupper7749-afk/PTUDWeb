using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("KhoVatTu")]
public partial class KhoVatTu
{
    [Key]
    public int MaVatTu { get; set; }

    [Required]
    public string MaSku { get; set; } = string.Empty;

    [Required]
    public string TenVatTu { get; set; } = string.Empty;

    [Required]
    public string DanhMuc { get; set; } = "Buồng phòng";

    [Required]
    public string DonVi { get; set; } = "Cái";

    public int SoLuongTon { get; set; }

    public int TonToiThieu { get; set; } = 20;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGiaNhap { get; set; }

    public int? MaNhaCungCap { get; set; }

    public DateTime CapNhatCuoi { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MaNhaCungCap))]
    public virtual NhaCungCap? NhaCungCap { get; set; }
}
