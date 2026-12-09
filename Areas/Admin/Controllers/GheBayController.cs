using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class GheBayController : QuanLyConController<HangGheBay>
    {
        public GheBayController(AppDb context) : base(context)
        {
        }

        protected override string ThamSoCha => "bay";
        protected override DbSet<HangGheBay> Bang => _context.HangGheBays;
        protected override int MaCha(HangGheBay e) => e.MaChuyenBay;

        // Danh sách hạng ghế của một chuyến bay: /Admin/GheBay?bay=3
        public async Task<IActionResult> Index(int bay)
        {
            var cb = await _context.ChuyenBays.AsNoTracking().Include(c => c.Hang).FirstOrDefaultAsync(x => x.Ma == bay);
            if (cb == null)
            {
                return NotFound();
            }
            ViewBag.Bay = cb;
            return View(await Bang.AsNoTracking().Where(h => h.MaChuyenBay == bay).OrderBy(h => h.Gia).ToListAsync());
        }

        public Task<IActionResult> Create(int bay) => HienFormMoi(bay);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Create(int bay, IFormCollection _) => LuuMoi(bay);

        protected override async Task<HangGheBay?> TaoMoi(int bay)
        {
            var cb = await _context.ChuyenBays.FindAsync(bay);
            return cb == null ? null : new HangGheBay { MaChuyenBay = bay, ChuyenBay = cb, Gia = cb.GiaVe ?? 0 };
        }

        protected override Task<HangGheBay?> TimKemCha(int id) =>
            Bang.Include(x => x.ChuyenBay).FirstOrDefaultAsync(x => x.Ma == id);

        protected override Task<bool> Nap(HangGheBay e) => TryUpdateModelAsync(e, "", x => x.Ten, x => x.Gia, x => x.MoTa);
    }
}
