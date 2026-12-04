using System.Security.Claims;
using LTW.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Controllers
{
    /// <summary>
    /// Luồng đặt vé (phải đăng nhập): ThongTin (nhập thông tin) → ThanhToan (chọn cách trả) → ThanhCong,
    /// cộng với DonCuaToi (xem và xóa vé đã đặt). Giá luôn lấy từ SQL, không tin dữ liệu từ form.
    /// </summary>
    [Authorize]
    public class DatVeController : Controller
    {
        private readonly AppDb _context;   // cầu nối tới SQL (được đưa vào qua constructor)
        public DatVeController(AppDb context) { _context = context; }

        // Mã người dùng đang đăng nhập, đọc từ cookie. Dùng để chỉ cho người dùng thấy và sửa đơn CỦA MÌNH.
        private int MaNguoiDung => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // Gói thông tin chung của một dịch vụ (chuyến bay / tàu / du thuyền) để các hàm bên dưới dùng chung.
        private record DichVu(string Ten, string? HanhTrinh, DateTime? ThoiGian, decimal Gia, string? Anh);

        // Lấy thông tin + giá dịch vụ từ SQL (giá luôn lấy từ database, không tin dữ liệu từ form).
        // loai: "bay" / "tau" / "thuyen" (theo link nút "Đặt ngay"); id: mã chuyến.
        // ➜ Trả về null nếu không tìm thấy, nơi gọi sẽ trả lỗi 404.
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

        // Chép thông tin dịch vụ vào dữ liệu của trang (tên, hành trình, giờ, giá, ảnh) để trang hiển thị.
        private static void DoDichVu(ThongTinDatVeVM vm, DichVu dv)
        {
            vm.TenDichVu = dv.Ten;
            vm.HanhTrinh = dv.HanhTrinh;
            vm.ThoiGian = dv.ThoiGian;
            vm.DonGia = dv.Gia;
            vm.Anh = dv.Anh;
        }

        // Vé máy bay: nếu chuyến có hạng ghế thì giá và tên lấy theo hạng đã chọn (mặc định hạng rẻ nhất).
        // Bước: (1) chỉ áp dụng cho vé bay → (2) lấy các hạng của chuyến từ SQL → (3) chọn hạng → (4) đổi giá, đổi tên.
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

        // Không cho hai hành khách trong cùng một đơn dùng chung CCCD / Hộ chiếu.
        // Cách làm: gom các CCCD giống nhau thành nhóm → từ người thứ 2 trở đi trong nhóm bị báo lỗi ở đúng ô của họ.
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

        // Đảm bảo số khung nhập hành khách luôn bằng số lượng vé (thiếu thì thêm khung trống, dư thì bỏ bớt).
        private static void CoDinhHanhKhach(ThongTinDatVeVM vm)
        {
            vm.HanhKhach ??= new List<KhachVM>();
            while (vm.HanhKhach.Count < vm.SoLuong) vm.HanhKhach.Add(new KhachVM());
            if (vm.HanhKhach.Count > vm.SoLuong) vm.HanhKhach = vm.HanhKhach.Take(vm.SoLuong).ToList();
        }

        // ═════════════ BƯỚC 1: THÔNG TIN ═════════════

        // GET /DatVe/ThongTin?loai=bay&id=1: hiện form nhập thông tin (khi bấm "Đặt ngay" ở trang chi tiết).
        [HttpGet]
        public async Task<IActionResult> ThongTin(string loai, int id, int sl = 1, int? hg = null)
        {
            // Bước 1: tìm dịch vụ trong SQL; không có thì trả 404.
            var dv = await TimDichVu(loai, id);
            if (dv == null) return NotFound();

            // Bước 2: tạo dữ liệu cho trang, điền sẵn tên và email của người đang đăng nhập.
            var vm = new ThongTinDatVeVM
            {
                Loai = loai,
                MaDichVu = id,
                SoLuong = Math.Clamp(sl, 1, 9),
                MaHangGhe = hg,
                HoTen = User.Identity?.Name ?? "",
                Email = User.FindFirst(ClaimTypes.Email)?.Value ?? ""
            };
            DoDichVu(vm, dv);                  // Bước 3: gắn thông tin + giá dịch vụ
            await NapHangGhe(vm, dv);          // Bước 4: nếu là vé bay, nạp hạng ghế và đổi giá theo hạng
            CoDinhHanhKhach(vm);               // Bước 5: tạo đủ khung nhập hành khách
            vm.HanhKhach[0].HoTen = vm.HoTen;  // gợi ý: hành khách 1 là người đặt
            return View(vm);                   // ➜ Tiếp theo: hiện Views/DatVe/ThongTin.cshtml
        }

        // POST /DatVe/ThongTin: người dùng bấm "Tiếp tục". Có form đã điền được gửi lên trong vm.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ThongTin(ThongTinDatVeVM vm)
        {
            // Bước 1-2: lấy lại dịch vụ và giá từ SQL (không dùng giá từ form, tránh bị sửa giá).
            var dv = await TimDichVu(vm.Loai, vm.MaDichVu);
            if (dv == null) return NotFound();
            DoDichVu(vm, dv);
            await NapHangGhe(vm, dv);

            // Bước 3: chuẩn hóa số lượng (1 đến 9) và số khung hành khách.
            vm.SoLuong = Math.Clamp(vm.SoLuong, 1, 9);
            CoDinhHanhKhach(vm);

            // Bước 4: kiểm tra dữ liệu: quy tắc trong ThongTinDatVeVM / KhachVM + không trùng CCCD.
            KiemTraTrungCccd(vm);
            if (!ModelState.IsValid) return View(vm);   // sai thì hiện lại form kèm lỗi, dừng tại đây

            // Bước 5: tạo đơn hàng; tổng tiền = đơn giá × số lượng.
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
            // Bước 6: lưu vào SQL (đơn + các hành khách đi kèm được lưu cùng lúc), trạng thái "Chờ thanh toán".
            _context.DonHangs.Add(don);
            await _context.SaveChangesAsync();

            // Bước 7: ➜ Tiếp theo: chuyển sang trang thanh toán của đơn vừa tạo.
            return RedirectToAction(nameof(ThanhToan), new { id = don.Ma });
        }

        // ═════════════ BƯỚC 2: THANH TOÁN ═════════════

        // GET /DatVe/ThanhToan/5: hiện đơn để khách kiểm tra và chọn cách trả.
        [HttpGet]
        public async Task<IActionResult> ThanhToan(int id)
        {
            var don = await TimDon(id);                  // chỉ tìm trong các đơn của chính người đang đăng nhập
            if (don == null) return NotFound();
            if (don.TrangThai != "Chờ thanh toán")       // đã thanh toán rồi thì không cho trả lại, sang trang kết quả
                return RedirectToAction(nameof(ThanhCong), new { id });
            return View(don);
        }

        // POST /DatVe/XacNhan/5: khách bấm "Xác nhận đặt vé" sau khi chọn QR hoặc tại quầy.
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhan(int id, string phuongThuc)
        {
            var don = await _context.DonHangs.FirstOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == MaNguoiDung);
            if (don == null) return NotFound();
            if (phuongThuc != "QR" && phuongThuc != "Tại quầy") phuongThuc = "QR";   // chỉ nhận 2 giá trị hợp lệ

            don.PhuongThuc = phuongThuc;       // ghi cách thanh toán
            don.TrangThai = "Đã đặt";          // đổi trạng thái: Chờ thanh toán → Đã đặt
            await _context.SaveChangesAsync(); // lưu vào SQL (sửa dòng đã có, không thêm dòng mới)
            return RedirectToAction(nameof(ThanhCong), new { id });   // ➜ Tiếp theo: trang thành công
        }

        // ═════════════ BƯỚC 3: HOÀN TẤT ═════════════

        // GET /DatVe/ThanhCong/5: hiện mã đơn và thông tin đặt vé.
        public async Task<IActionResult> ThanhCong(int id)
        {
            var don = await TimDon(id);
            if (don == null) return NotFound();
            return View(don);
        }

        // ═════════════ VÉ ĐÃ ĐẶT ═════════════

        // GET /DatVe/DonCuaToi: danh sách đơn của người đang đăng nhập, mới nhất lên đầu.
        public async Task<IActionResult> DonCuaToi()
        {
            var ds = await _context.DonHangs.AsNoTracking()
                .Where(x => x.MaNguoiDung == MaNguoiDung)
                .OrderByDescending(x => x.NgayDat).ToListAsync();
            return View(ds);
        }

        // POST /DatVe/Xoa/5: xóa một đơn của chính mình (hành khách của đơn tự xóa theo vì đã đặt xóa dây chuyền trong SQL).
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

        // Tìm đơn theo mã VÀ theo chủ đơn: người này không xem được đơn của người khác dù gõ đúng mã.
        private Task<DonHang?> TimDon(int id) =>
            _context.DonHangs.AsNoTracking().Include(x => x.Khachs).FirstOrDefaultAsync(x => x.Ma == id && x.MaNguoiDung == MaNguoiDung);

        // Tạo mã đơn dạng 6TT-123456, lặp lại nếu lỡ trùng với mã đã có trong SQL.
        private async Task<string> TaoMaDon()
        {
            string ma;
            do { ma = "6TT-" + Random.Shared.Next(100000, 999999); }
            while (await _context.DonHangs.AnyAsync(x => x.MaDon == ma));
            return ma;
        }
    }
}
