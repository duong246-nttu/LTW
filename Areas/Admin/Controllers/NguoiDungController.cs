using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class NguoiDungController : AdminBaseController
    {
        private readonly AppDb _context;
        public NguoiDungController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(string? q)
        {
            var d = _context.NguoiDungs.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(x => x.HoTen.Contains(q) || x.Email.Contains(q));
            }
            ViewBag.Q = q;
            return View(await d.OrderByDescending(x => x.NgayTao).ToListAsync());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiVaiTro(int id)
        {
            var nd = await _context.NguoiDungs.FindAsync(id);
            if (nd == null) return NotFound();
            // Không cho tự hạ quyền của chính mình để tránh mất quyền admin
            if (nd.Ma.ToString() != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
            {
                nd.VaiTro = nd.VaiTro == "Admin" ? "User" : "Admin";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var nd = await _context.NguoiDungs.FindAsync(id);
            if (nd != null && nd.Ma.ToString() != User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value)
            {
                _context.NguoiDungs.Remove(nd);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
