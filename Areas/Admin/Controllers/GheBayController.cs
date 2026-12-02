using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>Hạng ghế của một chuyến bay</summary>
    public class GheBayController : AdminBaseController
    {
        private readonly AppDb _context;
        public GheBayController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(int bay)
        {
            var cb = await _context.ChuyenBays.AsNoTracking().Include(c => c.Hang).FirstOrDefaultAsync(x => x.Ma == bay);
            if (cb == null) return NotFound();
            ViewBag.Bay = cb;
            return View(await _context.HangGheBays.AsNoTracking().Where(h => h.MaChuyenBay == bay).OrderBy(h => h.Gia).ToListAsync());
        }

        public async Task<IActionResult> Create(int bay)
        {
            var cb = await _context.ChuyenBays.FindAsync(bay);
            if (cb == null) return NotFound();
            return View("Form", new HangGheBay { MaChuyenBay = bay, ChuyenBay = cb, Gia = cb.GiaVe ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int bay, IFormCollection _)
        {
            var cb = await _context.ChuyenBays.FindAsync(bay);
            if (cb == null) return NotFound();
            var e = new HangGheBay { MaChuyenBay = bay, ChuyenBay = cb };
            if (!await Nap(e)) return View("Form", e);
            _context.HangGheBays.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { bay });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var e = await _context.HangGheBays.Include(x => x.ChuyenBay).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await _context.HangGheBays.Include(x => x.ChuyenBay).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { bay = e.MaChuyenBay });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await _context.HangGheBays.FindAsync(id);
            if (e == null) return NotFound();
            int bay = e.MaChuyenBay;
            _context.HangGheBays.Remove(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { bay });
        }

        private Task<bool> Nap(HangGheBay e) => TryUpdateModelAsync(e, "", x => x.Ten, x => x.Gia, x => x.MoTa);
    }
}
