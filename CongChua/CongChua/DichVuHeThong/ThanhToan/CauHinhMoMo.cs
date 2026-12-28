namespace CongChua.DichVuHeThong.ThanhToan
{
    public class CauHinhMoMo
    {
        public const string SectionName = "MoMo";

        /// <summary>
        /// URL gốc của Ví điện tử MoMo:
        /// - Môi trường mô phỏng (localhost): http://localhost:5299
        /// - Môi trường MoMo Sandbox thật: https://test-payment.momo.vn
        /// </summary>
        public string Endpoint { get; set; } = "http://localhost:5299";

        public string PartnerCode { get; set; } = string.Empty;

        /// <summary>
        /// Khóa truy cập — không lưu trực tiếp trong mã nguồn; nạp từ User Secrets, Biến môi trường hoặc appsettings.Development.json.
        /// </summary>
        public string AccessKey { get; set; } = string.Empty;

        /// <summary>
        /// Khóa bí mật ký HMAC-SHA256 — không lưu trực tiếp trong mã nguồn; nạp từ User Secrets hoặc Biến môi trường.
        /// </summary>
        public string SecretKey { get; set; } = string.Empty;

        public string PartnerName { get; set; } = "Khách sạn Công Chúa 5★";
        public string StoreId { get; set; } = "CongChuaHotel";
        public string RequestType { get; set; } = "captureWallet";
        public string RedirectUrl { get; set; } = "http://localhost:5122/ThanhToan/KetQuaMoMo";
        public string IpnUrl { get; set; } = "http://localhost:5122/api/thanh-toan/momo/ipn";
        public bool IsSimulation { get; set; } = true;
        public int TimeoutSeconds { get; set; } = 15;
        public int ExpireMinutes { get; set; } = 15;
    }
}
