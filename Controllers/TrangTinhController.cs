using LTW.Models;
using Microsoft.AspNetCore.Mvc;

namespace LTW.Controllers
{
    // Các trang thông tin tĩnh, vẫn giữ đường dẫn cũ dạng *.html (giao diện: Views/Shared/_LayoutTinh.cshtml).
    public class TrangTinhController : Controller
    {
        private readonly AppDb _context;
        public TrangTinhController(AppDb context)
        {
            _context = context;
        }

        [Route("about.html")]     public IActionResult About() => View();
        [Route("terms.html")]     public IActionResult Terms() => View();
        [Route("privacy.html")]   public IActionResult Privacy() => View();
        [Route("fopayment.html")] public IActionResult Fopayment() => View();

        // GET /contact.html: hiện form liên hệ trống.
        [HttpGet("contact.html")]
        public IActionResult Contact() => View(new LienHe());

        // POST /contact.html: khách bấm "Gửi liên hệ" → kiểm tra rồi lưu vào bảng lien_he.
        [HttpPost("contact.html"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(
            [Bind(nameof(LienHe.HoTen), nameof(LienHe.Email), nameof(LienHe.SoDienThoai), nameof(LienHe.ChuDe), nameof(LienHe.NoiDung))] LienHe lh)
        {
            if (!ModelState.IsValid)
            {
                return View(lh);
            }

            lh.HoTen = lh.HoTen.Trim();
            lh.Email = lh.Email.Trim();
            lh.SoDienThoai = lh.SoDienThoai.Trim();
            lh.ChuDe = lh.ChuDe.Trim();
            lh.NoiDung = lh.NoiDung.Trim();
            lh.NgayGui = DateTime.Now;
            lh.TrangThai = "Chưa xử lý";

            _context.LienHes.Add(lh);
            await _context.SaveChangesAsync();

            TempData["DaGuiLienHe"] = true;
            return Redirect("/contact.html");
        }
    }
}
