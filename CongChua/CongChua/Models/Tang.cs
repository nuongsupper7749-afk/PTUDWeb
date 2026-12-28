using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("Tang")]
public partial class Tang
{
    [Key]
    public int MaTang { get; set; }

    public int MaToaNha { get; set; }

    public int SoTang { get; set; }

    [Required]
    public string TenTang { get; set; } = string.Empty;

    [ForeignKey(nameof(MaToaNha))]
    public virtual ToaNha? ToaNha { get; set; }

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
