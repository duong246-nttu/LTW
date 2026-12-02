using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>Loại ghế / khoang của một chuyến tàu</summary>
    public class GheTauController : AdminBaseController
    {
        private readonly AppDb _context;
        public GheTauController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(int tau)
        {
            var t = await _context.ChuyenTaus.AsNoTracking().FirstOrDefaultAsync(x => x.Ma == tau);
            if (t == null) return NotFound();
            ViewBag.Tau = t;
            return View(await _context.GheTaus.AsNoTracking().Where(g => g.MaChuyenTau == tau).OrderBy(g => g.Gia).ToListAsync());
        }

        public async Task<IActionResult> Create(int tau)
        {
            var t = await _context.ChuyenTaus.FindAsync(tau);
            if (t == null) return NotFound();
            return View("Form", new GheTau { MaChuyenTau = tau, Tau = t });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int tau, IFormCollection _)
        {
            var t = await _context.ChuyenTaus.FindAsync(tau);
            if (t == null) return NotFound();
            var e = new GheTau { MaChuyenTau = tau, Tau = t };
            if (!await Nap(e)) return View("Form", e);
            _context.GheTaus.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { tau });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var e = await _context.GheTaus.Include(x => x.Tau).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await _context.GheTaus.Include(x => x.Tau).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { tau = e.MaChuyenTau });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await _context.GheTaus.FindAsync(id);
            if (e == null) return NotFound();
            int tau = e.MaChuyenTau;
            _context.GheTaus.Remove(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { tau });
        }

        private Task<bool> Nap(GheTau e) => TryUpdateModelAsync(e, "",
            x => x.Ten, x => x.Gia, x => x.HinhAnh, x => x.Icon1, x => x.TinhNang1, x => x.Icon2, x => x.TinhNang2);
    }
}
