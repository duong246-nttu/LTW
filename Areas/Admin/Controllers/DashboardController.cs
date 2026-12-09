using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly AppDb _context;
        public DashboardController(AppDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.SoChuyenBay = await _context.ChuyenBays.CountAsync();
            ViewBag.SoChuyenTau = await _context.ChuyenTaus.CountAsync();
            ViewBag.SoDuThuyen = await _context.DuThuyens.CountAsync();
            ViewBag.SoDonHang = await _context.DonHangs.CountAsync();
            ViewBag.SoNguoiDung = await _context.NguoiDungs.CountAsync();
            var moi = await _context.NguoiDungs.AsNoTracking()
                .OrderByDescending(x => x.NgayTao).Take(5).ToListAsync();
            return View(moi);
        }
    }
}
