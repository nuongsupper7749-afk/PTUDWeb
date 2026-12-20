using System.Security.Claims;
using CongChua.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CongChua.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Manager")]
    public class ChatSupportController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public ChatSupportController(CongChuaHotelContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(int? id, string? filter)
        {
            ViewData["Title"] = "Tin nhắn khách hàng & Bot AI";
            ViewBag.SelectedSessionId = id;
            ViewBag.Filter = string.IsNullOrWhiteSpace(filter) ? "manager" : filter;

            ViewBag.WaitingCount = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.WaitingManager);
            ViewBag.HandlingCount = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.ManagerHandling);
            ViewBag.BotCount = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.BotHandling);
            ViewBag.ClosedCount = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.Closed);

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> UnreadCountJson()
        {
            var waiting = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.WaitingManager);
            var unread = await _db.ChatSessions
                .Where(s => s.Status == ChatSessionStatuses.WaitingManager || s.Status == ChatSessionStatuses.ManagerHandling)
                .SumAsync(s => s.UnreadForManager);
            return Json(new { waiting, unread });
        }

        [HttpGet]
        public async Task<IActionResult> ListJson(string? filter = "manager")
        {
            var q = _db.ChatSessions
                .Include(s => s.AssignedManager)
                .AsQueryable();

            q = filter switch
            {
                "waiting" => q.Where(s => s.Status == ChatSessionStatuses.WaitingManager),
                "handling" => q.Where(s => s.Status == ChatSessionStatuses.ManagerHandling),
                "bot" => q.Where(s => s.Status == ChatSessionStatuses.BotHandling),
                "closed" => q.Where(s => s.Status == ChatSessionStatuses.Closed),
                "all" => q,
                _ => q.Where(s => s.Status == ChatSessionStatuses.WaitingManager || s.Status == ChatSessionStatuses.ManagerHandling)
            };

            var list = await q
                .OrderByDescending(s => s.Status == ChatSessionStatuses.WaitingManager)
                .ThenByDescending(s => s.UpdatedAt)
                .Take(100)
                .Select(s => new
                {
                    s.SessionId,
                    s.CustomerName,
                    s.CustomerEmail,
                    s.CustomerPhone,
                    s.Status,
                    s.EscalationReason,
                    s.LastMessagePreview,
                    s.UnreadForManager,
                    AssignedManagerName = s.AssignedManager != null ? s.AssignedManager.FullName : null,
                    UpdatedAt = s.UpdatedAt.ToString("HH:mm dd/MM")
                })
                .ToListAsync();

            var counts = new
            {
                waiting = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.WaitingManager),
                handling = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.ManagerHandling),
                bot = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.BotHandling),
                closed = await _db.ChatSessions.CountAsync(s => s.Status == ChatSessionStatuses.Closed)
            };

            return Json(new { sessions = list, counts });
        }

        [HttpGet]
        public async Task<IActionResult> ThreadJson(int id)
        {
            var session = await _db.ChatSessions
                .Include(s => s.AssignedManager)
                .Include(s => s.Messages.OrderBy(m => m.MessageId))
                .FirstOrDefaultAsync(s => s.SessionId == id);

            if (session == null) return NotFound();

            if (session.UnreadForManager > 0)
            {
                session.UnreadForManager = 0;
                await _db.SaveChangesAsync();
            }

            return Json(new
            {
                session.SessionId,
                session.CustomerName,
                session.CustomerEmail,
                session.CustomerPhone,
                session.Status,
                session.EscalationReason,
                AssignedManagerName = session.AssignedManager?.FullName,
                CreatedAt = session.CreatedAt.ToString("HH:mm dd/MM/yyyy"),
                EscalatedAt = session.EscalatedAt?.ToString("HH:mm dd/MM/yyyy"),
                messages = session.Messages.OrderBy(m => m.MessageId).Select(m => new
                {
                    m.MessageId,
                    m.SenderRole,
                    m.SenderName,
                    m.Content,
                    m.IsEscalationTrigger,
                    CreatedAt = m.CreatedAt.ToString("HH:mm dd/MM")
                })
            });
        }

        public record ManagerReplyRequest(int SessionId, string Message);

        [HttpPost]
        public async Task<IActionResult> Reply([FromBody] ManagerReplyRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Message))
                return BadRequest(new { error = "Vui lòng nhập nội dung phản hồi." });

            var session = await _db.ChatSessions.FirstOrDefaultAsync(s => s.SessionId == req.SessionId);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            var managerId = GetCurrentUserId();
            var managerName = User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Quản lý Khách sạn";

            var wasNotManager = session.Status != ChatSessionStatuses.ManagerHandling;
            session.Status = ChatSessionStatuses.ManagerHandling;
            session.AssignedManagerId = managerId;
            session.UnreadForManager = 0;
            session.ClosedAt = null;
            session.UpdatedAt = DateTime.Now;

            if (wasNotManager)
            {
                _db.ChatMessages.Add(new ChatMessage
                {
                    SessionId = session.SessionId,
                    SenderRole = ChatSenderRoles.System,
                    SenderName = "Hệ thống",
                    Content = $"{managerName} đã tham gia cuộc trò chuyện để hỗ trợ trực tiếp Quý khách.",
                    CreatedAt = DateTime.Now
                });
            }

            var text = req.Message.Trim();
            var msg = new ChatMessage
            {
                SessionId = session.SessionId,
                SenderRole = ChatSenderRoles.Manager,
                SenderName = managerName,
                Content = text,
                CreatedAt = DateTime.Now
            };
            _db.ChatMessages.Add(msg);
            session.LastMessagePreview = text.Length <= 180 ? text : text[..177] + "...";

            await _db.SaveChangesAsync();

            return Json(new
            {
                ok = true,
                session.Status,
                message = new
                {
                    msg.MessageId,
                    msg.SenderRole,
                    msg.SenderName,
                    msg.Content,
                    CreatedAt = msg.CreatedAt.ToString("HH:mm dd/MM")
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> ReturnToBot(int id)
        {
            var session = await _db.ChatSessions.FirstOrDefaultAsync(s => s.SessionId == id);
            if (session == null) return NotFound();

            session.Status = ChatSessionStatuses.BotHandling;
            session.UnreadForManager = 0;
            session.UpdatedAt = DateTime.Now;

            _db.ChatMessages.Add(new ChatMessage
            {
                SessionId = session.SessionId,
                SenderRole = ChatSenderRoles.System,
                SenderName = "Hệ thống",
                Content = "Quản lý đã hoàn tất hỗ trợ trực tiếp. Trợ lý AI Công Chúa sẵn sàng tiếp tục phục vụ Quý khách!",
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Json(new { ok = true, session.Status });
        }

        [HttpPost]
        public async Task<IActionResult> Close(int id)
        {
            var session = await _db.ChatSessions.FirstOrDefaultAsync(s => s.SessionId == id);
            if (session == null) return NotFound();

            session.Status = ChatSessionStatuses.Closed;
            session.UnreadForManager = 0;
            session.ClosedAt = DateTime.Now;
            session.UpdatedAt = DateTime.Now;

            _db.ChatMessages.Add(new ChatMessage
            {
                SessionId = session.SessionId,
                SenderRole = ChatSenderRoles.System,
                SenderName = "Hệ thống",
                Content = "Phiên hỗ trợ đã được đóng. Quý khách có thể nhắn bất cứ lúc nào để mở lại cuộc trò chuyện mới.",
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Json(new { ok = true, session.Status });
        }

        private int? GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var uid) ? uid : null;
        }
    }
}
