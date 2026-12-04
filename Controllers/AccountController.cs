using System.Security.Claims;
using LTW.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    /// <summary>
    /// Tài khoản: đăng nhập, đăng ký, đăng xuất, đổi mật khẩu.
    /// Mẫu chung của một form: GET (hiện form trống) → người dùng điền → POST (xử lý) → chuyển trang hoặc hiện lại form kèm lỗi.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly AppDb _context;   // cầu nối tới SQL, được .NET đưa vào qua constructor (đăng ký ở Program.cs)

        public AccountController(AppDb context)
        {
            _context = context;
        }

        // ═════════════ ĐĂNG NHẬP ═════════════

        // GET /Account/Login: hiện form đăng nhập.
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            // Đã đăng nhập rồi thì không cần vào trang này nữa, về trang chủ.
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");

            // ➜ Tiếp theo: trả về Views/Account/Login.cshtml, ReturnUrl nhớ trang người dùng định vào trước đó.
            return View(new DangNhapVM { ReturnUrl = returnUrl });
        }

        // POST /Account/Login: người dùng bấm nút "Đăng nhập".
        // [ValidateAntiForgeryToken]: chỉ nhận form do chính web này tạo, chống giả mạo từ trang khác.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(DangNhapVM vm)
        {
            // Bước 1: kiểm tra các quy tắc trong DangNhapVM (bắt buộc nhập, đúng dạng email). Sai thì hiện lại form + lỗi.
            if (!ModelState.IsValid) return View(vm);

            // Bước 2: tìm người dùng trong SQL theo email (đổi chữ thường vì lúc đăng ký email cũng lưu chữ thường).
            var email = vm.Email.Trim().ToLower();
            var nd = await _context.NguoiDungs.FirstOrDefaultAsync(x => x.Email == email);

            // Bước 3: không thấy email, hoặc mật khẩu khác → báo lỗi chung (không nói rõ sai cái nào để tránh lộ thông tin).
            if (nd == null || nd.MatKhau != vm.MatKhau)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(vm);
            }

            // Bước 4: đúng → tạo cookie đăng nhập (hàm DangNhapAsync ở cuối file), rồi chuyển trang.
            await DangNhapAsync(nd);
            return ChuyenVe(vm.ReturnUrl);
        }

        // ═════════════ ĐĂNG KÝ ═════════════

        // GET /Account/Register: hiện form đăng ký trống.
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new DangKyVM());
        }

        // POST /Account/Register: người dùng bấm "Tạo tài khoản".
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(DangKyVM vm)
        {
            // Bước 1: kiểm tra quy tắc trong DangKyVM (họ tên, email, SĐT, mật khẩu ≥ 6 ký tự, nhập lại khớp).
            if (!ModelState.IsValid) return View(vm);

            // Bước 2: email đã có người dùng chưa? Có rồi thì báo lỗi ngay ở ô Email.
            var email = vm.Email.Trim().ToLower();
            if (await _context.NguoiDungs.AnyAsync(x => x.Email == email))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký");
                return View(vm);
            }

            // Bước 3: tạo người dùng mới (vai trò mặc định là "User" nhờ giá trị mặc định trong NguoiDung.cs).
            var nd = new NguoiDung
            {
                HoTen = vm.HoTen.Trim(),
                Email = email,
                SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim()
            };
            nd.MatKhau = vm.MatKhau;

            // Bước 4: lưu vào bảng nguoi_dung (Add chỉ đánh dấu, SaveChanges mới ghi vào SQL).
            _context.NguoiDungs.Add(nd);
            await _context.SaveChangesAsync();

            // Bước 5: đăng ký xong tự đăng nhập luôn, rồi về trang chủ.
            await DangNhapAsync(nd);
            return RedirectToAction("Index", "Home");
        }

        // ═════════════ ĐĂNG XUẤT ═════════════

        // POST /Account/Logout (nút "Đăng xuất" trên header): xóa cookie rồi về trang chủ.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // ═════════════ ĐỔI MẬT KHẨU (phải đăng nhập: [Authorize]) ═════════════

        [Authorize, HttpGet]
        public IActionResult ChangePassword() => View(new DoiMatKhauVM());

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(DoiMatKhauVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Lấy mã người dùng đang đăng nhập từ cookie (claim NameIdentifier đã lưu lúc đăng nhập), rồi tìm trong SQL.
            var ma = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var nd = await _context.NguoiDungs.FirstOrDefaultAsync(x => x.Ma == ma);
            if (nd == null) return RedirectToAction(nameof(Login));

            // Mật khẩu cũ phải đúng, mật khẩu mới phải khác mật khẩu cũ.
            if (nd.MatKhau != vm.MatKhauCu)
            {
                ModelState.AddModelError(nameof(vm.MatKhauCu), "Mật khẩu hiện tại không đúng");
                return View(vm);
            }
            if (vm.MatKhauMoi == vm.MatKhauCu)
            {
                ModelState.AddModelError(nameof(vm.MatKhauMoi), "Mật khẩu mới phải khác mật khẩu hiện tại");
                return View(vm);
            }

            // Ghi mật khẩu mới vào SQL, rồi hiện lại form kèm thông báo thành công.
            nd.MatKhau = vm.MatKhauMoi;
            await _context.SaveChangesAsync();
            ViewBag.ThanhCong = true;
            return View(new DoiMatKhauVM());
        }

        // ═════════════ HÀM DÙNG CHUNG ═════════════

        // Tạo cookie đăng nhập. "Claim" là các thông tin gắn vào cookie: mã, tên, email, vai trò.
        // Các nơi khác đọc lại bằng User.Identity.Name, User.FindFirst(...), User.IsInRole("Admin").
        private async Task DangNhapAsync(NguoiDung nd)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, nd.Ma.ToString()),
                new(ClaimTypes.Name, nd.HoTen),
                new(ClaimTypes.Email, nd.Email),
                new(ClaimTypes.Role, nd.VaiTro ?? "User")   // "Admin" mới vào được khu quản trị
            };
            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(id), new AuthenticationProperties { IsPersistent = true });
        }

        // Sau khi đăng nhập: có returnUrl hợp lệ (trang trong web này) thì quay lại đó, không thì về trang chủ.
        // IsLocalUrl chặn việc kẻ xấu gắn đường dẫn sang web khác.
        private IActionResult ChuyenVe(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
    }
}
