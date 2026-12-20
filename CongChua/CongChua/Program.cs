using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using CongChua.Models;
using CongChua.Services.Chat;
using CongChua.Services.Payment;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// EF Core SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<CongChuaHotelContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// Cấu hình tích hợp Tác nhân Ví điện tử MoMo (External Actor) qua HTTP API
builder.Services.Configure<MoMoOptions>(builder.Configuration.GetSection(MoMoOptions.SectionName));
builder.Services.AddHttpClient<IPaymentGatewayService, MoMoPaymentGatewayService>();
builder.Services.AddScoped<PaymentTransactionProcessor>();

// Cấu hình Bot Tin nhắn AI & chuyển tiếp Người quản lý
builder.Services.Configure<ChatBotOptions>(builder.Configuration.GetSection(ChatBotOptions.SectionName));
builder.Services.AddHttpClient<IChatBotService, HotelAiChatBotService>();

// Cookie Authentication cho cả Khách hàng & Khu vực Admin
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CongChua.Auth";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Admin/Account/AccessDenied";
        options.Events = new CookieAuthenticationEvents
        {
            OnRedirectToLogin = ctx =>
            {
                if (ctx.Request.Path.StartsWithSegments("/api"))
                {
                    ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                }
                var isAdmin = ctx.Request.Path.StartsWithSegments("/Admin");
                var target = isAdmin
                    ? $"/Admin/Account/Login?ReturnUrl={Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString)}"
                    : $"/Account/Login?ReturnUrl={Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString)}";
                ctx.Response.Redirect(target);
                return Task.CompletedTask;
            },
            OnRedirectToAccessDenied = ctx =>
            {
                var isAdmin = ctx.Request.Path.StartsWithSegments("/Admin");
                var isInternal = ctx.HttpContext.User.IsInRole("Admin")
                    || ctx.HttpContext.User.IsInRole("Manager")
                    || ctx.HttpContext.User.IsInRole("Staff");
                if (isAdmin && isInternal)
                {
                    var reqPath = Uri.EscapeDataString(ctx.Request.Path + ctx.Request.QueryString);
                    ctx.Response.Redirect($"/Admin/Account/AccessDenied?path={reqPath}");
                }
                else
                {
                    ctx.Response.Redirect(isAdmin ? "/Admin/Account/Login?denied=1" : "/Account/Login");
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
    var db = scope.ServiceProvider.GetRequiredService<CongChuaHotelContext>();
    DbInitializer.Seed(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/HttpStatus", "?code={0}");
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Routing dành cho Admin
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

// Routing dành cho Khách hàng
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
