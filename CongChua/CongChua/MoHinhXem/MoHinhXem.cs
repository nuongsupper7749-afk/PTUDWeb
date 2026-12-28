using CongChua.MoHinhXem;
using System.ComponentModel.DataAnnotations;

using CongChua.Models;

namespace CongChua.MoHinhXem
{
    public class MoHinhTimKiemDatPhong
    {
        public DateTime CheckIn { get; set; } = DateTime.Today;
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(2);
        public int Adults { get; set; } = 2;
        public int Children { get; set; } = 0;
        public int? SelectedRoomTypeId { get; set; }
        public int RoomsCount { get; set; } = 1;
        public List<MoHinhLoaiPhongTrong> AvailableRoomTypes { get; set; } = new();
    }

    public class MoHinhLoaiPhongTrong
    {
        public LoaiPhong LoaiPhong { get; set; } = null!;
        public int TotalPhysicalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int Nights { get; set; }
        public decimal EstimatedTotal { get; set; }
    }

    public class MoHinhGuiDatPhong
    {
        [Required]
        public int MaLoaiPhong { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Range(1, 10)]
        public int RoomsCount { get; set; } = 1;

        [Range(1, 12)]
        public int Adults { get; set; } = 2;

        [Range(0, 8)]
        public int Children { get; set; } = 0;

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? SoGiayTo { get; set; }

        [MaxLength(80)]
        public string QuocTich { get; set; } = "Việt Nam";

        [MaxLength(60)]
        public string PaymentMethod { get; set; } = "Thanh toán tại khách sạn";

        [MaxLength(500)]
        public string? YeuCauDacBiet { get; set; }
    }

    public class MoHinhDangNhap
    {
        [Required(ErrorMessage = "Vui lòng nhập email hoặc tên đăng nhập")]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = true;
        public string? ReturnUrl { get; set; }
    }

    public class MoHinhDangKy
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [Compare(nameof(Password), ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class MoHinhBangDieuKhienQuanTri
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int DirtyOrMaintenanceRooms { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int CheckedInBookings { get; set; }
        public int TotalGuests { get; set; }
        public int TotalEmployees { get; set; }
        public int UnreadMessages { get; set; }
        public int OpenMaintenance { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PaidRevenue { get; set; }
        public List<DatPhong> RecentBookings { get; set; } = new();
        public List<Phong> Rooms { get; set; } = new();
        public List<string> ChartLabels { get; set; } = new();
        public List<decimal> ChartRevenues { get; set; } = new();
    }
}
