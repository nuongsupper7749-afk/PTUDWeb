using CongChua.MoHinhXem;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class TrangChuController : Controller
    {
        private readonly CongChuaContext _db;

        public TrangChuController(CongChuaContext db) => _db = db;

        public async Task<IActionResult> DanhSach()
        {
            ViewBag.FeaturedRooms = await _db.LoaiPhong
                .Where(r => r.HoatDong)
                .OrderBy(r => r.GiaCoBan)
                .Take(3)
                .ToListAsync();
            ViewBag.LatestReviews = await _db.DanhGia
                .Where(r => r.DaDuyet)
                .OrderByDescending(r => r.NgayTao)
                .Take(3)
                .ToListAsync();
            return View();
        }

        public IActionResult GioiThieu() => View();

        [HttpGet]
        public IActionResult LienHe() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LienHe(string fullName, string email, string? phone, string? subject, string message)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Vui lòng điền đầy đủ họ tên, email và nội dung liên hệ.";
                return View();
            }

            _db.TinNhanLienHe.Add(new TinNhanLienHe
            {
                HoTen = fullName.Trim(),
                Email = email.Trim(),
                SoDienThoai = phone?.Trim(),
                TieuDe = string.IsNullOrWhiteSpace(subject) ? "Yêu cầu tư vấn" : subject.Trim(),
                NoiDung = message.Trim(),
                NgayTao = DateTime.Now
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn quý khách đã liên hệ! Đội ngũ Concierge Công Chúa sẽ phản hồi trong vòng 30 phút.";
            return RedirectToAction(nameof(LienHe));
        }

        public IActionResult ThuVienAnh() => View();
        public IActionResult CauHoiThuongGap() => View();
        public IActionResult ChinhSach() => View();
        public IActionResult BaoMat() => View();

        [HttpGet]
        public async Task<IActionResult> DanhGia()
        {
            var reviews = await _db.DanhGia
                .Where(r => r.DaDuyet)
                .OrderByDescending(r => r.NgayTao)
                .ToListAsync();
            ViewBag.RoomTypes = await _db.LoaiPhong.Where(r => r.HoatDong).Select(r => r.TenLoaiPhong).ToListAsync();
            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DanhGia(string guestName, string? location, int rating, string? roomStayed, string comment)
        {
            if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Vui lòng nhập họ tên và nội dung đánh giá.";
                return RedirectToAction(nameof(DanhGia));
            }

            _db.DanhGia.Add(new DanhGia
            {
                TenKhach = guestName.Trim(),
                DiaDiem = string.IsNullOrWhiteSpace(location) ? "Việt Nam" : location.Trim(),
                DiemDanhGia = Math.Clamp(rating, 1, 5),
                PhongDaO = string.IsNullOrWhiteSpace(roomStayed) ? "Deluxe King River View" : roomStayed.Trim(),
                BinhLuan = comment.Trim(),
                DaDuyet = true,
                NgayTao = DateTime.Now
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn quý khách đã gửi đánh giá trải nghiệm tại Khách sạn Công Chúa!";
            return RedirectToAction(nameof(DanhGia));
        }

        public IActionResult MaTrangThai(int code)
        {
            Response.StatusCode = code;
            if (code == 404) return View("~/Views/Shared/NotFound.cshtml");
            return View("~/Views/Shared/Error.cshtml", new MoHinhLoi { RequestId = HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Loi()
        {
            return View(new MoHinhLoi { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
