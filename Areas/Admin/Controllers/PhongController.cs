using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>Phòng (cabin) của một du thuyền</summary>
    public class PhongController : AdminBaseController
    {
        private readonly AppDb _context;
        public PhongController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(int thuyen)
        {
            var t = await _context.DuThuyens.AsNoTracking().FirstOrDefaultAsync(x => x.Ma == thuyen);
            if (t == null) return NotFound();
            ViewBag.Thuyen = t;
            return View(await _context.PhongDuThuyens.AsNoTracking().Where(p => p.MaDuThuyen == thuyen).OrderBy(p => p.Gia).ToListAsync());
        }

        public async Task<IActionResult> Create(int thuyen)
        {
            var t = await _context.DuThuyens.FindAsync(thuyen);
            if (t == null) return NotFound();
            return View("Form", new PhongDuThuyen { MaDuThuyen = thuyen, DuThuyen = t, SoNguoi = 2 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int thuyen, IFormCollection _)
        {
            var t = await _context.DuThuyens.FindAsync(thuyen);
            if (t == null) return NotFound();
            var e = new PhongDuThuyen { MaDuThuyen = thuyen, DuThuyen = t };
            if (!await Nap(e)) return View("Form", e);
            _context.PhongDuThuyens.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { thuyen });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var e = await _context.PhongDuThuyens.Include(x => x.DuThuyen).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await _context.PhongDuThuyens.Include(x => x.DuThuyen).FirstOrDefaultAsync(x => x.Ma == id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { thuyen = e.MaDuThuyen });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await _context.PhongDuThuyens.FindAsync(id);
            if (e == null) return NotFound();
            int thuyen = e.MaDuThuyen;
            _context.PhongDuThuyens.Remove(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index), new { thuyen });
        }

        private Task<bool> Nap(PhongDuThuyen e) => TryUpdateModelAsync(e, "",
            x => x.Ten, x => x.DienTich, x => x.SoNguoi, x => x.Gia, x => x.HinhAnh);
    }
}
