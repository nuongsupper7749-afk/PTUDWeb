namespace CongChua.DichVuHeThong.TroChuyen
{
    public class CauHinhTroLyAI
    {
        public const string SectionName = "ChatBot";

        public string BotDisplayName { get; set; } = "Trợ lý AI Công Chúa";

        /// <summary>
        /// Tùy chọn: khóa Gemini API (cấu hình qua biến môi trường ChatBot__GeminiApiKey hoặc User Secrets, không lưu cứng trong mã nguồn).
        /// Nếu để trống, hệ thống sử dụng bộ trả lời AI nội bộ kết nối trực tiếp CSDL SQL Server.
        /// </summary>
        public string GeminiApiKey { get; set; } = string.Empty;

        public string GeminiModel { get; set; } = "gemini-2.0-flash";
        public int TimeoutSeconds { get; set; } = 12;
    }
}
