using System.Security.Claims;
using CongChua.Models;
using CongChua.Services.Chat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CongChua.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly CongChuaHotelContext _db;
        private readonly IChatBotService _bot;
        private readonly ChatBotOptions _options;

        public ChatController(
            CongChuaHotelContext db,
            IChatBotService bot,
            IOptions<ChatBotOptions> options)
        {
            _db = db;
            _bot = bot;
            _options = options.Value;
        }

        public record InitSessionRequest(string? Token, string? CustomerName, string? CustomerEmail, string? CustomerPhone);
        public record SendMessageRequest(string Token, string Message, string? CustomerName, string? CustomerPhone);
        public record EscalateRequest(string Token, string? Reason, string? CustomerName, string? CustomerPhone);

        [HttpPost("session")]
        public async Task<IActionResult> InitSession([FromBody] InitSessionRequest req, CancellationToken ct)
        {
            ChatSession? session = null;
            if (!string.IsNullOrWhiteSpace(req.Token))
            {
                session = await _db.ChatSessions
                    .Include(s => s.Messages.OrderBy(m => m.MessageId))
                    .FirstOrDefaultAsync(s => s.SessionToken == req.Token.Trim(), ct);
            }

            if (session == null)
            {
                var (userId, authName, authEmail) = GetCurrentCustomerInfo();
                var name = !string.IsNullOrWhiteSpace(req.CustomerName) ? req.CustomerName.Trim()
                    : !string.IsNullOrWhiteSpace(authName) ? authName
                    : "Khách vãng lai";

                session = new ChatSession
                {
                    SessionToken = Guid.NewGuid().ToString("N"),
                    UserId = userId,
                    CustomerName = name,
                    CustomerEmail = !string.IsNullOrWhiteSpace(req.CustomerEmail) ? req.CustomerEmail.Trim() : authEmail,
                    CustomerPhone = string.IsNullOrWhiteSpace(req.CustomerPhone) ? null : req.CustomerPhone.Trim(),
                    Status = ChatSessionStatuses.BotHandling,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                var welcome = new ChatMessage
                {
                    SenderRole = ChatSenderRoles.Bot,
                    SenderName = _options.BotDisplayName,
                    Content = "Xin chào Quý khách! Em là **Trợ lý AI Khách sạn Công Chúa 5★**.\n" +
                              "Quý khách cần tra cứu giá phòng, ưu đãi, nhà hàng hay thanh toán MoMo? Em sẽ trả lời ngay.\n" +
                              "Nếu cần **trao đổi trực tiếp**, hãy bấm nút **\"Gặp Quản lý\"** hoặc nhắn trực tiếp, hệ thống sẽ chuyển ngay tới Người Quản lý ạ!",
                    CreatedAt = DateTime.Now
                };
                session.Messages.Add(welcome);
                session.LastMessagePreview = TrimPreview(welcome.Content);

                _db.ChatSessions.Add(session);
                await _db.SaveChangesAsync(ct);
            }

            return Ok(BuildSessionPayload(session));
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetMessages([FromQuery] string token, [FromQuery] int afterId = 0, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(token)) return BadRequest(new { error = "Thiếu mã phiên." });

            var session = await _db.ChatSessions
                .FirstOrDefaultAsync(s => s.SessionToken == token.Trim(), ct);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            var messages = await _db.ChatMessages
                .Where(m => m.SessionId == session.SessionId && m.MessageId > afterId)
                .OrderBy(m => m.MessageId)
                .Select(m => new
                {
                    m.MessageId,
                    m.SenderRole,
                    m.SenderName,
                    m.Content,
                    m.IsEscalationTrigger,
                    CreatedAt = m.CreatedAt.ToString("HH:mm")
                })
                .ToListAsync(ct);

            return Ok(new
            {
                session.SessionId,
                session.SessionToken,
                session.Status,
                session.EscalationReason,
                messages
            });
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.Message))
                return BadRequest(new { error = "Nội dung tin nhắn không được để trống." });

            var text = req.Message.Trim();
            if (text.Length > 2000) text = text[..2000];

            var session = await _db.ChatSessions
                .Include(s => s.Messages.OrderBy(m => m.MessageId))
                .FirstOrDefaultAsync(s => s.SessionToken == req.Token.Trim(), ct);

            if (session == null) return NotFound(new { error = "Phiên trò chuyện không tồn tại." });

            if (!string.IsNullOrWhiteSpace(req.CustomerName))
                session.CustomerName = req.CustomerName.Trim();
            if (!string.IsNullOrWhiteSpace(req.CustomerPhone))
                session.CustomerPhone = req.CustomerPhone.Trim();

            // Nếu phiên đã đóng trước đó và khách nhắn lại -> mở lại với Bot
            if (session.Status == ChatSessionStatuses.Closed)
            {
                session.Status = ChatSessionStatuses.BotHandling;
                session.ClosedAt = null;
            }

            var customerMsg = new ChatMessage
            {
                SessionId = session.SessionId,
                SenderRole = ChatSenderRoles.Customer,
                SenderName = session.CustomerName,
                Content = text,
                CreatedAt = DateTime.Now
            };
            _db.ChatMessages.Add(customerMsg);
            session.LastMessagePreview = TrimPreview(text);
            session.UpdatedAt = DateTime.Now;

            var newMessages = new List<ChatMessage> { customerMsg };

            // Nếu đã chuyển cho Quản lý -> KHÔNG để Bot chen vào, chỉ gửi thẳng cho Quản lý & tăng UnreadForManager
            if (session.Status == ChatSessionStatuses.WaitingManager || session.Status == ChatSessionStatuses.ManagerHandling)
            {
                session.UnreadForManager += 1;
                await _db.SaveChangesAsync(ct);

                return Ok(new
                {
                    session.Status,
                    session.EscalationReason,
                    escalated = false,
                    newMessages = newMessages.Select(ToDto)
                });
            }

            // Đang ở chế độ Bot AI -> gọi IChatBotService
            var history = session.Messages
                .TakeLast(8)
                .Select(m => (m.SenderRole, m.Content))
                .ToList();

            var aiResult = await _bot.GenerateReplyAsync(text, history, ct);

            if (aiResult.ShouldEscalateToManager)
            {
                customerMsg.IsEscalationTrigger = true;
                session.Status = ChatSessionStatuses.WaitingManager;
                session.EscalationReason = aiResult.EscalationReason ?? "Khách yêu cầu trao đổi trực tiếp";
                session.EscalatedAt = DateTime.Now;
                session.UnreadForManager += 1;
            }

            var botMsg = new ChatMessage
            {
                SessionId = session.SessionId,
                SenderRole = ChatSenderRoles.Bot,
                SenderName = _options.BotDisplayName,
                Content = aiResult.Reply,
                IsEscalationTrigger = aiResult.ShouldEscalateToManager,
                CreatedAt = DateTime.Now
            };
            _db.ChatMessages.Add(botMsg);
            newMessages.Add(botMsg);

            if (aiResult.ShouldEscalateToManager)
            {
                var sysMsg = new ChatMessage
                {
                    SessionId = session.SessionId,
                    SenderRole = ChatSenderRoles.System,
                    SenderName = "Hệ thống",
                    Content = $"Đã chuyển cuộc trò chuyện đến Người Quản lý ({session.EscalationReason}). Quản lý sẽ phản hồi trực tiếp tại đây.",
                    CreatedAt = DateTime.Now
                };
                _db.ChatMessages.Add(sysMsg);
                newMessages.Add(sysMsg);
            }

            session.LastMessagePreview = TrimPreview(text);
            session.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync(ct);

            return Ok(new
            {
                session.Status,
                session.EscalationReason,
                escalated = aiResult.ShouldEscalateToManager,
                source = aiResult.Source,
                newMessages = newMessages.Select(ToDto)
            });
        }

        [HttpPost("escalate")]
        public async Task<IActionResult> EscalateToManager([FromBody] EscalateRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Token)) return BadRequest(new { error = "Thiếu mã phiên." });

            var session = await _db.ChatSessions.FirstOrDefaultAsync(s => s.SessionToken == req.Token.Trim(), ct);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            if (!string.IsNullOrWhiteSpace(req.CustomerName))
                session.CustomerName = req.CustomerName.Trim();
            if (!string.IsNullOrWhiteSpace(req.CustomerPhone))
                session.CustomerPhone = req.CustomerPhone.Trim();

            if (session.Status != ChatSessionStatuses.WaitingManager && session.Status != ChatSessionStatuses.ManagerHandling)
            {
                session.Status = ChatSessionStatuses.WaitingManager;
                session.EscalationReason = string.IsNullOrWhiteSpace(req.Reason)
                    ? "Khách chủ động bấm nút Gặp Quản lý trực tiếp"
                    : req.Reason.Trim();
                session.EscalatedAt = DateTime.Now;
                session.UpdatedAt = DateTime.Now;
                session.UnreadForManager += 1;

                var sysMsg = new ChatMessage
                {
                    SessionId = session.SessionId,
                    SenderRole = ChatSenderRoles.System,
                    SenderName = "Hệ thống",
                    Content = "Cuộc trò chuyện đã được chuyển trực tiếp đến Người Quản lý Khách sạn Công Chúa 5★. Quý khách có thể nhắn nội dung cần trao đổi ngay bên dưới!",
                    IsEscalationTrigger = true,
                    CreatedAt = DateTime.Now
                };
                _db.ChatMessages.Add(sysMsg);
                await _db.SaveChangesAsync(ct);

                return Ok(new { session.Status, session.EscalationReason, message = ToDto(sysMsg) });
            }

            return Ok(new { session.Status, session.EscalationReason, alreadyEscalated = true });
        }

        private (int? UserId, string? FullName, string? Email) GetCurrentCustomerInfo()
        {
            if (User.Identity?.IsAuthenticated != true) return (null, null, null);
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? uid = int.TryParse(idClaim, out var parsed) ? parsed : null;
            var fullName = User.FindFirstValue("FullName") ?? User.Identity.Name;
            var email = User.FindFirstValue(ClaimTypes.Email);
            return (uid, fullName, email);
        }

        private static object BuildSessionPayload(ChatSession session) => new
        {
            session.SessionId,
            session.SessionToken,
            session.CustomerName,
            session.CustomerPhone,
            session.Status,
            session.EscalationReason,
            messages = session.Messages.OrderBy(m => m.MessageId).Select(ToDto)
        };

        private static object ToDto(ChatMessage m) => new
        {
            m.MessageId,
            m.SenderRole,
            m.SenderName,
            m.Content,
            m.IsEscalationTrigger,
            CreatedAt = m.CreatedAt.ToString("HH:mm")
        };

        private static string TrimPreview(string text)
        {
            var clean = text.Replace("\r", " ").Replace("\n", " ").Trim();
            return clean.Length <= 180 ? clean : clean[..177] + "...";
        }
    }
}
