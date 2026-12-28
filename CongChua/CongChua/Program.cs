using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using CongChua.DichVuHeThong.ThanhToan;
using CongChua.DichVuHeThong.TroChuyen;
using CongChua.DuLieu;
using CongChua.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


// EF Core SQL Server (Database-First khớp 1-1 với CongChua_SQLServer_VN.sql)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DefaultConnection'.");
builder.Services.AddDbContext<CongChuaContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// Cấu hình tích hợp Tác nhân Ví điện tử MoMo (External Actor) qua HTTP API
builder.Services.Configure<CauHinhMoMo>(builder.Configuration.GetSection(CauHinhMoMo.SectionName));
builder.Services.AddHttpClient<IDichVuCongThanhToan, DichVuCongThanhToanMoMo>();
builder.Services.AddScoped<BoXuLyGiaoDichThanhToan>();

// Cấu hình Bot Tin nhắn AI & chuyển tiếp Người quản lý
builder.Services.Configure<CauHinhTroLyAI>(builder.Configuration.GetSection(CauHinhTroLyAI.SectionName));
builder.Services.AddHttpClient<IDichVuTroLyAI, DichVuTroLyAIKhachSan>();

// Cookie Authentication cho cả Khách hàng & Khu vực Quản trị
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CongChua.Auth";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/QuanTri/TaiKhoan/TuChoiTruyCap";
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
                var isAdmin = ctx.Request.Path.StartsWithSegments("/QuanTri");
                var target = isAdmin
                    ? $"/QuanTri/TaiKhoan/DangNhap?ReturnUrl={Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString)}"
                    : $"/TaiKhoan/DangNhap?ReturnUrl={Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString)}";
                ctx.Response.Redirect(target);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                var isAdmin = ctx.Request.Path.StartsWithSegments("/QuanTri");
                var isInternal = ctx.HttpContext.User.IsInRole("Admin")
                    || ctx.HttpContext.User.IsInRole("Manager")
                    || ctx.HttpContext.User.IsInRole("Staff");
                if (isAdmin && isInternal)
                {
                    var reqPath = Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString);
                    ctx.Response.Redirect($"/QuanTri/TaiKhoan/TuChoiTruyCap?path={reqPath}");
                }
                else
                {
                    ctx.Response.Redirect(isAdmin ? "/QuanTri/TaiKhoan/DangNhap?denied=1" : "/TaiKhoan/DangNhap");
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Khởi tạo CSDL & Seed dữ liệu chuẩn Khách sạn Công Chúa 5★
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CongChuaContext>();
    KhoiTaoDuLieu.KhoiTao(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/TrangChu/Loi");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/TrangChu/MaTrangThai", "?code={0}");
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Routing dành cho Quản trị (/QuanTri/...)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TrangChu}/{action=DanhSach}/{id?}");

// Routing dành cho Khách hàng (/...)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=DanhSach}/{id?}");

app.Run();
