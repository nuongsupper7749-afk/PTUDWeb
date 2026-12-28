using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("VaiTroQuyen")]
public partial class VaiTroQuyen
{
    public int MaVaiTro { get; set; }
    public int MaQuyen { get; set; }

    [ForeignKey(nameof(MaVaiTro))]
    public virtual VaiTro? VaiTro { get; set; }

    [ForeignKey(nameof(MaQuyen))]
    public virtual Quyen? Quyen { get; set; }
}
