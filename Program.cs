// ════════════════════════════════════════════════════════════════════════
//  Program.cs: điểm bắt đầu của web.
//  Có 2 giai đoạn:  (A) đăng ký dịch vụ  →  (B) cấu hình đường đi của mỗi yêu cầu (pipeline)
// ════════════════════════════════════════════════════════════════════════
using LTW.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ───── (A) ĐĂNG KÝ DỊCH VỤ ─────

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
    });

var app = builder.Build();

HamChuyenHTML.WebRoot = app.Environment.WebRootPath;

// ───── (B) PIPELINE ─────

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Bước 1: chuyển http sang https.
app.UseHttpsRedirection();

// Bước 2: chuyển link cũ *.html sang trang MVC tương ứng.
var trangCu = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
{
    ["index.html"] = "/",
    ["flight.html"] = "/Home/Flight",
    ["flight-result.html"] = "/Home/Flight",
    ["train.html"] = "/Home/Train",
    ["train-result.html"] = "/Home/Train",
    ["cruise.html"] = "/Home/Cruise",
    ["cruise-result.html"] = "/Home/Cruise"
};
app.Use(async (ctx, next) =>
{
    var ten = (ctx.Request.Path.Value ?? "").Split('/').LastOrDefault() ?? "";
    if (trangCu.TryGetValue(ten, out var dich))
    {
        ctx.Response.Redirect(dich + ctx.Request.QueryString);
        return;
    }
    await next();
});

// Bước 3: trả file tĩnh trong wwwroot.
app.UseStaticFiles();

// Bước 4: xác định route.
app.UseRouting();

// Bước 5: xác thực và phân quyền.
app.UseAuthentication();
app.UseAuthorization();

// Bước 6: bảng route.
app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
