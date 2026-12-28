using System.Security.Claims;
using CongChua.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CongChua.Areas.QuanTri.Controllers
{
    [Area("QuanTri")]
    [Authorize(Roles = "Admin,Manager")]
    public class HoTroTroChuyenController : Controller
    {
        private readonly CongChuaContext _db;

        public HoTroTroChuyenController(CongChuaContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> DanhSach(int? id, string? filter)
        {
            ViewData["Title"] = "Tin nhắn khách hàng & Bot AI";
            ViewBag.SelectedSessionId = id;
            ViewBag.Filter = string.IsNullOrWhiteSpace(filter) ? "manager" : filter;

            ViewBag.WaitingCount = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy);
            ViewBag.HandlingCount = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy);
            ViewBag.BotCount = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.BotXuLy);
            ViewBag.ClosedCount = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.DaDong);

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> SoChuaDocJson()
        {
            var waiting = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy);
            var unread = await _db.PhienTroChuyen
                .Where(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy || s.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy)
                .SumAsync(s => s.ChuaDocQuanLy);
            return Json(new { waiting, unread });
        }

        [HttpGet]
        public async Task<IActionResult> DanhSachJson(string? filter = "manager")
        {
            var q = _db.PhienTroChuyen
                .Include(s => s.QuanLyPhuTrach)
                .AsQueryable();

            q = filter switch
            {
                "waiting" => q.Where(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy),
                "handling" => q.Where(s => s.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy),
                "bot" => q.Where(s => s.TrangThai == TrangThaiPhienTroChuyen.BotXuLy),
                "closed" => q.Where(s => s.TrangThai == TrangThaiPhienTroChuyen.DaDong),
                "all" => q,
                _ => q.Where(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy || s.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy)
            };

            var list = await q
                .OrderByDescending(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy)
                .ThenByDescending(s => s.NgayCapNhat)
                .Take(100)
                .Select(s => new
                {
                    sessionId = s.MaPhien,
                    customerName = s.TenKhach,
                    customerEmail = s.EmailKhach,
                    customerPhone = s.SoDienThoai,
                    status = s.TrangThai,
                    escalationReason = s.LyDoChuyenQuanLy,
                    lastMessagePreview = s.TinNhanCuoi,
                    unreadForManager = s.ChuaDocQuanLy,
                    assignedManagerName = s.QuanLyPhuTrach != null ? s.QuanLyPhuTrach.HoTen : null,
                    updatedAt = s.NgayCapNhat.ToString("HH:mm dd/MM")
                })
                .ToListAsync();

            var counts = new
            {
                waiting = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.ChoQuanLy),
                handling = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.QuanLyXuLy),
                bot = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.BotXuLy),
                closed = await _db.PhienTroChuyen.CountAsync(s => s.TrangThai == TrangThaiPhienTroChuyen.DaDong)
            };

            return Json(new { sessions = list, counts });
        }

        [HttpGet]
        public async Task<IActionResult> ChiTietPhienJson(int id)
        {
            var session = await _db.PhienTroChuyen
                .Include(s => s.QuanLyPhuTrach)
                .Include(s => s.TinNhanTroChuyens.OrderBy(m => m.MaTinNhan))
                .FirstOrDefaultAsync(s => s.MaPhien == id);

            if (session == null) return NotFound();

            if (session.ChuaDocQuanLy > 0)
            {
                session.ChuaDocQuanLy = 0;
                await _db.SaveChangesAsync();
            }

            return Json(new
            {
                sessionId = session.MaPhien,
                customerName = session.TenKhach,
                customerEmail = session.EmailKhach,
                customerPhone = session.SoDienThoai,
                status = session.TrangThai,
                escalationReason = session.LyDoChuyenQuanLy,
                assignedManagerName = session.QuanLyPhuTrach?.HoTen,
                createdAt = session.NgayTao.ToString("HH:mm dd/MM/yyyy"),
                escalatedAt = session.NgayChuyenQuanLy?.ToString("HH:mm dd/MM/yyyy"),
                messages = session.TinNhanTroChuyens.OrderBy(m => m.MaTinNhan).Select(m => new
                {
                    messageId = m.MaTinNhan,
                    senderRole = m.VaiTroNguoiGui,
                    senderName = m.TenNguoiGui,
                    content = m.NoiDung,
                    isEscalationTrigger = m.LaYeuCauGapQuanLy,
                    createdAt = m.NgayGui.ToString("HH:mm dd/MM")
                })
            });
        }

        public record ManagerReplyRequest(int MaPhien, string Message);

        [HttpPost]
        public async Task<IActionResult> TraLoi([FromBody] ManagerReplyRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Message))
                return BadRequest(new { error = "Vui lòng nhập nội dung phản hồi." });

            var session = await _db.PhienTroChuyen.FirstOrDefaultAsync(s => s.MaPhien == req.MaPhien);
            if (session == null) return NotFound(new { error = "Không tìm thấy phiên trò chuyện." });

            var managerId = GetCurrentUserId();
            var managerName = User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Quản lý Khách sạn";

            var wasNotManager = session.TrangThai != TrangThaiPhienTroChuyen.QuanLyXuLy;
            session.TrangThai = TrangThaiPhienTroChuyen.QuanLyXuLy;
            session.MaQuanLyPhuTrach = managerId;
            session.ChuaDocQuanLy = 0;
            session.NgayDong = null;
            session.NgayCapNhat = DateTime.Now;

            if (wasNotManager)
            {
                _db.TinNhanTroChuyen.Add(new TinNhanTroChuyen
                {
                    MaPhien = session.MaPhien,
                    VaiTroNguoiGui = VaiTroGuiTinNhan.HeThong,
                    TenNguoiGui = "Hệ thống",
                    NoiDung = $"{managerName} đã tham gia cuộc trò chuyện để hỗ trợ trực tiếp Quý khách.",
                    NgayGui = DateTime.Now
                });
            }

            var text = req.Message.Trim();
            var msg = new TinNhanTroChuyen
            {
                MaPhien = session.MaPhien,
                VaiTroNguoiGui = VaiTroGuiTinNhan.QuanLy,
                TenNguoiGui = managerName,
                NoiDung = text,
                NgayGui = DateTime.Now
            };
            _db.TinNhanTroChuyen.Add(msg);
            session.TinNhanCuoi = text.Length <= 180 ? text : text[..177] + "...";

            await _db.SaveChangesAsync();

            return Json(new
            {
                ok = true,
                session.TrangThai,
                message = new
                {
                    msg.MaTinNhan,
                    msg.VaiTroNguoiGui,
                    msg.TenNguoiGui,
                    msg.NoiDung,
                    CreatedAt = msg.NgayGui.ToString("HH:mm dd/MM")
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> TraVeBot(int id)
        {
            var session = await _db.PhienTroChuyen.FirstOrDefaultAsync(s => s.MaPhien == id);
            if (session == null) return NotFound();

            session.TrangThai = TrangThaiPhienTroChuyen.BotXuLy;
            session.ChuaDocQuanLy = 0;
            session.NgayCapNhat = DateTime.Now;

            _db.TinNhanTroChuyen.Add(new TinNhanTroChuyen
            {
                MaPhien = session.MaPhien,
                VaiTroNguoiGui = VaiTroGuiTinNhan.HeThong,
                TenNguoiGui = "Hệ thống",
                NoiDung = "Quản lý đã hoàn tất hỗ trợ trực tiếp. Trợ lý AI Công Chúa sẵn sàng tiếp tục phục vụ Quý khách!",
                NgayGui = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Json(new { ok = true, session.TrangThai });
        }

        [HttpPost]
        public async Task<IActionResult> DongPhien(int id)
        {
            var session = await _db.PhienTroChuyen.FirstOrDefaultAsync(s => s.MaPhien == id);
            if (session == null) return NotFound();

            session.TrangThai = TrangThaiPhienTroChuyen.DaDong;
            session.ChuaDocQuanLy = 0;
            session.NgayDong = DateTime.Now;
            session.NgayCapNhat = DateTime.Now;

            _db.TinNhanTroChuyen.Add(new TinNhanTroChuyen
            {
                MaPhien = session.MaPhien,
                VaiTroNguoiGui = VaiTroGuiTinNhan.HeThong,
                TenNguoiGui = "Hệ thống",
                NoiDung = "Phiên hỗ trợ đã được đóng. Quý khách có thể nhắn bất cứ lúc nào để mở lại cuộc trò chuyện mới.",
                NgayGui = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Json(new { ok = true, session.TrangThai });
        }

        private int? GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var uid) ? uid : null;
        }
    }
}
