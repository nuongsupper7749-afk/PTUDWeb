using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required, MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? HeadName { get; set; }

        public decimal MonthlyBudget { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
