using System.Diagnostics;
using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    /// <summary>
    /// Các trang cho khách xem: trang chủ, tìm và xem chi tiết chuyến bay / tàu hỏa / du thuyền.
    /// Mỗi trang đều theo 3 bước: (1) lọc dữ liệu từ SQL, (2) sắp xếp, (3) đưa sang View.
    /// </summary>
    public class HomeController : Controller
    {
        // Luồng chung của mọi trang: trình duyệt gọi địa chỉ → route tìm hàm tương ứng ở đây
        // → hàm lấy dữ liệu từ SQL qua _context → return View(dữ liệu) → file .cshtml cùng tên hiển thị.
        private readonly AppDb _context; // cầu nối tới SQL Server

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
            // Gom dữ liệu 3 khu vực của trang chủ vào một gói (TrangChuVM).
            var vm = new TrangChuVM
            {
                // 6 chuyến bay gần nhất (trừ 2 chuyến không muốn hiện ở trang chủ)
                ChuyenBays = ChuyenBayDayDu()
                    .Where(cb => cb.SoHieu != "VJ392" && cb.SoHieu != "VN7201")
                    .OrderBy(cb => cb.GioDi).Take(6).ToList(),

                // 3 chuyến tàu có nhãn nổi bật
                ChuyenTaus = _context.ChuyenTaus.AsNoTracking()
                    .Where(t => t.Nhan != null)
                    .OrderBy(t => t.Ma).Take(3).ToList(),

                // 3 du thuyền được đánh dấu nổi bật
                DuThuyens = _context.DuThuyens.AsNoTracking()
                    .Where(d => d.NoiBat)
                    .OrderBy(d => d.Ma).Take(3).ToList()
            };
            return View(vm);   // ➜ Tiếp theo: hiện Views/Home/Index.cshtml với dữ liệu trong vm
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
        // Ô nào không nhập thì tham số là null, nên chỉ lọc theo những ô có nhập.
        public IActionResult Flight(string? di, string? den, DateTime? ngay, string? q, string? sapXep, int[]? hang, string[]? gio)
        {
            di = Cat(di); den = Cat(den); q = Cat(q);   // Bước 0: làm sạch ô nhập
            var d = ChuyenBayDayDu();                   // Bước 0: lấy TẤT CẢ chuyến bay (chưa chạy SQL, mới chuẩn bị câu truy vấn)

            // Bước 1: lọc (ô nào có nhập mới lọc)
            if (di != null)  d = d.Where(c => c.NoiDi.Iata == di || c.NoiDi.ThanhPho.Contains(di));
            if (den != null) d = d.Where(c => c.NoiDen.Iata == den || c.NoiDen.ThanhPho.Contains(den));
            if (q != null)   d = d.Where(c => c.NoiDi.ThanhPho.Contains(q) || c.NoiDen.ThanhPho.Contains(q) || c.Hang.Ten.Contains(q));
            if (hang is { Length: > 0 }) d = d.Where(c => hang.Contains(c.MaHang));
            if (ngay.HasValue)
            {
                var n = ngay.Value.Date;
                d = d.Where(c => c.GioDi.Date == n);
            }
            if (gio is { Length: > 0 })
            {
                // Buổi sáng < 12h, chiều 12h đến 18h, tối từ 18h
                bool sang = gio.Contains("sang"), chieu = gio.Contains("chieu"), toi = gio.Contains("toi");
                d = d.Where(c => (sang && c.GioDi.Hour < 12)
                              || (chieu && c.GioDi.Hour >= 12 && c.GioDi.Hour < 18)
                              || (toi && c.GioDi.Hour >= 18));
            }

            // Bước 2: sắp xếp
            d = sapXep switch
            {
                "gia"   => d.OrderBy(c => c.GiaVe),
                "gio"   => d.OrderBy(c => c.GioDi),
                "nhanh" => d.OrderBy(c => EF.Functions.DateDiffMinute(c.GioDi, c.GioDen)),
                _       => d.OrderBy(c => c.Ma)
            };

            // Bước 3: gửi dữ liệu và lựa chọn hiện tại sang View (để giữ lại trạng thái bộ lọc).
            // ViewBag là "túi" đựng thêm dữ liệu cho View. Chỉ đến d.ToList() ở cuối thì SQL mới thật sự chạy.
            ViewBag.Hang = _context.Hangs.AsNoTracking().OrderBy(h => h.Ten).ToList();
            ViewBag.Di = di;
            ViewBag.Den = den;
            ViewBag.Ngay = ngay?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.HangChon = hang ?? Array.Empty<int>();
            ViewBag.GioChon = gio ?? Array.Empty<string>();
            return View(d.ToList());   // ➜ Tiếp theo: hiện Views/Home/Flight.cshtml, mỗi chuyến thành một thẻ
        }

        // GET /Home/FlightDetail/3: trang chi tiết một chuyến bay (id = mã chuyến trong link).
        public IActionResult FlightDetail(int id)
        {
            var cb = ChuyenBayDayDu().FirstOrDefault(c => c.Ma == id);   // lấy đúng 1 chuyến
            if (cb == null) return NotFound();                           // không có → trang 404
            return View(cb);                                             // ➜ Tiếp theo: Views/Home/FlightDetail.cshtml (có nút "Đặt ngay" → DatVeController)
        }

        // ═════════════ VÉ TÀU HỎA ═════════════ (cùng cách làm với vé máy bay)
        public IActionResult Train(string? di, string? den, string? q, string? sapXep, string[]? mac, string[]? tienIch)
        {
            di = Cat(di); den = Cat(den); q = Cat(q);
            var d = _context.ChuyenTaus.AsNoTracking().AsQueryable();

            // Bước 1: lọc
            if (di != null)  d = d.Where(t => t.GaDi.Contains(di));
            if (den != null) d = d.Where(t => t.GaDen.Contains(den));
            if (q != null)   d = d.Where(t => t.Ten.Contains(q) || t.GaDi.Contains(q) || t.GaDen.Contains(q) || t.HanhTrinh!.Contains(q));
            if (mac is { Length: > 0 }) d = d.Where(t => mac.Contains(t.Mac));
            foreach (var ti in tienIch ?? Array.Empty<string>())   // phải có đủ mọi tiện ích đã chọn
            {
                if (string.IsNullOrWhiteSpace(ti)) continue;
                var k = ti;                                         // copy ra biến riêng cho lambda
                d = d.Where(t => t.TienIch!.Contains(k));
            }

            // Bước 2: sắp xếp
            d = sapXep switch
            {
                "gia" => d.OrderBy(t => t.GiaVe),
                "gio" => d.OrderBy(t => t.GioDi.TimeOfDay),
                _     => d.OrderBy(t => t.Ma)
            };

            // Bước 3: dữ liệu cho bộ lọc bên trái (lấy từ tất cả các chuyến)
            var tatCa = _context.ChuyenTaus.AsNoTracking().Select(t => new { t.Mac, t.TienIch, t.Ten }).ToList();
            ViewBag.MacMap = tatCa.DistinctBy(t => t.Mac).ToDictionary(t => t.Mac, t => t.Ten);
            ViewBag.TienIchAll = tatCa.SelectMany(t => HamChuyenHTML.TachDau(t.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Di = di;
            ViewBag.Den = den;
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.MacChon = mac ?? Array.Empty<string>();
            ViewBag.TienIchChon = tienIch ?? Array.Empty<string>();
            return View(d.ToList());   // ➜ Tiếp theo: Views/Home/Train.cshtml
        }

        public IActionResult TrainDetail(int id)
        {
            // Include(GheTaus) = lấy kèm các loại ghế của chuyến tàu này.
            var t = _context.ChuyenTaus.AsNoTracking().Include(x => x.GheTaus).FirstOrDefault(x => x.Ma == id);
            if (t == null) return NotFound();

            // Ảnh của 3 chuyến khác để trang trí
            ViewBag.AnhKhac = _context.ChuyenTaus.AsNoTracking()
                .Where(x => x.Ma != id).OrderBy(x => x.Ma).Select(x => x.HinhAnh).Take(3).ToList();
            return View(t);
        }

        // ═════════════ DU THUYỀN ═════════════ (cùng cách làm với vé máy bay)
        public IActionResult Cruise(string? vinh, string? ten, string? q, string? sapXep, int[]? sao, string[]? tienIch)
        {
            vinh = Cat(vinh); ten = Cat(ten); q = Cat(q);
            var d = _context.DuThuyens.AsNoTracking().AsQueryable();

            // Bước 1: lọc
            if (vinh != null) d = d.Where(c => c.DiaDiem.Contains(vinh));
            if (ten != null)  d = d.Where(c => c.Ten.Contains(ten));
            if (q != null)    d = d.Where(c => c.Ten.Contains(q) || c.DiaDiem.Contains(q));
            if (sao is { Length: > 0 }) d = d.Where(c => sao.Contains(c.SoSao));
            foreach (var ti in tienIch ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(ti)) continue;
                var k = ti;
                d = d.Where(c => c.TienIch!.Contains(k));
            }

            // Bước 2: sắp xếp
            d = sapXep switch
            {
                "gia"     => d.OrderBy(c => c.GiaTu),
                "giagiam" => d.OrderByDescending(c => c.GiaTu),
                "danhgia" => d.OrderByDescending(c => c.DanhGia),
                _         => d.OrderBy(c => c.Ma)
            };

            // Bước 3: dữ liệu cho bộ lọc
            var tatCa = _context.DuThuyens.AsNoTracking().Select(c => new { c.Ten, c.DiaDiem, c.TienIch }).ToList();
            ViewBag.TenAll = tatCa.Select(c => c.Ten).OrderBy(x => x).ToList();
            ViewBag.VinhAll = tatCa.Select(c => c.DiaDiem).Distinct().OrderBy(x => x).ToList();
            ViewBag.TienIchAll = tatCa.SelectMany(c => HamChuyenHTML.TachDau(c.TienIch, ',')).Distinct().OrderBy(x => x).ToList();
            ViewBag.Vinh = vinh;
            ViewBag.Ten = ten;
            ViewBag.SapXep = sapXep ?? "";
            ViewBag.SaoChon = sao ?? Array.Empty<int>();
            ViewBag.TienIchChon = tienIch ?? Array.Empty<string>();
            return View(d.ToList());   // ➜ Tiếp theo: Views/Home/Cruise.cshtml
        }

        public IActionResult CruiseDetail(int id)
        {
            // Include(PhongDuThuyens) = lấy kèm các phòng của du thuyền này.
            var c = _context.DuThuyens.AsNoTracking().Include(x => x.PhongDuThuyens).FirstOrDefault(x => x.Ma == id);
            if (c == null) return NotFound();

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
