// ════════════════════════════════════════════════════════════════════════
//  Program.cs: điểm bắt đầu của web. Khi bấm F5, .NET chạy file này đầu tiên, từ trên xuống dưới.
//  Có 2 giai đoạn:  (A) đăng ký dịch vụ  →  (B) cấu hình đường đi của mỗi yêu cầu (pipeline)
// ════════════════════════════════════════════════════════════════════════
using LTW.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

// Tạo "builder": đối tượng dùng để chuẩn bị mọi thứ trước khi web chạy.
// ➜ Tiếp theo: khai báo các dịch vụ web cần dùng.
var builder = WebApplication.CreateBuilder(args);

// ───── (A) ĐĂNG KÝ DỊCH VỤ ─────

// Bật mô hình MVC (Controller + View).
// ➜ Tiếp theo: kết nối SQL Server.
builder.Services.AddControllersWithViews();

// Đăng ký AppDb (cầu nối C# ↔ SQL). Chuỗi kết nối "DefaultConnection" lấy từ appsettings.json.
// Nhờ dòng này, mọi controller chỉ cần viết "AppDb context" ở constructor là được .NET đưa vào sẵn.
// ➜ Tiếp theo: bật đăng nhập.
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Bật đăng nhập bằng cookie: sau khi đăng nhập, trình duyệt giữ 1 cookie để web nhớ người dùng.
//  - LoginPath: người chưa đăng nhập vào trang có [Authorize] sẽ bị chuyển tới đây.
//  - ExpireTimeSpan: cookie sống 7 ngày; SlidingExpiration: dùng web thì tự gia hạn.
// ➜ Tiếp theo: xây dựng ứng dụng từ các dịch vụ đã khai báo.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Account/Login";
        o.ExpireTimeSpan = TimeSpan.FromDays(7);
        o.SlidingExpiration = true;
    });

// Hết giai đoạn A: tạo ứng dụng thật (sau dòng này không thêm dịch vụ nữa).
// ➜ Tiếp theo: giai đoạn B.
var app = builder.Build();

// Cho HamChuyenHTML biết thư mục wwwroot để tìm đúng file ảnh (jpg, png, webp...).
HamChuyenHTML.WebRoot = app.Environment.WebRootPath;

// ───── (B) PIPELINE: mỗi yêu cầu từ trình duyệt đi qua các bước dưới đây, ĐÚNG THỨ TỰ ─────

// Khi chạy thật (không phải máy lập trình), lỗi sẽ chuyển sang trang /Home/Error thay vì lộ chi tiết lỗi.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Bước 1: tự chuyển http thành https.
app.UseHttpsRedirection();

// Bước 2: link cũ dạng *.html (từ bản web tĩnh) → chuyển sang trang MVC tương ứng.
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
    var ten = (ctx.Request.Path.Value ?? "").Split('/').LastOrDefault() ?? "";   // lấy tên file cuối đường dẫn
    if (trangCu.TryGetValue(ten, out var dich))
    {
        ctx.Response.Redirect(dich + ctx.Request.QueryString);                   // có trong danh sách → chuyển hướng, dừng tại đây
        return;
    }
    await next();                                                                // không có → chuyển cho bước kế tiếp
});

// Bước 3: nếu yêu cầu là một file trong wwwroot (ảnh, css, js) thì trả file luôn, không cần qua controller.
app.UseStaticFiles();

// Bước 4: xác định yêu cầu này khớp với route nào (xem 2 route ở cuối file).
app.UseRouting();

// Bước 5: đọc cookie để biết ai đang đăng nhập, rồi kiểm tra quyền ([Authorize]).
// Hai dòng này phải nằm SAU UseRouting và TRƯỚC MapControllerRoute.
app.UseAuthentication();   // "bạn là ai?"
app.UseAuthorization();    // "bạn có được vào trang này không?"

// Bước 6: bảng route (quy tắc đổi địa chỉ thành controller + action).
// Route khu vực quản trị: /Admin/ChuyenBay/Edit/3 → Areas/Admin, ChuyenBayController, hàm Edit, id = 3
app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Route mặc định: /Home/Flight → HomeController, hàm Flight. Gõ "/" thì dùng Home/Index.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Bắt đầu lắng nghe yêu cầu từ trình duyệt. ➜ Tiếp theo: yêu cầu đầu tiên vào controller.
app.Run();
