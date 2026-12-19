using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace CongChua.Utilities
{
    public static class Function
    {
        private const string Salt = "CongChuaHotel_5Star_Vinh_2026_Salt!";

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(Salt + password));
            return Convert.ToHexString(bytes);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            return string.Equals(HashPassword(password), storedHash, StringComparison.OrdinalIgnoreCase);
        }

        public static string GenerateBookingCode()
        {
            var suffix = RandomNumberGenerator.GetInt32(1000, 9999);
            return $"CC-{DateTime.Now:yyyyMMdd}-{suffix}";
        }

        public static string GenerateInvoiceCode()
        {
            var suffix = RandomNumberGenerator.GetInt32(1000, 9999);
            return $"HD-{DateTime.Now:yyyyMM}-{suffix}";
        }

        public static string FormatVnd(decimal amount)
        {
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            return string.Format(vi, "{0:N0} ₫", amount);
        }

        public static (string Label, string CssClass) BookingStatusMeta(string status) => status switch
        {
            "Pending" => ("Chờ xác nhận", "badge-warning"),
            "Confirmed" => ("Đã xác nhận", "badge-info"),
            "CheckedIn" => ("Đang lưu trú", "badge-success"),
            "CheckedOut" => ("Đã trả phòng", "badge-secondary"),
            "Cancelled" => ("Đã hủy", "badge-danger"),
            _ => (status, "badge-secondary")
        };

        public static (string Label, string CssClass) RoomStatusMeta(string status) => status switch
        {
            "Available" => ("Trống sẵn sàng", "badge-success"),
            "Occupied" => ("Đang có khách", "badge-primary"),
            "Reserved" => ("Đã đặt trước", "badge-info"),
            "Dirty" => ("Chờ dọn phòng", "badge-warning"),
            "Cleaning" => ("Đang dọn dẹp", "badge-warning"),
            "Maintenance" => ("Đang bảo trì", "badge-danger"),
            _ => (status, "badge-secondary")
        };

        public static (string Label, string CssClass) PaymentStatusMeta(string status) => status switch
        {
            "Pending" => ("Chờ xác nhận ví", "badge-warning"),
            "Completed" => ("Thành công", "badge-success"),
            "Failed" => ("Thất bại", "badge-danger"),
            "Cancelled" => ("Đã hủy", "badge-secondary"),
            "Refunded" => ("Đã hoàn tiền", "badge-info"),
            _ => (status, "badge-secondary")
        };
    }
}
