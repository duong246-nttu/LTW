using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class GheTauController : QuanLyConController<GheTau>
    {
        public GheTauController(AppDb context) : base(context)
        {
        }

        protected override string ThamSoCha => "tau";
        protected override DbSet<GheTau> Bang => _context.GheTaus;
        protected override int MaCha(GheTau e) => e.MaChuyenTau;

        // Danh sách loại ghế của một chuyến tàu: /Admin/GheTau?tau=3
        public async Task<IActionResult> Index(int tau)
        {
            var t = await _context.ChuyenTaus.AsNoTracking().FirstOrDefaultAsync(x => x.Ma == tau);
            if (t == null)
            {
                return NotFound();
            }
            ViewBag.Tau = t;
            return View(await Bang.AsNoTracking().Where(g => g.MaChuyenTau == tau).OrderBy(g => g.Gia).ToListAsync());
        }

        public Task<IActionResult> Create(int tau) => HienFormMoi(tau);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Create(int tau, IFormCollection _) => LuuMoi(tau);

        protected override async Task<GheTau?> TaoMoi(int tau)
        {
            var t = await _context.ChuyenTaus.FindAsync(tau);
            return t == null ? null : new GheTau { MaChuyenTau = tau, Tau = t };
        }

        protected override Task<GheTau?> TimKemCha(int id) =>
            Bang.Include(x => x.Tau).FirstOrDefaultAsync(x => x.Ma == id);

        protected override Task<bool> Nap(GheTau e) => TryUpdateModelAsync(e, "",
            x => x.Ten, x => x.Gia, x => x.HinhAnh, x => x.Icon1, x => x.TinhNang1, x => x.Icon2, x => x.TinhNang2);
    }
}
