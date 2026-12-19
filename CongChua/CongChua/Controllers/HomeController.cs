using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    public class HomeController : Controller
    {
        private readonly CongChuaHotelContext _db;

        public HomeController(CongChuaHotelContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            ViewBag.FeaturedRooms = await _db.RoomTypes
                .Where(r => r.IsActive)
                .OrderBy(r => r.BasePrice)
                .Take(3)
                .ToListAsync();
            ViewBag.LatestReviews = await _db.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .Take(3)
                .ToListAsync();
            return View();
        }

        public IActionResult About() => View();

        [HttpGet]
        public IActionResult Contact() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(string fullName, string email, string? phone, string? subject, string message)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "Vui lòng điền đầy đủ họ tên, email và nội dung liên hệ.";
                return View();
            }

            _db.ContactMessages.Add(new ContactMessage
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Phone = phone?.Trim(),
                Subject = string.IsNullOrWhiteSpace(subject) ? "Yêu cầu tư vấn" : subject.Trim(),
                Message = message.Trim(),
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn quý khách đã liên hệ! Đội ngũ Concierge Công Chúa sẽ phản hồi trong vòng 30 phút.";
            return RedirectToAction(nameof(Contact));
        }

        public IActionResult Gallery() => View();
        public IActionResult Faq() => View();
        public IActionResult Policies() => View();
        public IActionResult Privacy() => View();

        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            var reviews = await _db.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            ViewBag.RoomTypes = await _db.RoomTypes.Where(r => r.IsActive).Select(r => r.Name).ToListAsync();
            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reviews(string guestName, string? location, int rating, string? roomStayed, string comment)
        {
            if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Vui lòng nhập họ tên và nội dung đánh giá.";
                return RedirectToAction(nameof(Reviews));
            }

            _db.Reviews.Add(new Review
            {
                GuestName = guestName.Trim(),
                Location = string.IsNullOrWhiteSpace(location) ? "Việt Nam" : location.Trim(),
                Rating = Math.Clamp(rating, 1, 5),
                RoomStayed = string.IsNullOrWhiteSpace(roomStayed) ? "Deluxe King River View" : roomStayed.Trim(),
                Comment = comment.Trim(),
                IsApproved = true,
                CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Cảm ơn quý khách đã gửi đánh giá trải nghiệm tại Khách sạn Công Chúa!";
            return RedirectToAction(nameof(Reviews));
        }

        public IActionResult HttpStatus(int code)
        {
            Response.StatusCode = code;
            if (code == 404) return View("~/Views/Shared/NotFound.cshtml");
            return View("~/Views/Shared/Error.cshtml", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
