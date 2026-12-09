using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class ChuyenBayController : AdminBaseController
    {
        private readonly AppDb _context;
        public ChuyenBayController(AppDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q)
        {
            var d = _context.ChuyenBays.AsNoTracking()
                .Include(c => c.Hang).Include(c => c.NoiDi).Include(c => c.NoiDen).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(c => c.SoHieu.Contains(q) || c.NoiDi.ThanhPho.Contains(q) || c.NoiDen.ThanhPho.Contains(q));
            }
            ViewBag.Q = q;
            return View(await d.OrderBy(c => c.GioDi).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            await NapDanhSach();
            return View("Form", new ChuyenBay { GioDi = DateTime.Today.AddDays(1).AddHours(8), GioDen = DateTime.Today.AddDays(1).AddHours(10), TrangThai = "Đang lên lịch" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChuyenBay cb)
        {
            BoNavigation();
            Kiem(cb);
            if (!ModelState.IsValid)
            {
                await NapDanhSach();
                return View("Form", cb);
            }
            _context.ChuyenBays.Add(cb);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cb = await _context.ChuyenBays.FindAsync(id);
            if (cb == null)
            {
                return NotFound();
            }
            await NapDanhSach();
            return View("Form", cb);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ChuyenBay cb)
        {
            if (id != cb.Ma)
            {
                return NotFound();
            }
            BoNavigation();
            Kiem(cb);
            if (!ModelState.IsValid)
            {
                await NapDanhSach();
                return View("Form", cb);
            }
            _context.Update(cb);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var cb = await _context.ChuyenBays.FindAsync(id);
            if (cb != null)
            {
                try
                {
                    _context.ChuyenBays.Remove(cb);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["Loi"] = "Không xóa được chuyến bay này vì còn dữ liệu liên quan.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Các thuộc tính điều hướng không đi theo form, bỏ khỏi kiểm tra
        private void BoNavigation()
        {
            ModelState.Remove("Hang");
            ModelState.Remove("NoiDi");
            ModelState.Remove("NoiDen");
            ModelState.Remove("MayBay");
        }

        private void Kiem(ChuyenBay cb)
        {
            if (cb.GioDen <= cb.GioDi)
            {
                ModelState.AddModelError(nameof(cb.GioDen), "Giờ đến phải sau giờ khởi hành");
            }
            if (cb.MaDi == cb.MaDen)
            {
                ModelState.AddModelError(nameof(cb.MaDen), "Nơi đến phải khác nơi đi");
            }
        }

        private async Task NapDanhSach()
        {
            ViewBag.Hangs = new SelectList(await _context.Hangs.AsNoTracking().OrderBy(h => h.Ten).ToListAsync(), "Ma", "Ten");
            ViewBag.MayBays = new SelectList(await _context.MayBays.AsNoTracking().OrderBy(m => m.Dong).Select(m => new { m.Ma, Ten = m.Dong + " (" + m.SoDK + ")" }).ToListAsync(), "Ma", "Ten");
            var sb = await _context.SanBays.AsNoTracking().OrderBy(s => s.ThanhPho).Select(s => new { s.Ma, Ten = s.ThanhPho + " (" + s.Iata + ")" }).ToListAsync();
            ViewBag.SanBays = new SelectList(sb, "Ma", "Ten");
        }
    }
}
