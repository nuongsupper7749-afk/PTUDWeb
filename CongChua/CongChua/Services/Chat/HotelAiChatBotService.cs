using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CongChua.Services.Chat
{
    public class HotelAiChatBotService : IChatBotService
    {
        private readonly CongChuaHotelContext _db;
        private readonly HttpClient _http;
        private readonly ChatBotOptions _options;
        private readonly ILogger<HotelAiChatBotService> _logger;

        // Các cụm từ/chủ đề yêu cầu trao đổi trực tiếp với Người quản lý
        private static readonly (string Keyword, string Reason)[] EscalationRules =
        {
            ("gap quan ly", "Khách yêu cầu gặp trực tiếp Quản lý"),
            ("noi chuyen voi quan ly", "Khách muốn nói chuyện trực tiếp với Quản lý"),
            ("chuyen quan ly", "Khách yêu cầu chuyển tin nhắn đến Quản lý"),
            ("lien he quan ly", "Khách muốn liên hệ Quản lý"),
            ("trao doi truc tiep", "Khách yêu cầu trao đổi trực tiếp"),
            ("tu van truc tiep", "Khách yêu cầu tư vấn trực tiếp"),
            ("noi chuyen truc tiep", "Khách yêu cầu trao đổi trực tiếp"),
            ("nguoi that", "Khách muốn trao đổi với nhân sự trực tiếp"),
            ("nhan vien tu van", "Khách muốn gặp nhân viên/quản lý trực tiếp"),
            ("goi lai cho toi", "Khách yêu cầu Quản lý gọi lại"),
            ("khieu nai", "Khiếu nại dịch vụ — cần Quản lý xử lý"),
            ("phan nan", "Phản ánh chất lượng — cần Quản lý xử lý"),
            ("boi thuong", "Yêu cầu bồi thường — cần Quản lý phê duyệt"),
            ("den bu", "Yêu cầu đền bù — cần Quản lý phê duyệt"),
            ("hoan tien", "Yêu cầu hoàn tiền — cần Quản lý xác nhận"),
            ("huy phong gap", "Yêu cầu hủy phòng gấp — cần Quản lý hỗ trợ"),
            ("dam phan", "Đàm phán giá/chính sách riêng — cần Quản lý"),
            ("chiet khau dac biet", "Yêu cầu chiết khấu đặc biệt — cần Quản lý"),
            ("giam gia dac biet", "Yêu cầu giảm giá đặc biệt — cần Quản lý"),
            ("dat doan", "Đặt phòng đoàn lớn — cần Quản lý báo giá trực tiếp"),
            ("su kien cuoi", "Tổ chức tiệc cưới/sự kiện — cần Quản lý tư vấn trực tiếp"),
            ("hoi nghi lon", "Tổ chức hội nghị lớn — cần Quản lý tư vấn trực tiếp"),
            ("su co nghiem trong", "Báo cáo sự cố nghiêm trọng — cần Quản lý xử lý"),
            ("manager", "Khách yêu cầu gặp Manager"),
            ("complaint", "Khiếu nại — cần Quản lý xử lý"),
            ("refund", "Yêu cầu hoàn tiền — cần Quản lý xử lý")
        };

        public HotelAiChatBotService(
            CongChuaHotelContext db,
            HttpClient http,
            IOptions<ChatBotOptions> options,
            ILogger<HotelAiChatBotService> logger)
        {
            _db = db;
            _http = http;
            _options = options.Value;
            _logger = logger;
        }

        public async Task<ChatBotReplyResult> GenerateReplyAsync(
            string customerMessage,
            IReadOnlyList<(string Role, string Content)> recentHistory,
            CancellationToken ct = default)
        {
            var normalized = NormalizeVietnamese(customerMessage);

            // 1. Kiểm tra ngay các yêu cầu trao đổi trực tiếp / cần Quản lý xử lý
            foreach (var rule in EscalationRules)
            {
                if (normalized.Contains(rule.Keyword, StringComparison.Ordinal))
                {
                    return new ChatBotReplyResult
                    {
                        ShouldEscalateToManager = true,
                        EscalationReason = rule.Reason,
                        Source = "EscalationRule",
                        Reply = "Dạ vâng, em đã tiếp nhận yêu cầu trao đổi trực tiếp của Quý khách và **chuyển ngay cuộc trò chuyện này đến Người Quản lý Khách sạn Công Chúa 5★**.\n\n" +
                                "Quý khách có thể nhắn thêm thông tin chi tiết (hoặc để lại số điện thoại) ngay tại đây — Quản lý sẽ phản hồi trực tiếp trong ít phút ạ!"
                    };
                }
            }

            // 2. Nếu có cấu hình GeminiApiKey -> gọi Gemini kèm dữ liệu thật từ CSDL
            if (!string.IsNullOrWhiteSpace(_options.GeminiApiKey))
            {
                var geminiResult = await TryCallGeminiAsync(customerMessage, recentHistory, ct);
                if (geminiResult != null)
                {
                    return geminiResult;
                }
            }

            // 3. Bộ AI Concierge nội bộ truy vấn trực tiếp SQL Server
            return await BuildLocalDatabaseReplyAsync(customerMessage, normalized, ct);
        }

        private async Task<ChatBotReplyResult?> TryCallGeminiAsync(
            string customerMessage,
            IReadOnlyList<(string Role, string Content)> recentHistory,
            CancellationToken ct)
        {
            try
            {
                var hotelContext = await BuildHotelContextSummaryAsync(ct);
                var systemPrompt =
                    "Bạn là Trợ lý AI lễ phép, chuyên nghiệp của Khách sạn Công Chúa 5★ (TP. Vinh, Nghệ An). " +
                    "Hãy trả lời ngắn gọn, thân thiện bằng tiếng Việt dựa trên dữ liệu thực tế sau:\n" +
                    hotelContext + "\n\n" +
                    "QUY TẮC QUAN TRỌNG: Nếu khách muốn trao đổi trực tiếp với người quản lý, khiếu nại, yêu cầu hoàn tiền, đàm phán giá đoàn/sự kiện, hoặc câu hỏi vượt quá thông tin có sẵn và cần quản lý quyết định, hãy đặt escalateToManager=true.\n" +
                    "Chỉ trả về JSON thuần đúng cấu trúc: {\"reply\":\"...\",\"escalateToManager\":false,\"reason\":\"\"}";

                var historyText = new StringBuilder();
                foreach (var (role, content) in recentHistory.TakeLast(6))
                {
                    historyText.AppendLine($"{role}: {content}");
                }
                historyText.AppendLine($"Customer: {customerMessage}");

                var payload = new
                {
                    contents = new[]
                    {
                        new
                        {
                            role = "user",
                            parts = new[] { new { text = systemPrompt + "\n\nLịch sử hội thoại:\n" + historyText } }
                        }
                    },
                    generationConfig = new
                    {
                        temperature = 0.3,
                        responseMimeType = "application/json"
                    }
                };

                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.GeminiModel}:generateContent?key={Uri.EscapeDataString(_options.GeminiApiKey)}";
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(_options.TimeoutSeconds, 4, 30)));

                using var req = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
                };

                using var resp = await _http.SendAsync(req, cts.Token);
                if (!resp.IsSuccessStatusCode) return null;

                var raw = await resp.Content.ReadAsStringAsync(cts.Token);
                using var doc = JsonDocument.Parse(raw);
                var text = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (string.IsNullOrWhiteSpace(text)) return null;

                using var parsed = JsonDocument.Parse(text);
                var reply = parsed.RootElement.TryGetProperty("reply", out var rProp) ? rProp.GetString() : null;
                var escalate = parsed.RootElement.TryGetProperty("escalateToManager", out var eProp) && eProp.GetBoolean();
                var reason = parsed.RootElement.TryGetProperty("reason", out var rsProp) ? rsProp.GetString() : null;

                if (string.IsNullOrWhiteSpace(reply)) return null;

                return new ChatBotReplyResult
                {
                    Reply = reply.Trim(),
                    ShouldEscalateToManager = escalate,
                    EscalationReason = escalate ? (string.IsNullOrWhiteSpace(reason) ? "AI chuyển tiếp sang Quản lý" : reason) : null,
                    Source = "GeminiAI"
                };
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không gọi được Gemini API, chuyển về AI nội bộ kết nối SQL Server.");
                return null;
            }
        }

        private async Task<ChatBotReplyResult> BuildLocalDatabaseReplyAsync(
            string rawMessage,
            string normalized,
            CancellationToken ct)
        {
            // Kiểm tra mã đặt phòng (VD: CC-202612-1001)
            var bookingMatch = Regex.Match(rawMessage, @"\bCC-\d{6}-\d{3,6}\b", RegexOptions.IgnoreCase);
            if (bookingMatch.Success)
            {
                var code = bookingMatch.Value.ToUpperInvariant();
                var booking = await _db.Bookings
                    .Include(b => b.Guest)
                    .FirstOrDefaultAsync(b => b.BookingCode == code, ct);

                if (booking != null)
                {
                    return new ChatBotReplyResult
                    {
                        Reply = $"Thông tin đơn đặt phòng **{booking.BookingCode}**:\n" +
                                $"• Khách hàng: {booking.Guest?.FullName ?? "Quý khách"}\n" +
                                $"• Nhận phòng: {booking.CheckInDate:dd/MM/yyyy} — Trả phòng: {booking.CheckOutDate:dd/MM/yyyy}\n" +
                                $"• Trạng thái: **{booking.Status}**\n" +
                                $"• Tổng tiền dự kiến: **{booking.TotalAmount:N0} VNĐ**\n\n" +
                                "Nếu Quý khách cần thay đổi lịch gấp hoặc trao đổi trực tiếp, hãy nhắn **\"Gặp quản lý\"** để em chuyển ngay ạ."
                    };
                }

                return new ChatBotReplyResult
                {
                    Reply = $"Em chưa tìm thấy đơn đặt phòng mã **{code}** trong hệ thống. Quý khách vui lòng kiểm tra lại mã hoặc nhắn **\"Gặp quản lý\"** để được kiểm tra trực tiếp ạ."
                };
            }

            // Chào hỏi
            if (Regex.IsMatch(normalized, @"^(xin chao|chao|hello|hi|alo|good morning|good evening)\b"))
            {
                return new ChatBotReplyResult
                {
                    Reply = "Xin chào Quý khách! Em là **Trợ lý AI Khách sạn Công Chúa 5★**.\n" +
                            "Em có thể hỗ trợ ngay về:\n" +
                            "• Bảng giá phòng & kiểm tra phòng trống\n" +
                            "• Nhà hàng, Spa, hồ bơi & tiện ích 5 sao\n" +
                            "• Ưu đãi hiện có & thanh toán Ví MoMo\n" +
                            "• Giờ nhận/trả phòng & tra cứu mã đơn (VD: CC-202612-1001)\n\n" +
                            "Nếu Quý khách cần **trao đổi trực tiếp**, chỉ cần nhắn **\"Gặp quản lý\"** hoặc bấm nút **Chuyển Quản lý** bên dưới nhé!"
                };
            }

            // Hỏi về phòng / giá phòng / phòng trống
            if (ContainsAny(normalized, "phong", "gia", "bang gia", "hang phong", "suite", "deluxe", "presidential", "phong trong", "bao nhieu tien"))
            {
                var roomTypes = await _db.RoomTypes.OrderBy(r => r.BasePrice).ToListAsync(ct);
                var availableCount = await _db.Rooms.CountAsync(r => r.Status == "Available", ct);

                var sb = new StringBuilder();
                sb.AppendLine($"Hiện tại Khách sạn Công Chúa 5★ có **{availableCount} phòng sẵn sàng đón khách** với các hạng phòng:");
                foreach (var rt in roomTypes)
                {
                    sb.AppendLine($"• **{rt.Name}** ({rt.AreaSqm}m²): **{rt.BasePrice:N0} VNĐ/đêm** (Tối đa {rt.MaxAdults} người lớn)");
                }
                sb.Append("\nQuý khách có thể đặt trực tiếp tại mục **Đặt phòng ngay** trên website. Nếu muốn báo giá đoàn hoặc yêu cầu đặc biệt, hãy nhắn **\"Gặp quản lý\"** ạ!");

                return new ChatBotReplyResult { Reply = sb.ToString() };
            }

            // Hỏi về thanh toán / MoMo / đặt cọc
            if (ContainsAny(normalized, "thanh toan", "momo", "dat coc", "coc", "chuyen khoan", "the tin dung", "hoa don"))
            {
                return new ChatBotReplyResult
                {
                    Reply = "Khách sạn Công Chúa 5★ hỗ trợ linh hoạt các phương thức thanh toán:\n" +
                            "• **Ví điện tử MoMo** (cổng thanh toán độc lập, xác thực chữ ký HMAC-SHA256 & IPN tự động)\n" +
                            "• **Chuyển khoản QR ngân hàng** & **Thẻ tín dụng Visa/Mastercard**\n" +
                            "• Hỗ trợ **Đặt cọc 30%** giữ phòng hoặc **Thanh toán toàn bộ 100%**\n\n" +
                            "Nếu Quý khách gặp sự cố giao dịch hoặc cần đối soát/hoàn tiền, vui lòng nhắn **\"Gặp quản lý\"** để được xử lý ngay ạ!"
                };
            }

            // Hỏi về ưu đãi / khuyến mãi
            if (ContainsAny(normalized, "uu dai", "khuyen mai", "giam gia", "voucher", "combo", "offer"))
            {
                var offers = await _db.Offers.Where(o => o.IsActive).Take(4).ToListAsync(ct);
                if (offers.Count > 0)
                {
                    var sb = new StringBuilder("Các chương trình **Ưu đãi đặc quyền** đang áp dụng tại Khách sạn Công Chúa 5★:\n");
                    foreach (var o in offers)
                    {
                        sb.AppendLine($"• **{o.Title}** ({o.Badge}): {o.Summary}");
                    }
                    sb.Append("\nQuý khách xem chi tiết tại trang **Ưu đãi** hoặc nhắn **\"Gặp quản lý\"** nếu cần thiết kế gói riêng ạ!");
                    return new ChatBotReplyResult { Reply = sb.ToString() };
                }
            }

            // Hỏi về nhà hàng / ẩm thực / đặt bàn / dịch vụ / spa / hồ bơi
            if (ContainsAny(normalized, "nha hang", "an uong", "dat ban", "buffet", "spa", "ho boi", "gym", "tien ich", "dich vu", "dua don", "san bay"))
            {
                var services = await _db.Services.Where(s => s.IsActive).Take(6).ToListAsync(ct);
                var sb = new StringBuilder("Khách sạn Công Chúa 5★ mang đến hệ thống ẩm thực & tiện ích đẳng cấp:\n");
                sb.AppendLine("• **3 Nhà hàng & Lounge**: L'Orangerie All-Day Dining, Nhà hàng Quảng Đông & Lam River Sky Lounge");
                foreach (var s in services)
                {
                    sb.AppendLine($"• **{s.Name}**: {(s.Price > 0 ? $"{s.Price:N0} VNĐ" : "Miễn phí cho khách lưu trú")}");
                }
                sb.Append("\nQuý khách có thể đặt bàn/dịch vụ trực tiếp trên mục **Nhà hàng** & **Tiện ích** ạ!");
                return new ChatBotReplyResult { Reply = sb.ToString() };
            }

            // Hỏi về giờ check-in / check-out
            if (ContainsAny(normalized, "check in", "check-in", "checkin", "check out", "check-out", "checkout", "gio nhan phong", "gio tra phong", "nhan phong som", "tra phong muon"))
            {
                var checkIn = await GetSettingAsync("CheckInTime", "14:00", ct);
                var checkOut = await GetSettingAsync("CheckOutTime", "12:00", ct);
                return new ChatBotReplyResult
                {
                    Reply = $"Thời gian tiêu chuẩn tại Khách sạn Công Chúa 5★:\n" +
                            $"• **Nhận phòng (Check-in):** từ **{checkIn}**\n" +
                            $"• **Trả phòng (Check-out):** trước **{checkOut}**\n\n" +
                            "Nếu Quý khách muốn yêu cầu nhận phòng sớm hoặc trả phòng muộn, hãy nhắn **\"Gặp quản lý\"** để em chuyển bộ phận điều phối hỗ trợ trực tiếp ạ!"
                };
            }

            // Hỏi về địa chỉ / liên hệ / hotline
            if (ContainsAny(normalized, "dia chi", "o dau", "vi tri", "hotline", "so dien thoai", "sdt", "email", "lien he"))
            {
                var address = await GetSettingAsync("Address", "Số 18 Đại lộ Lê Nin, TP. Vinh, Tỉnh Nghệ An", ct);
                var hotline = await GetSettingAsync("Hotline", "+84 238 388 9999", ct);
                var email = await GetSettingAsync("Email", "reservations@congchuahotel.vn", ct);
                return new ChatBotReplyResult
                {
                    Reply = $"Thông tin liên hệ **Khách sạn Công Chúa 5★**:\n" +
                            $"• **Địa chỉ:** {address}\n" +
                            $"• **Hotline 24/7:** {hotline}\n" +
                            $"• **Email:** {email}\n\n" +
                            "Hoặc Quý khách có thể nhắn **\"Gặp quản lý\"** để trò chuyện trực tiếp ngay tại khung chat này!"
                };
            }

            // Cảm ơn / tạm biệt
            if (ContainsAny(normalized, "cam on", "thank", "tam biet", "bye"))
            {
                return new ChatBotReplyResult
                {
                    Reply = "Rất hân hạnh được phục vụ Quý khách! Chúc Quý khách có những trải nghiệm thật tuyệt vời tại **Khách sạn Công Chúa 5★**. Nếu cần thêm bất kỳ hỗ trợ nào, em luôn sẵn sàng ạ!"
                };
            }

            // Câu hỏi dài hoặc không khớp intent chuẩn -> gợi ý rõ hoặc tự chuyển quản lý nếu mang tính trao đổi riêng
            if (rawMessage.Trim().Length >= 70 || ContainsAny(normalized, "giup toi", "tu van", "thac mac", "hoi rieng", "yeu cau dac biet", "xac nhan giup"))
            {
                return new ChatBotReplyResult
                {
                    ShouldEscalateToManager = true,
                    EscalationReason = "Câu hỏi cần trao đổi trực tiếp / tư vấn chuyên sâu",
                    Source = "SmartFallbackEscalation",
                    Reply = "Câu hỏi này cần sự tư vấn chi tiết hơn từ đội ngũ điều hành. Em đã **chuyển tin nhắn của Quý khách đến Người Quản lý Khách sạn Công Chúa 5★** để trao đổi trực tiếp ngay ạ!\n\n" +
                            "Quý khách vui lòng giữ khung chat hoặc để lại số điện thoại để Quản lý hỗ trợ nhanh nhất."
                };
            }

            return new ChatBotReplyResult
            {
                Reply = "Em đã nhận được tin nhắn của Quý khách! Hiện em có thể hỗ trợ nhanh các thông tin về **Bảng giá phòng**, **Ưu đãi**, **Nhà hàng & Spa**, **Giờ Check-in/Check-out**, **Thanh toán MoMo** hoặc **Tra cứu mã đặt phòng**.\n\n" +
                        "Nếu Quý khách muốn **trao đổi trực tiếp với Người Quản lý**, hãy bấm nút **\"Gặp Quản lý\"** ở góc trên hoặc nhắn **\"Gặp quản lý\"** nhé!"
            };
        }

        private async Task<string> BuildHotelContextSummaryAsync(CancellationToken ct)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Khách sạn Công Chúa 5★ - Địa chỉ: Số 18 Đại lộ Lê Nin, TP. Vinh, Nghệ An. Hotline: +84 238 388 9999. Check-in: 14:00, Check-out: 12:00.");
            var roomTypes = await _db.RoomTypes.OrderBy(r => r.BasePrice).ToListAsync(ct);
            sb.AppendLine("Các hạng phòng:");
            foreach (var rt in roomTypes)
            {
                sb.AppendLine($"- {rt.Name} ({rt.AreaSqm}m²): {rt.BasePrice:N0} VNĐ/đêm, tối đa {rt.MaxAdults} người lớn.");
            }
            var avail = await _db.Rooms.CountAsync(r => r.Status == "Available", ct);
            sb.AppendLine($"Số phòng trống hiện tại: {avail}.");
            sb.AppendLine("Thanh toán: Ví điện tử MoMo (cổng độc lập có IPN & HMAC-SHA256), Chuyển khoản QR, Thẻ Visa/Mastercard; hỗ trợ đặt cọc 30% hoặc thanh toán toàn bộ.");
            return sb.ToString();
        }

        private async Task<string> GetSettingAsync(string key, string fallback, CancellationToken ct)
        {
            var s = await _db.HotelSettings.FirstOrDefaultAsync(x => x.Key == key, ct);
            return string.IsNullOrWhiteSpace(s?.Value) ? fallback : s.Value;
        }

        private static bool ContainsAny(string text, params string[] terms)
        {
            foreach (var t in terms)
            {
                if (text.Contains(t, StringComparison.Ordinal)) return true;
            }
            return false;
        }

        private static string NormalizeVietnamese(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var lower = input.ToLowerInvariant().Replace('đ', 'd');
            var formD = lower.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (var ch in formD)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }
            return Regex.Replace(sb.ToString().Normalize(NormalizationForm.FormC), @"\s+", " ").Trim();
        }
    }
}
