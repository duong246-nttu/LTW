using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class DuThuyenController : AdminBaseController
    {
        private readonly AppDb _context;
        public DuThuyenController(AppDb context) { _context = context; }

        public async Task<IActionResult> Index(string? q)
        {
            var d = _context.DuThuyens.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(x => x.Ten.Contains(q) || x.DiaDiem.Contains(q));
            }
            ViewBag.Q = q;
            return View(await d.OrderBy(x => x.Ten).ToListAsync());
        }

        public IActionResult Create() => View("Form", new DuThuyen());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection _)
        {
            var e = new DuThuyen();
            if (!await Nap(e)) return View("Form", e);
            _context.DuThuyens.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var e = await _context.DuThuyens.FindAsync(id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await _context.DuThuyens.FindAsync(id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await _context.DuThuyens.FindAsync(id);
            if (e != null)
            {
                try
                {
                    _context.DuThuyens.Remove(e);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["Loi"] = "Không xóa được du thuyền này vì còn dữ liệu liên quan (ví dụ loại chỗ / phòng).";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Chỉ cập nhật các trường cho phép, giữ nguyên dữ liệu khác trong database
        private Task<bool> Nap(DuThuyen e) => TryUpdateModelAsync(e, "",
                x => x.Ten,
                x => x.DiaDiem,
                x => x.NamHaThuy,
                x => x.VoTau,
                x => x.SoPhong,
                x => x.SoSao,
                x => x.GiaTu,
                x => x.HinhAnh,
                x => x.DanhGia,
                x => x.SoDanhGia,
                x => x.TienIch,
                x => x.DiemNoiBat,
                x => x.GioiThieu,
                x => x.DiaChiCang,
                x => x.HanhTrinh,
                x => x.DieuHanh,
                x => x.NoiBat,
                x => x.TrangThai);
    }
}
