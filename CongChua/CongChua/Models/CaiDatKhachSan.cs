using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CongChua.Models;

[Table("CaiDatKhachSan")]
public partial class CaiDatKhachSan
{
    [Key]
    public int MaCaiDat { get; set; }

    [Required, StringLength(450)]
    public string Khoa { get; set; } = string.Empty;

    [Required]
    public string Nhan { get; set; } = string.Empty;

    [Required]
    public string GiaTri { get; set; } = string.Empty;
}
