using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("Quyen")]
public partial class Quyen
{
    [Key]
    public int MaQuyen { get; set; }

    [Required]
    public string MaCode { get; set; } = string.Empty;

    [Required]
    public string TenQuyen { get; set; } = string.Empty;

    [Required]
    public string PhanHe { get; set; } = "Hệ thống";

    public virtual ICollection<VaiTroQuyen> VaiTroQuyens { get; set; } = new List<VaiTroQuyen>();
}
