using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace LTW.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CoSoDuLieuChuyenBayContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            CoSoDuLieuChuyenBayContext context)
        {
            _logger = logger;
            _context = context;
        }

        private IQueryable<ChuyenBay> Query() => _context.ChuyenBays
            .Include(cb => cb.MaMayBayNavigation)
            .Include(cb => cb.MaHangNavigation)
            .Include(cb => cb.SanBayDiNavigation)
            .Include(cb => cb.SanBayDenNavigation)
            .AsNoTracking();

        // Trang chủ: chuyến bay, tàu hỏa, du thuyền nổi bật
        public IActionResult Index()
        {
            var vm = new TrangChuViewModel
            {
                ChuyenBays = Query().OrderBy(cb => cb.GioKhoiHanh).Take(6).ToList(),
                ChuyenTaus = _context.ChuyenTaus.AsNoTracking()
                    .Where(t => t.NhanNoiBat != null)
                    .OrderBy(t => t.MaChuyenTau).Take(3).ToList(),
                DuThuyens = _context.DuThuyens.AsNoTracking()
                    .Where(d => d.NoiBat)
                    .OrderBy(d => d.MaDuThuyen).Take(3).ToList()
            };
            return View(vm);
        }

        // Trang tìm vé máy bay: tìm kiếm / lọc hãng / sắp xếp
        public IActionResult Flight(string? di, string? den, DateTime? ngay, string? q, string? sapXep, int[]? hang, string[]? gio)
        {
            var d = Query();

            if (!string.IsNullOrWhiteSpace(di))
            {
                di = di.Trim();
                d = d.Where(c => c.SanBayDiNavigation.MaIata == di || c.SanBayDiNavigation.ThanhPho.Contains(di));
            }
            if (!string.IsNullOrWhiteSpace(den))
            {
                den = den.Trim();
                d = d.Where(c => c.SanBayDenNavigation.MaIata == den || c.SanBayDenNavigation.ThanhPho.Contains(den));
            }
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(c => c.SanBayDiNavigation.ThanhPho.Contains(q) || c.SanBayDenNavigation.ThanhPho.Contains(q)
                              || c.MaHangNavigation.TenHang.Contains(q));
            }
            if (hang is { Length: > 0 })
            {
                d = d.Where(c => hang.Contains(c.MaHang));
            }
            if (ngay.HasValue)
            {
                var n = ngay.Value.Date;
                d = d.Where(c => c.GioKhoiHanh.Date == n);
            }
            if (gio is { Length: > 0 })
            {
                bool sang = gio.Contains("sang"), chieu = gio.Contains("chieu"), toi = gio.Contains("toi");
                d = d.Where(c => (sang && c.GioKhoiHanh.Hour < 12)
                              || (chieu && c.GioKhoiHanh.Hour >= 12 && c.GioKhoiHanh.Hour < 18)
                              || (toi && c.GioKhoiHanh.Hour >= 18));
            }

            d = sapXep switch
            {
                "gia"   => d.OrderBy(c => c.GiaVe),
                "gio"   => d.OrderBy(c => c.GioKhoiHanh),
                "nhanh" => d.OrderBy(c => EF.Functions.DateDiffMinute(c.GioKhoiHanh, c.GioDen)),
                _       => d.OrderBy(c => c.MaChuyenBay)
            };

            ViewBag.Hang = _context.HangHangKhongs.AsNoTracking().OrderBy(h => h.TenHang).ToList();
            ViewBag.Di = di;
            ViewBag.Den = den;
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.HangChon = hang ?? Array.Empty<int>();
            ViewBag.Ngay = ngay?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.GioChon = gio ?? Array.Empty<string>();

            return View(d.ToList());
        }

        // Trang chi tiết một chuyến bay
        public IActionResult FlightDetail(int id)
        {
            var cb = Query().FirstOrDefault(c => c.MaChuyenBay == id);
            if (cb == null) return NotFound();
            return View(cb);
        }

        // ───────────── TÀU HỎA ─────────────
        public IActionResult Train(string? di, string? den, string? q, string? sapXep, string[]? mac, string[]? tienIch)
        {
            var d = _context.ChuyenTaus.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(di))  { di = di.Trim();   d = d.Where(t => t.GaDi.Contains(di)); }
            if (!string.IsNullOrWhiteSpace(den)) { den = den.Trim(); d = d.Where(t => t.GaDen.Contains(den)); }
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(t => t.TenTau.Contains(q) || t.GaDi.Contains(q) || t.GaDen.Contains(q) || t.HanhTrinh!.Contains(q));
            }
            if (mac is { Length: > 0 }) d = d.Where(t => mac.Contains(t.MacTau));
            if (tienIch != null)
            {
                foreach (var ti in tienIch.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    var k = ti;                      // copy cho lambda
                    d = d.Where(t => t.TienIch!.Contains(k));
                }
            }

            d = sapXep switch
            {
                "gia" => d.OrderBy(t => t.GiaVe),
                "gio" => d.OrderBy(t => t.GioKhoiHanh.TimeOfDay),
                _     => d.OrderBy(t => t.MaChuyenTau)
            };

            var tatCa = _context.ChuyenTaus.AsNoTracking().Select(t => new { t.MacTau, t.TienIch, t.TenTau }).ToList();
            ViewBag.MacMap = tatCa.DistinctBy(t => t.MacTau).ToDictionary(t => t.MacTau, t => t.TenTau);
            ViewBag.TienIchAll = tatCa.SelectMany(t => DichVuHelper.TachDau(t.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Di = di; ViewBag.Den = den; ViewBag.SapXep = sapXep ?? "";
            ViewBag.MacChon = mac ?? Array.Empty<string>();
            ViewBag.TienIchChon = tienIch ?? Array.Empty<string>();

            return View(d.ToList());
        }

        public IActionResult TrainDetail(int id)
        {
            var t = _context.ChuyenTaus.AsNoTracking().Include(x => x.LoaiChoTaus).FirstOrDefault(x => x.MaChuyenTau == id);
            if (t == null) return NotFound();
            ViewBag.AnhKhac = _context.ChuyenTaus.AsNoTracking().Where(x => x.MaChuyenTau != id)
                .OrderBy(x => x.MaChuyenTau).Select(x => x.HinhAnh).Take(3).ToList();
            return View(t);
        }

        // ───────────── DU THUYỀN ─────────────
        public IActionResult Cruise(string? vinh, string? ten, string? q, string? sapXep, int[]? sao, string[]? tienIch)
        {
            var d = _context.DuThuyens.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(vinh)) { vinh = vinh.Trim(); d = d.Where(c => c.DiaDiem.Contains(vinh)); }
            if (!string.IsNullOrWhiteSpace(ten))  { ten = ten.Trim();   d = d.Where(c => c.TenDuThuyen.Contains(ten)); }
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                d = d.Where(c => c.TenDuThuyen.Contains(q) || c.DiaDiem.Contains(q));
            }
            if (sao is { Length: > 0 }) d = d.Where(c => sao.Contains(c.SoSao));
            if (tienIch != null)
            {
                foreach (var ti in tienIch.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    var k = ti;
                    d = d.Where(c => c.TienIch!.Contains(k));
                }
            }

            d = sapXep switch
            {
                "gia"     => d.OrderBy(c => c.GiaTu),
                "giagiam" => d.OrderByDescending(c => c.GiaTu),
                "danhgia" => d.OrderByDescending(c => c.DanhGia),
                _         => d.OrderBy(c => c.MaDuThuyen)
            };

            var tatCa = _context.DuThuyens.AsNoTracking().Select(c => new { c.TenDuThuyen, c.DiaDiem, c.TienIch }).ToList();
            ViewBag.TenAll = tatCa.Select(c => c.TenDuThuyen).OrderBy(x => x).ToList();
            ViewBag.VinhAll = tatCa.Select(c => c.DiaDiem).Distinct().OrderBy(x => x).ToList();
            ViewBag.TienIchAll = tatCa.SelectMany(c => DichVuHelper.TachDau(c.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Vinh = vinh; ViewBag.Ten = ten; ViewBag.SapXep = sapXep ?? "";
            ViewBag.SaoChon = sao ?? Array.Empty<int>();
            ViewBag.TienIchChon = tienIch ?? Array.Empty<string>();

            return View(d.ToList());
        }

        public IActionResult CruiseDetail(int id)
        {
            var c = _context.DuThuyens.AsNoTracking().Include(x => x.PhongDuThuyens).FirstOrDefault(x => x.MaDuThuyen == id);
            if (c == null) return NotFound();
            ViewBag.AnhKhac = _context.DuThuyens.AsNoTracking().Where(x => x.MaDuThuyen != id)
                .OrderBy(x => x.MaDuThuyen).Select(x => x.HinhAnh).Take(4).ToList();
            return View(c);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
