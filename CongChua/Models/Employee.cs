using System.ComponentModel.DataAnnotations;

namespace CongChua.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required, MaxLength(20)]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [Required, MaxLength(100)]
        public string Position { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(60)]
        public string Shift { get; set; } = "Ca Sáng (07:00 - 15:00)";

        public decimal BaseSalary { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Today;

        [MaxLength(40)]
        public string Status { get; set; } = "Đang làm việc";

        public Department? Department { get; set; }
    }
}
