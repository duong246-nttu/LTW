using LTW.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ MVC
builder.Services.AddControllersWithViews();

// Đăng ký kết nối Database
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Đăng nhập bằng cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
    });

var app = builder.Build();

// Cho HamChuyenHTML biết thư mục wwwroot để tự dò file ảnh
HamChuyenHTML.WebRoot = app.Environment.WebRootPath;

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Các link cũ dạng *.html (trong trang tĩnh / link tương đối) -> chuyển sang trang MVC tương ứng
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

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();