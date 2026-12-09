using System.Security.Claims;
using LTW.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDb _context;

        public AccountController(AppDb context)
        {
            _context = context;
        }

        // ═════════════ ĐĂNG NHẬP ═════════════

        // GET /Account/Login: hiện form đăng nhập.
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new DangNhapVM { ReturnUrl = returnUrl });
        }

        // POST /Account/Login: người dùng bấm nút "Đăng nhập".
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(DangNhapVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var email = vm.Email.Trim().ToLower();
            var nd = await _context.NguoiDungs.FirstOrDefaultAsync(x => x.Email == email);

            if (nd == null || nd.MatKhau != vm.MatKhau)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(vm);
            }

            await DangNhapAsync(nd);
            return ChuyenVe(vm.ReturnUrl);
        }

        // ═════════════ ĐĂNG KÝ ═════════════

        // GET /Account/Register: hiện form đăng ký trống.
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new DangKyVM());
        }

        // POST /Account/Register: người dùng bấm "Tạo tài khoản".
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(DangKyVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var email = vm.Email.Trim().ToLower();
            if (await _context.NguoiDungs.AnyAsync(x => x.Email == email))
            {
                ModelState.AddModelError(nameof(vm.Email), "Email này đã được đăng ký");
                return View(vm);
            }

            var nd = new NguoiDung
            {
                HoTen = vm.HoTen.Trim(),
                Email = email,
                SoDienThoai = string.IsNullOrWhiteSpace(vm.SoDienThoai) ? null : vm.SoDienThoai.Trim()
            };
            nd.MatKhau = vm.MatKhau;

            _context.NguoiDungs.Add(nd);
            await _context.SaveChangesAsync();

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
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var ma = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var nd = await _context.NguoiDungs.FirstOrDefaultAsync(x => x.Ma == ma);
            if (nd == null)
            {
                return RedirectToAction(nameof(Login));
            }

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

            nd.MatKhau = vm.MatKhauMoi;
            await _context.SaveChangesAsync();
            ViewBag.ThanhCong = true;
            return View(new DoiMatKhauVM());
        }

        // ═════════════ HÀM DÙNG CHUNG ═════════════

        // Tạo cookie đăng nhập. "Claim" là các thông tin gắn vào cookie: mã, tên, email, vai trò.
        private async Task DangNhapAsync(NguoiDung nd)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, nd.Ma.ToString()),
                new(ClaimTypes.Name, nd.HoTen),
                new(ClaimTypes.Email, nd.Email),
                new(ClaimTypes.Role, nd.VaiTro ?? "User")
            };
            var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(id), new AuthenticationProperties { IsPersistent = true });
        }

        // Sau khi đăng nhập: có returnUrl hợp lệ (trang trong web này) thì quay lại đó, không thì về trang chủ.
        private IActionResult ChuyenVe(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
