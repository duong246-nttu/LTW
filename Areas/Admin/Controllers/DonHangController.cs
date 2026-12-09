using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class DonHangController : AdminBaseController
    {
        public static readonly string[] TrangThais = { "Chờ thanh toán", "Đã đặt", "Đã hoàn tất", "Đã hủy" };

        private readonly AppDb _context;
        public DonHangController(AppDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, string? loai, string? trangThai)
        {
            var d = _context.DonHangs.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(x => x.MaDon.Contains(q) || x.HoTen.Contains(q) || x.Email.Contains(q) || x.TenDichVu.Contains(q));
            }
            if (!string.IsNullOrEmpty(loai))
            {
                d = d.Where(x => x.Loai == loai);
            }
            if (!string.IsNullOrEmpty(trangThai))
            {
                d = d.Where(x => x.TrangThai == trangThai);
            }
            ViewBag.Q = q;
            ViewBag.Loai = loai;
            ViewBag.TrangThai = trangThai;
            return View(await d.OrderByDescending(x => x.NgayDat).ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var d = await _context.DonHangs.AsNoTracking().Include(x => x.Khachs).FirstOrDefaultAsync(x => x.Ma == id);
            if (d == null)
            {
                return NotFound();
            }
            return View(d);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiTrangThai(int id, string trangThai)
        {
            var d = await _context.DonHangs.FindAsync(id);
            if (d == null)
            {
                return NotFound();
            }
            if (TrangThais.Contains(trangThai))
            {
                d.TrangThai = trangThai;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var d = await _context.DonHangs.FindAsync(id);
            if (d != null)
            {
                _context.DonHangs.Remove(d);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
