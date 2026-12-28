using System.Security.Claims;
using CongChua.Models;
using CongChua.DichVuHeThong.TroChuyen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CongChua.Controllers
{
    [ApiController]
    [Route("api/tro-chuyen")]
    public class TroChuyenController : ControllerBase
    {
        private readonly CongChuaContext _db;
        private readonly IDichVuTroLyAI _bot;
        private readonly CauHinhTroLyAI _options;

        public TroChuyenController(
            CongChuaContext db,
            IDichVuTroLyAI bot,
            IOptions<CauHinhTroLyAI> options)
        {
            _db = db;
            _bot = bot;
            _options = options.Value;
        }

        public record InitSessionRequest(string? Token, string? TenKhach, string? EmailKhach, string? SoDienThoai);
        public record SendMessageRequest(string Token, string Message, string? TenKhach, string? SoDienThoai);
        public record EscalateRequest(string Token, string? Reason, string? TenKhach, string? SoDienThoai);

        [HttpPost("phien")]
        public async Task<IActionResult> KhoiTaoPhien([FromBody] InitSessionRequest req, CancellationToken ct)
        {
            PhienTroChuyen? session = null;
            if (!string.IsNullOrWhiteSpace(req.Token))
            {
                session = await _db.PhienTroChuyen
                    .Include(s => s.TinNhanTroChuyens.OrderBy(m => m.MaTinNhan))
                    .FirstOrDefaultAsync(s => s.MaPhienCode == req.Token.Trim(), ct);
            }

            if (session == null)
            {
                var (userId, authName, authEmail) = GetCurrentCustomerInfo();
                var name = !string.IsNullOrWhiteSpace(req.TenKhach) ? req.TenKhach.Trim()
                    : !string.IsNullOrWhiteSpace(authName) ? authName
                    : "Khách vãng lai";

                session = new PhienTroChuyen
                {
                    MaPhienCode = Guid.NewGuid().ToString("N"),
                    MaNguoiDung = userId,
                    TenKhach = name,
                    EmailKhach = !string.IsNullOrWhiteSpace(req.EmailKhach) ? req.EmailKhach.Trim() : authEmail,
                    SoDienThoai = string.IsNullOrWhiteSpace(req.SoDienThoai) ? null : req.SoDienThoai.Trim(),
                    TrangThai = TrangThaiPhienTroChuyen.BotXuLy,
                    NgayTao = DateTime.Now,
                    NgayCapNhat = DateTime.Now
                };

                var welcome = new TinNhanTroChuyen
                {
                    VaiTroNguoiGui = VaiTroGuiTinNhan.Bot,
                    TenNguoiGui = _options.BotDisplayName,
                    NoiDung = "Xin chào Quý khách! Em là **Trợ lý AI Khách sạn Công Chúa 5★**.\n" +
                              "Quý khách cần tra cứu giá phòng, ưu đãi, nhà hàng hay thanh toán MoMo? Em sẽ trả lời ngay.\n" +
                              "Nếu cần **trao đổi trực tiếp**, hãy bấm nút **\"Gặp Quản lý\"** hoặc nhắn trực tiếp, hệ thống sẽ chuyển ngay tới Người Quản lý ạ!",
                    NgayGui = DateTime.Now
                };
                session.TinNhanTroChuyens.Add(welcome);
                session.TinNhanCuoi = TrimPreview(welcome.NoiDung);

                _db.PhienTroChuyen.Add(session);
                await _db.SaveChangesAsync(ct);
            }

            return Ok(BuildSessionPayload(session));
        }

        [HttpGet("tin-nhan")]
        public async Task<IActionResult> LayTinNhan([FromQuery] string token, [FromQuery] int afterId = 0, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(token)) return BadRequest(new { error = "Thiếu mã phiên." });

            var session = await _db.PhienTroChuyen
                .FirstOrDefaultAsync(s => s.MaPhienCode == token.Trim(), ct);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            var messages = await _db.TinNhanTroChuyen
                .Where(m => m.MaPhien == session.MaPhien && m.MaTinNhan > afterId)
                .OrderBy(m => m.MaTinNhan)
                .Select(m => new
                {
                    messageId = m.MaTinNhan,
                    senderRole = m.VaiTroNguoiGui,
                    senderName = m.TenNguoiGui,
                    content = m.NoiDung,
                    isEscalationTrigger = m.LaYeuCauGapQuanLy,
                    createdAt = m.NgayGui.ToString("HH:mm")
                })
                .ToListAsync(ct);

            return Ok(new
            {
                sessionId = session.MaPhien,
                sessionToken = session.MaPhienCode,
                status = session.TrangThai,
                escalationReason = session.LyDoChuyenQuanLy,
                messages
            });
        }

        [HttpPost("gui")]
        public async Task<IActionResult> GuiTinNhan([FromBody] SendMessageRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.Message))
                return BadRequest(new { error = "Nội dung tin nhắn không được để trống." });

            var text = req.Message.Trim();
            if (text.Length > 2000) text = text[..2000];

            var session = await _db.PhienTroChuyen
                .Include(s => s.TinNhanTroChuyens.OrderBy(m => m.MaTinNhan))
                .FirstOrDefaultAsync(s => s.MaPhienCode == req.Token.Trim(), ct);

            if (session == null) return NotFound(new { error = "Phiên trò chuyện không tồn tại." });

            if (!string.IsNullOrWhiteSpace(req.TenKhach))
                session.TenKhach = req.TenKhach.Trim();
            if (!string.IsNullOrWhiteSpace(req.SoDienThoai))
                session.SoDienThoai = req.SoDienThoai.Trim();

            // Nếu phiên đã đóng trước đó và khách nhắn lại -> mở lại với Bot
            if (session.TrangThai == TrangThaiPhienTroChuyen.DaDong)
            {
                session.TrangThai = TrangThaiPhienTroChuyen.BotXuLy;
                session.NgayDong = null;
            }

            var customerMsg = new TinNhanTroChuyen
            {
                MaPhien = session.MaPhien,
                VaiTroNguoiGui = VaiTroGuiTinNhan.KhachHang,
                TenNguoiGui = session.TenKhach,
                NoiDung = text,
                NgayGui = DateTime.Now
            };
            _db.TinNhanTroChuyen.Add(customerMsg);
            session.TinNhanCuoi = TrimPreview(text);
            session.NgayCapNhat = DateTime.Now;

            var newMessages = new List<TinNhanTroChuyen> { customerMsg };

            // Nếu đã chuyển cho Quản lý -> KHÔNG để Bot chen vào, chỉ gửi thẳng cho Quản lý & tăng UnreadForManager
            if (session.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy || session.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy)
            {
                session.ChuaDocQuanLy += 1;
                await _db.SaveChangesAsync(ct);

                return Ok(new
                {
                    session.TrangThai,
                    session.LyDoChuyenQuanLy,
                    escalated = false,
                    newMessages = newMessages.Select(ToDto)
                });
            }

            // Đang ở chế độ Bot AI -> gọi IChatBotService
            var history = session.TinNhanTroChuyens
                .TakeLast(8)
                .Select(m => (m.VaiTroNguoiGui, m.NoiDung))
                .ToList();

            var aiResult = await _bot.TaoPhanHoiAsync(text, history, ct);

            if (aiResult.ShouldEscalateToManager)
            {
                customerMsg.LaYeuCauGapQuanLy = true;
                session.TrangThai = TrangThaiPhienTroChuyen.ChoQuanLy;
                session.LyDoChuyenQuanLy = aiResult.LyDoChuyenQuanLy ?? "Khách yêu cầu trao đổi trực tiếp";
                session.NgayChuyenQuanLy = DateTime.Now;
                session.ChuaDocQuanLy += 1;
            }

            var botMsg = new TinNhanTroChuyen
            {
                MaPhien = session.MaPhien,
                VaiTroNguoiGui = VaiTroGuiTinNhan.Bot,
                TenNguoiGui = _options.BotDisplayName,
                NoiDung = aiResult.Reply,
                LaYeuCauGapQuanLy = aiResult.ShouldEscalateToManager,
                NgayGui = DateTime.Now
            };
            _db.TinNhanTroChuyen.Add(botMsg);
            newMessages.Add(botMsg);

            if (aiResult.ShouldEscalateToManager)
            {
                var sysMsg = new TinNhanTroChuyen
                {
                    MaPhien = session.MaPhien,
                    VaiTroNguoiGui = VaiTroGuiTinNhan.HeThong,
                    TenNguoiGui = "Hệ thống",
                    NoiDung = $"Đã chuyển cuộc trò chuyện đến Người Quản lý ({session.LyDoChuyenQuanLy}). Quản lý sẽ phản hồi trực tiếp tại đây.",
                    NgayGui = DateTime.Now
                };
                _db.TinNhanTroChuyen.Add(sysMsg);
                newMessages.Add(sysMsg);
            }

            session.TinNhanCuoi = TrimPreview(text);
            session.NgayCapNhat = DateTime.Now;
            await _db.SaveChangesAsync(ct);

            return Ok(new
            {
                session.TrangThai,
                session.LyDoChuyenQuanLy,
                escalated = aiResult.ShouldEscalateToManager,
                source = aiResult.Source,
                newMessages = newMessages.Select(ToDto)
            });
        }

        [HttpPost("chuyen-quan-ly")]
        public async Task<IActionResult> ChuyenQuanLy([FromBody] EscalateRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Token)) return BadRequest(new { error = "Thiếu mã phiên." });

            var session = await _db.PhienTroChuyen.FirstOrDefaultAsync(s => s.MaPhienCode == req.Token.Trim(), ct);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            if (!string.IsNullOrWhiteSpace(req.TenKhach))
                session.TenKhach = req.TenKhach.Trim();
            if (!string.IsNullOrWhiteSpace(req.SoDienThoai))
                session.SoDienThoai = req.SoDienThoai.Trim();

            if (session.TrangThai != TrangThaiPhienTroChuyen.ChoQuanLy && session.TrangThai != TrangThaiPhienTroChuyen.QuanLyXuLy)
            {
                session.TrangThai = TrangThaiPhienTroChuyen.ChoQuanLy;
                session.LyDoChuyenQuanLy = string.IsNullOrWhiteSpace(req.Reason)
                    ? "Khách chủ động bấm nút Gặp Quản lý trực tiếp"
                    : req.Reason.Trim();
                session.NgayChuyenQuanLy = DateTime.Now;
                session.NgayCapNhat = DateTime.Now;
                session.ChuaDocQuanLy += 1;

                var sysMsg = new TinNhanTroChuyen
                {
                    MaPhien = session.MaPhien,
                    VaiTroNguoiGui = VaiTroGuiTinNhan.HeThong,
                    TenNguoiGui = "Hệ thống",
                    NoiDung = "Cuộc trò chuyện đã được chuyển trực tiếp đến Người Quản lý Khách sạn Công Chúa 5★. Quý khách có thể nhắn nội dung cần trao đổi ngay bên dưới!",
                    LaYeuCauGapQuanLy = true,
                    NgayGui = DateTime.Now
                };
                _db.TinNhanTroChuyen.Add(sysMsg);
                await _db.SaveChangesAsync(ct);

                return Ok(new { status = session.TrangThai, escalationReason = session.LyDoChuyenQuanLy, message = ToDto(sysMsg) });
            }

            return Ok(new { status = session.TrangThai, escalationReason = session.LyDoChuyenQuanLy, alreadyEscalated = true });
        }

        private (int? MaNguoiDung, string? FullName, string? Email) GetCurrentCustomerInfo()
        {
            if (User.Identity?.IsAuthenticated != true) return (null, null, null);
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? uid = int.TryParse(idClaim, out var parsed) ? parsed : null;
            var fullName = User.FindFirstValue("FullName") ?? User.Identity.Name;
            var email = User.FindFirstValue(ClaimTypes.Email);
            return (uid, fullName, email);
        }

        private static object BuildSessionPayload(PhienTroChuyen session) => new
        {
            sessionId = session.MaPhien,
            sessionToken = session.MaPhienCode,
            customerName = session.TenKhach,
            customerPhone = session.SoDienThoai,
            status = session.TrangThai,
            escalationReason = session.LyDoChuyenQuanLy,
            messages = session.TinNhanTroChuyens.OrderBy(m => m.MaTinNhan).Select(ToDto)
        };

        private static object ToDto(TinNhanTroChuyen m) => new
        {
            messageId = m.MaTinNhan,
            senderRole = m.VaiTroNguoiGui,
            senderName = m.TenNguoiGui,
            content = m.NoiDung,
            isEscalationTrigger = m.LaYeuCauGapQuanLy,
            createdAt = m.NgayGui.ToString("HH:mm")
        };

        private static string TrimPreview(string text)
        {
            var clean = text.Replace("\r", " ").Replace("\n", " ").Trim();
            return clean.Length <= 180 ? clean : clean[..177] + "...";
        }
    }
}
