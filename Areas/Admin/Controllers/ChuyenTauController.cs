using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class ChuyenTauController : AdminBaseController
    {
        private readonly AppDb _context;
        public ChuyenTauController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(string? q)
        {
            var d = _context.ChuyenTaus.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(x => x.Mac.Contains(q) || x.Ten.Contains(q) || x.GaDi.Contains(q) || x.GaDen.Contains(q));
            }
            ViewBag.Q = q;
            return View(await d.OrderBy(x => x.GioDi).ToListAsync());
        }

        public IActionResult Create() => View("Form", new ChuyenTau());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection _)
        {
            var e = new ChuyenTau();
            if (!await Nap(e)) return View("Form", e);
            _context.ChuyenTaus.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var e = await _context.ChuyenTaus.FindAsync(id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await _context.ChuyenTaus.FindAsync(id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await _context.ChuyenTaus.FindAsync(id);
            if (e != null)
            {
                try
                {
                    _context.ChuyenTaus.Remove(e);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["Loi"] = "Không xóa được chuyến tàu này vì còn dữ liệu liên quan (ví dụ loại chỗ / phòng).";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Chỉ cập nhật các trường cho phép, giữ nguyên dữ liệu khác trong database
        private Task<bool> Nap(ChuyenTau e) => TryUpdateModelAsync(e, "",
                x => x.Mac,
                x => x.Ten,
                x => x.PhuDe,
                x => x.GaDi,
                x => x.GaDen,
                x => x.HanhTrinh,
                x => x.GioDi,
                x => x.GioDen,
                x => x.GiaVe,
                x => x.HinhAnh,
                x => x.DanhGia,
                x => x.SoDanhGia,
                x => x.TienIch,
                x => x.DiemNoiBat,
                x => x.GioiThieu,
                x => x.DieuHanh,
                x => x.Nhan,
                x => x.TrangThai);
    }
}
