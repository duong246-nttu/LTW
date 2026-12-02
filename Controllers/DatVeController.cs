using System.Security.Claims;
using LTW.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    [Authorize]
    public class DatVeController : Controller
    {
        private readonly AppDb _context;
        public DatVeController(AppDb context) { _context = context; }

        private int MaNguoiDung => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        private record DichVu(string Ten, string? HanhTrinh, DateTime? ThoiGian, decimal Gia, string? Anh);

        // Lấy thông tin + giá dịch vụ từ SQL (giá luôn lấy từ database, không tin dữ liệu từ form)
        private async Task<DichVu?> TimDichVu(string loai, int id)
        {
            switch (loai)
            {
                case "bay":
                    var cb = await _context.ChuyenBays.AsNoTracking()
                        .Include(c => c.Hang).Include(c => c.MayBay).Include(c => c.NoiDi).Include(c => c.NoiDen)
                        .FirstOrDefaultAsync(c => c.Ma == id);
                    return cb == null ? null : new DichVu($"{cb.Hang.Ten} {cb.SoHieu}",
                        $"{cb.NoiDi.ThanhPho} → {cb.NoiDen.ThanhPho}", cb.GioDi, cb.GiaVe ?? 0, cb.Anh);
                case "tau":
                    var t = await _context.ChuyenTaus.AsNoTracking().FirstOrDefaultAsync(c => c.Ma == id);
                    return t == null ? null : new DichVu($"{t.Ten} ({t.Mac})",
                        $"{t.GaDiNgan} → {t.GaDenNgan}", t.GioDi, t.GiaVe, t.Anh);
                case "thuyen":
                    var d = await _context.DuThuyens.AsNoTracking().FirstOrDefaultAsync(c => c.Ma == id);
                    return d == null ? null : new DichVu(d.Ten, d.DiaDiem, null, d.GiaTu, d.Anh);
                default:
                    return null;
            }
        }

        private static void DoDichVu(ThongTinDatVeVM vm, DichVu dv)
        {
            vm.TenDichVu = dv.Ten;
            vm.HanhTrinh = dv.HanhTrinh;
            vm.ThoiGian = dv.ThoiGian;
            vm.DonGia = dv.Gia;
            vm.Anh = dv.Anh;
        }

        // Vé máy bay: nếu chuyến có hạng ghế thì giá và tên lấy theo hạng đã chọn (mặc định hạng đầu tiên)
        private async Task NapHangGhe(ThongTinDatVeVM vm, DichVu dv)
        {
            if (vm.Loai != "bay") return;
            vm.HangGhes = await _context.HangGheBays.AsNoTracking()
                .Where(h => h.MaChuyenBay == vm.MaDichVu).OrderBy(h => h.Gia).ToListAsync();
            if (vm.HangGhes.Count == 0) { vm.MaHangGhe = null; return; }

            var chon = vm.HangGhes.FirstOrDefault(h => h.Ma == vm.MaHangGhe) ?? vm.HangGhes[0];
            vm.MaHangGhe = chon.Ma;
            vm.DonGia = chon.Gia;
            vm.TenDichVu = dv.Ten + " - " + chon.Ten;
        }

        // Không cho hai hành khách trong cùng một đơn dùng chung CCCD / Hộ chiếu
        private void KiemTraTrungCccd(ThongTinDatVeVM vm)
        {
            var trung = vm.HanhKhach
                .Select((k, i) => (Cccd: (k.Cccd ?? "").Trim().ToUpperInvariant(), Index: i))
                .Where(x => x.Cccd.Length > 0)
                .GroupBy(x => x.Cccd)
                .Where(g => g.Count() > 1)
                .SelectMany(g => g.Skip(1));
            foreach (var x in trung)
                ModelState.AddModelError($"HanhKhach[{x.Index}].Cccd", "CCCD / Hộ chiếu này đã nhập cho hành khách khác trong đơn");
        }

        private static void CoDinhHanhKhach(ThongTinDatVeVM vm)
        {
            vm.HanhKhach ??= new List<KhachVM>();
            while (vm.HanhKhach.Count < vm.SoLuong) vm.HanhKhach.Add(new KhachVM());
            if (vm.HanhKhach.Count > vm.SoLuong) vm.HanhKhach = vm.HanhKhach.Take(vm.SoLuong).ToList();
        }

        // ───────────── BƯỚC 1: THÔNG TIN ─────────────
        [HttpGet]
        public async Task<IActionResult> ThongTin(string loai, int id, int sl = 1, int? hg = null)
        {
            var dv = await TimDichVu(loai, id);
            if (dv == null) return NotFound();

            var vm = new ThongTinDatVeVM
            {
                Loai = loai,
                MaDichVu = id,
                SoLuong = Math.Clamp(sl, 1, 9),
                MaHangGhe = hg,
                HoTen = User.Identity?.Name ?? "",
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? ""
            };
            DoDichVu(vm, dv);
            await NapHangGhe(vm, dv);
            CoDinhHanhKhach(vm);
            vm.HanhKhach[0].HoTen = vm.HoTen; // gợi ý: hành khách 1 là người đặt
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ThongTin(ThongTinDatVeVM vm)
        {
            var dv = await TimDichVu(vm.Loai, vm.MaDichVu);
            if (dv == null) return NotFound();
            DoDichVu(vm, dv);
            await NapHangGhe(vm, dv);

            vm.SoLuong = Math.Clamp(vm.SoLuong, 1, 9);
            CoDinhHanhKhach(vm);
            KiemTraTrungCccd(vm);
            if (!ModelState.IsValid) return View(vm);

            var don = new DonHang
            {
                MaDon = await TaoMaDon(),
                MaNguoiDung = MaNguoiDung,
                Loai = vm.Loai,
                MaDichVu = vm.MaDichVu,
                TenDichVu = vm.TenDichVu,
                HanhTrinh = dv.HanhTrinh,
                ThoiGian = dv.ThoiGian,
                SoLuong = vm.SoLuong,
                DonGia = vm.DonGia,
                TongTien = vm.DonGia * vm.SoLuong,
                HoTen = vm.HoTen.Trim(),
                Email = vm.Email.Trim(),
                SoDienThoai = vm.SoDienThoai.Trim(),
                Khachs = vm.HanhKhach.Select(k => new KhachDi
                {
                    HoTen = k.HoTen.Trim(),
                    Cccd = k.Cccd.Trim(),
                    SoDienThoai = k.SoDienThoai.Trim(),
                    NamSinh = k.NamSinh ?? 0
                }).ToList(),
                GhiChu = string.IsNullOrWhiteSpace(vm.GhiChu) ? null : vm.GhiChu.Trim()
            };
            _context.DonHangs.Add(don);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ThanhToan), new { id = don.Ma });
        }

        // ───────────── BƯỚC 2: THANH TOÁN ─────────────
        [HttpGet]
        public async Task<IActionResult> ThanhToan(int id)
        {
            var don = await TimDon(id);
            if (don == null) return NotFound();
            if (don.TrangThai != "Chờ thanh toán") return RedirectToAction(nameof(ThanhCong), new { id });
            return View(don);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhan(int id, string phuongThuc)
        {
            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == MaNguoiDung);
            if (don == null) return NotFound();
            if (phuongThuc != "QR" && phuongThuc != "Tại quầy") phuongThuc = "QR";

            don.PhuongThuc = phuongThuc;
            don.TrangThai = "Đã đặt";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ThanhCong), new { id });
        }

        // ───────────── BƯỚC 3: HOÀN TẤT ─────────────
        public async Task<IActionResult> ThanhCong(int id)
        {
            var don = await TimDon(id);
            if (don == null) return NotFound();
            return View(don);
        }

        // ───────────── VÉ ĐÃ ĐẶT ─────────────
        public async Task<IActionResult> DonCuaToi()
        {
            var ds = await _context.DonHangs.AsNoTracking()
                .Where(x => x.MaNguoiDung == MaNguoiDung)
                .OrderByDescending(x => x.NgayDat).ToListAsync();
            return View(ds);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == MaNguoiDung);
            if (don != null)
            {
                _context.DonHangs.Remove(don);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(DonCuaToi));
        }

        private Task<DonHang?> TimDon(int id) =>
            _context.DonHangs.AsNoTracking().Include(x => x.Khachs).FirstOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == MaNguoiDung);

        private async Task<string> TaoMaDon()
        {
            string ma;
            do { ma = "6TT-" + Random.Shared.Next(100000, 999999); }
            while (await _context.DonHangs.AnyAsync(x => x.MaDon == ma));
            return ma;
        }
    }
}
