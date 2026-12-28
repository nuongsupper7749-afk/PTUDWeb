using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class ThanhPhanPhongViewComponent : ViewComponent
    {
        private readonly CongChuaContext _db;
        public ThanhPhanPhongViewComponent(CongChuaContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync(int count = 3)
        {
            var rooms = await _db.LoaiPhong
                .Where(r => r.HoatDong)
                .OrderBy(r => r.GiaCoBan)
                .Take(count)
                .ToListAsync();
            return View(rooms);
        }
    }
}
