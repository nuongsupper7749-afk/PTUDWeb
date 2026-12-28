using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("NguoiDungVaiTro")]
public partial class NguoiDungVaiTro
{
    public int MaNguoiDung { get; set; }
    public int MaVaiTro { get; set; }

    [ForeignKey(nameof(MaNguoiDung))]
    public virtual NguoiDung? NguoiDung { get; set; }

    [ForeignKey(nameof(MaVaiTro))]
    public virtual VaiTro? VaiTro { get; set; }
}
