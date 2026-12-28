using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;

namespace CongChua.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiKhachSanController : ControllerBase
    {
        private readonly CongChuaContext _db;

        public ApiKhachSanController(CongChuaContext db) => _db = db;

        [HttpGet("loai-phong")]
        public async Task<IActionResult> LayLoaiPhong()
        {
            var data = await _db.LoaiPhong
                .Where(rt => rt.HoatDong)
                .Select(rt => new
                {
                    rt.MaLoaiPhong,
                    rt.MaCode,
                    rt.TenLoaiPhong,
                    rt.PhanHang,
                    rt.GiaCoBan,
                    rt.GiaCuoiTuan,
                    rt.DienTich,
                    rt.SoNguoiLon,
                    rt.LoaiGiuong,
                    rt.HuongNhin,
                    rt.DuongDanAnh,
                    AvailableCount = rt.Phongs.Count(r => r.HoatDong && r.TrangThai == "Available")
                })
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet("phong-trong")]
        public async Task<IActionResult> KiemTraPhongTrong(DateTime checkin, DateTime checkout)
        {
            if (checkout.Date <= checkin.Date)
                return BadRequest(new { error = "Ngày trả phòng phải sau ngày nhận phòng." });

            var roomTypes = await _db.LoaiPhong.Include(r => r.Phongs).Where(r => r.HoatDong).ToListAsync();
            var nights = await _db.DemDatPhong
                .Include(n => n.DatPhong)
                .Where(n => n.NgayLuuTru >= checkin.Date && n.NgayLuuTru < checkout.Date
                    && n.DatPhong != null && n.DatPhong.TrangThai != "Cancelled" && n.DatPhong.TrangThai != "CheckedOut")
                .ToListAsync();

            var result = roomTypes.Select(rt =>
            {
                var total = rt.Phongs.Count(r => r.HoatDong && r.TrangThai != "Maintenance");
                var maxUsed = 0;
                for (var d = checkin.Date; d < checkout.Date; d = d.AddDays(1))
                    maxUsed = Math.Max(maxUsed, nights.Count(n => n.MaLoaiPhong == rt.MaLoaiPhong && n.NgayLuuTru.Date == d));
                return new
                {
                    rt.MaLoaiPhong,
                    rt.TenLoaiPhong,
                    rt.GiaCoBan,
                    Nights = (checkout.Date - checkin.Date).Days,
                    TotalRooms = total,
                    AvailableRooms = Math.Max(0, total - maxUsed)
                };
            });
            return Ok(result);
        }

        [HttpGet("dat-phong/{code}")]
        public async Task<IActionResult> TraCuuDatPhong(string code)
        {
            var b = await _db.DatPhong
                .Include(x => x.KhachHang)
                .Include(x => x.ChiTietDatPhongs).ThenInclude(br => br.LoaiPhong)
                .FirstOrDefaultAsync(x => x.MaCode == code);
            if (b == null) return NotFound(new { error = "Không tìm thấy mã đặt phòng." });

            return Ok(new
            {
                b.MaCode,
                b.TrangThai,
                b.NgayNhanPhong,
                b.NgayTraPhong,
                b.TongTien,
                GuestName = b.KhachHang?.HoTen,
                Rooms = b.ChiTietDatPhongs.Select(br => new { br.LoaiPhong?.TenLoaiPhong, br.SoLuong, br.SoDem, br.ThanhTien })
            });
        }
    }
}
