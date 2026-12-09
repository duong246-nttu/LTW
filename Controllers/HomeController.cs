using System.Diagnostics;
using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDb _context;

        public HomeController(AppDb context)
        {
            _context = context;
        }

        // Chuẩn hóa ô tìm kiếm: bỏ khoảng trắng thừa, ô trống thì thành null
        private static string? Cat(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        // ═════════════ TRANG CHỦ ═════════════
        // GET /  hoặc  /Home/Index
        public IActionResult Index()
        {
            var vm = new TrangChuVM
            {
                ChuyenBays = ChuyenBayDayDu()
                    .Where(cb => cb.SoHieu != "VJ392" && cb.SoHieu != "VN7201")
                    .OrderBy(cb => cb.GioDi).Take(6).ToList(),

                ChuyenTaus = _context.ChuyenTaus.AsNoTracking()
                    .Where(t => t.Nhan != null)
                    .OrderBy(t => t.Ma).Take(3).ToList(),

                DuThuyens = _context.DuThuyens.AsNoTracking()
                    .Where(d => d.NoiBat)
                    .OrderBy(d => d.Ma).Take(3).ToList()
            };
            return View(vm);
        }

        // ═════════════ VÉ MÁY BAY ═════════════

        // Lấy chuyến bay kèm hãng, máy bay, sân bay đi / đến (Include = nối bảng)
        private IQueryable<ChuyenBay> ChuyenBayDayDu() => _context.ChuyenBays
            .Include(cb => cb.MayBay)
            .Include(cb => cb.Hang)
            .Include(cb => cb.NoiDi)
            .Include(cb => cb.NoiDen)
            .AsNoTracking();

        // GET /Home/Flight?di=SGN&den=HAN&sapXep=gia ...: các tham số lấy từ ô tìm kiếm và bộ lọc trên trang.
        public IActionResult Flight(string? di, string? den, DateTime? ngay, string? q, string? sapXep, int[]? hang, string[]? gio)
        {
            di = Cat(di);
            den = Cat(den);
            q = Cat(q);
            var d = ChuyenBayDayDu();

            if (di != null)
            {
                d = d.Where(c => c.NoiDi.Iata == di || c.NoiDi.ThanhPho.Contains(di));
            }
            if (den != null)
            {
                d = d.Where(c => c.NoiDen.Iata == den || c.NoiDen.ThanhPho.Contains(den));
            }
            if (q != null)
            {
                d = d.Where(c => c.NoiDi.ThanhPho.Contains(q) || c.NoiDen.ThanhPho.Contains(q) || c.Hang.Ten.Contains(q));
            }
            if (hang is { Length: > 0 })
            {
                d = d.Where(c => hang.Contains(c.MaHang));
            }
            if (ngay.HasValue)
            {
                var n = ngay.Value.Date;
                d = d.Where(c => c.GioDi.Date == n);
            }
            if (gio is { Length: > 0 })
            {
                bool sang = gio.Contains("sang"), chieu = gio.Contains("chieu"), toi = gio.Contains("toi");
                d = d.Where(c => (sang && c.GioDi.Hour < 12)
                              || (chieu && c.GioDi.Hour >= 12 && c.GioDi.Hour < 18)
                              || (toi && c.GioDi.Hour >= 18));
            }

            d = sapXep switch
            {
                "gia"   => d.OrderBy(c => c.GiaVe),
                "gio"   => d.OrderBy(c => c.GioDi),
                "nhanh" => d.OrderBy(c => EF.Functions.DateDiffMinute(c.GioDi, c.GioDen)),
                _       => d.OrderBy(c => c.Ma)
            };

            ViewBag.Hang = _context.Hangs.AsNoTracking().OrderBy(h => h.Ten).ToList();
            ViewBag.Di = di;
            ViewBag.Den = den;
            ViewBag.Ngay = ngay?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.HangChon = hang ?? [];
            ViewBag.GioChon = gio ?? [];
            return View(d.ToList());
        }

        // GET /Home/FlightDetail/3: trang chi tiết một chuyến bay (id = mã chuyến trong link).
        public IActionResult FlightDetail(int id)
        {
            var cb = ChuyenBayDayDu().FirstOrDefault(c => c.Ma == id);
            if (cb == null)
            {
                return NotFound();
            }
            return View(cb);
        }

        // ═════════════ VÉ TÀU HỎA ═════════════ (cùng cách làm với vé máy bay)
        public IActionResult Train(string? di, string? den, string? q, string? sapXep, string[]? mac, string[]? tienIch)
        {
            di = Cat(di);
            den = Cat(den);
            q = Cat(q);
            var d = _context.ChuyenTaus.AsNoTracking().AsQueryable();

            if (di != null)
            {
                d = d.Where(t => t.GaDi.Contains(di));
            }
            if (den != null)
            {
                d = d.Where(t => t.GaDen.Contains(den));
            }
            if (q != null)
            {
                d = d.Where(t => t.Ten.Contains(q) || t.GaDi.Contains(q) || t.GaDen.Contains(q) || t.HanhTrinh!.Contains(q));
            }
            if (mac is { Length: > 0 })
            {
                d = d.Where(t => mac.Contains(t.Mac));
            }
            foreach (var k in (tienIch ?? []).Where(x => !string.IsNullOrWhiteSpace(x)))
                d = d.Where(t => t.TienIch!.Contains(k));

            d = sapXep switch
            {
                "gia" => d.OrderBy(t => t.GiaVe),
                "gio" => d.OrderBy(t => t.GioDi.TimeOfDay),
                _     => d.OrderBy(t => t.Ma)
            };

            var tatCa = _context.ChuyenTaus.AsNoTracking().Select(t => new { t.Mac, t.TienIch, t.Ten }).ToList();
            ViewBag.MacMap = tatCa.DistinctBy(t => t.Mac).ToDictionary(t => t.Mac, t => t.Ten);
            ViewBag.TienIchAll = tatCa.SelectMany(t => HamChuyenHTML.TachDau(t.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Di = di;
            ViewBag.Den = den;
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.MacChon = mac ?? [];
            ViewBag.TienIchChon = tienIch ?? [];
            return View(d.ToList());
        }

        public IActionResult TrainDetail(int id)
        {
            var t = _context.ChuyenTaus.AsNoTracking().Include(x => x.GheTaus).FirstOrDefault(x => x.Ma == id);
            if (t == null)
            {
                return NotFound();
            }

            ViewBag.AnhKhac = _context.ChuyenTaus.AsNoTracking()
                .Where(x => x.Ma != id).OrderBy(x => x.Ma).Select(x => x.HinhAnh).Take(3).ToList();
            return View(t);
        }

        // ═════════════ DU THUYỀN ═════════════ (cùng cách làm với vé máy bay)
        public IActionResult Cruise(string? vinh, string? ten, string? q, string? sapXep, int[]? sao, string[]? tienIch)
        {
            vinh = Cat(vinh);
            ten = Cat(ten);
            q = Cat(q);
            var d = _context.DuThuyens.AsNoTracking().AsQueryable();

            if (vinh != null)
            {
                d = d.Where(c => c.DiaDiem.Contains(vinh));
            }
            if (ten != null)
            {
                d = d.Where(c => c.Ten.Contains(ten));
            }
            if (q != null)
            {
                d = d.Where(c => c.Ten.Contains(q) || c.DiaDiem.Contains(q));
            }
            if (sao is { Length: > 0 })
            {
                d = d.Where(c => sao.Contains(c.SoSao));
            }
            foreach (var k in (tienIch ?? []).Where(x => !string.IsNullOrWhiteSpace(x)))
                d = d.Where(c => c.TienIch!.Contains(k));

            d = sapXep switch
            {
                "gia"     => d.OrderBy(c => c.GiaTu),
                "giagiam" => d.OrderByDescending(c => c.GiaTu),
                "danhgia" => d.OrderByDescending(c => c.DanhGia),
                _         => d.OrderBy(c => c.Ma)
            };

            var tatCa = _context.DuThuyens.AsNoTracking().Select(c => new { c.Ten, c.DiaDiem, c.TienIch }).ToList();
            ViewBag.TenAll = tatCa.Select(c => c.Ten).OrderBy(x => x).ToList();
            ViewBag.VinhAll = tatCa.Select(c => c.DiaDiem).Distinct().OrderBy(x => x).ToList();
            ViewBag.TienIchAll = tatCa.SelectMany(c => HamChuyenHTML.TachDau(c.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Vinh = vinh;
            ViewBag.Ten = ten;
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.SaoChon = sao ?? [];
            ViewBag.TienIchChon = tienIch ?? [];
            return View(d.ToList());
        }

        public IActionResult CruiseDetail(int id)
        {
            var c = _context.DuThuyens.AsNoTracking().Include(x => x.PhongDuThuyens).FirstOrDefault(x => x.Ma == id);
            if (c == null)
            {
                return NotFound();
            }

            ViewBag.AnhKhac = _context.DuThuyens.AsNoTracking()
                .Where(x => x.Ma != id).OrderBy(x => x.Ma).Select(x => x.HinhAnh).Take(4).ToList();
            return View(c);
        }

        // ═════════════ TRANG KHÁC ═════════════
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
