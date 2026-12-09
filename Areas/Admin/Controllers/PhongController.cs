using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class PhongController : QuanLyConController<PhongDuThuyen>
    {
        public PhongController(AppDb context) : base(context)
        {
        }

        protected override string ThamSoCha => "thuyen";
        protected override DbSet<PhongDuThuyen> Bang => _context.PhongDuThuyens;
        protected override int MaCha(PhongDuThuyen e) => e.MaDuThuyen;

        // Danh sách phòng của một du thuyền: /Admin/Phong?thuyen=3
        public async Task<IActionResult> Index(int thuyen)
        {
            var t = await _context.DuThuyens.AsNoTracking().FirstOrDefaultAsync(x => x.Ma == thuyen);
            if (t == null)
            {
                return NotFound();
            }
            ViewBag.Thuyen = t;
            return View(await Bang.AsNoTracking().Where(p => p.MaDuThuyen == thuyen).OrderBy(p => p.Gia).ToListAsync());
        }

        public Task<IActionResult> Create(int thuyen) => HienFormMoi(thuyen);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Create(int thuyen, IFormCollection _) => LuuMoi(thuyen);

        protected override async Task<PhongDuThuyen?> TaoMoi(int thuyen)
        {
            var t = await _context.DuThuyens.FindAsync(thuyen);
            return t == null ? null : new PhongDuThuyen { MaDuThuyen = thuyen, DuThuyen = t, SoNguoi = 2 };
        }

        protected override Task<PhongDuThuyen?> TimKemCha(int id) =>
            Bang.Include(x => x.DuThuyen).FirstOrDefaultAsync(x => x.Ma == id);

        protected override Task<bool> Nap(PhongDuThuyen e) => TryUpdateModelAsync(e, "",
            x => x.Ten, x => x.DienTich, x => x.SoNguoi, x => x.Gia, x => x.HinhAnh);
    }
}
