using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class LienHeController : AdminBaseController
    {
        private readonly AppDb _context;
        public LienHeController(AppDb context)
        {
            _context = context;
        }

        // Danh sách liên hệ, mới nhất lên đầu; lọc theo từ khóa và trạng thái.
        public async Task<IActionResult> Index(string? q, string? trangThai)
        {
            var d = _context.LienHes.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(x => x.HoTen.Contains(q) || x.Email.Contains(q) || x.SoDienThoai.Contains(q) || x.ChuDe.Contains(q));
            }
            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                d = d.Where(x => x.TrangThai == trangThai);
            }

            ViewBag.Q = q;
            ViewBag.TrangThai = trangThai;
            return View(await d.OrderByDescending(x => x.NgayGui).ToListAsync());
        }

        // Đổi trạng thái: Chưa xử lý ⇄ Đã xử lý.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(int id)
        {
            var lh = await _context.LienHes.FindAsync(id);
            if (lh == null)
            {
                return NotFound();
            }
            lh.TrangThai = lh.DaXuLy ? "Chưa xử lý" : "Đã xử lý";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var lh = await _context.LienHes.FindAsync(id);
            if (lh != null)
            {
                _context.LienHes.Remove(lh);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
