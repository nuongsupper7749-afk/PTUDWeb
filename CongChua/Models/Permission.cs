using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Permission
    {
        public int PermissionId { get; set; }

        [Required, MaxLength(80)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(60)]
        public string Module { get; set; } = "General";

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
