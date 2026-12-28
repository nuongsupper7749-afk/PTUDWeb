using Microsoft.AspNetCore.Mvc;
using CongChua.Models;
using Microsoft.EntityFrameworkCore;

namespace CongChua.ViewComponents
{
    public class ThanhPhanTrinhDonViewComponent : ViewComponent
    {
        private readonly CongChuaContext _db;
        public ThanhPhanTrinhDonViewComponent(CongChuaContext db) => _db = db;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var settings = await _db.CaiDatKhachSan.ToDictionaryAsync(s => s.Khoa, s => s.GiaTri);
            return View(settings);
        }
    }
}
