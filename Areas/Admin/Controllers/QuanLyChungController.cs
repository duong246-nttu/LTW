using System.Linq.Expressions;
using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>
    /// Khuôn mẫu chung cho trang quản lý dạng "danh sách + thêm + sửa + xóa".
    /// Chuyến tàu và du thuyền dùng chung khuôn này, mỗi bên chỉ khai báo phần riêng
    /// (bảng nào, tìm theo cột nào, cho sửa những trường nào).
    /// T là loại dữ liệu cần quản lý (ChuyenTau, DuThuyen...).
    /// </summary>
    public abstract class QuanLyChungController<T> : AdminBaseController where T : class, new()
    {
        protected readonly AppDb _context;
        protected QuanLyChungController(AppDb context) { _context = context; }

        // ── Phần riêng của từng loại (lớp con phải khai báo) ──
        protected abstract DbSet<T> Bang { get; }                                    // bảng SQL
        protected abstract string TenGoi { get; }                                    // tên gọi dùng trong thông báo lỗi
        protected abstract IQueryable<T> TimKiem(IQueryable<T> d, string tuKhoa);    // tìm theo từ khóa
        protected abstract IQueryable<T> SapXep(IQueryable<T> d);                    // thứ tự hiển thị
        protected abstract Expression<Func<T, object>>[] TruongChoPhep { get; }      // các trường form được phép sửa

        // ── Danh sách ── GET /Admin/ChuyenTau  (hoặc /Admin/DuThuyen)
        public async Task<IActionResult> Index(string? q)
        {
            // Bước 1: lấy bảng; AsNoTracking = chỉ đọc, chạy nhanh hơn.
            var d = Bang.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q)) d = TimKiem(d, q.Trim());
            // Bước 2: có từ khóa thì lọc theo cột riêng của từng loại (hàm TimKiem ở lớp con).
            // Bước 3: sắp xếp rồi chạy SQL (ToListAsync), ➜ Tiếp theo: Areas/Admin/Views/<Loại>/Index.cshtml hiện bảng.
            ViewBag.Q = q;
            return View(await SapXep(d).ToListAsync());
        }

        // ── Thêm mới ── GET: hiện form trống dùng chung với trang Sửa (Form.cshtml)
        public IActionResult Create() => View("Form", new T());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection _)
        {
            // POST: bấm "Lưu". Bước 1: tạo đối tượng rỗng. Bước 2: Nap() chép dữ liệu từ form vào đối tượng và kiểm tra.
            var e = new T();
            if (!await Nap(e)) return View("Form", e);   // sai dữ liệu thì hiện lại form kèm lỗi, dừng tại đây
            Bang.Add(e);                                  // Bước 3: đánh dấu thêm mới
            await _context.SaveChangesAsync();            // Bước 4: ghi vào SQL
            return RedirectToAction(nameof(Index));       // ➜ Tiếp theo: về danh sách
        }

        // ── Sửa ── GET /Admin/ChuyenTau/Edit/3: hiện form có sẵn dữ liệu cũ
        public async Task<IActionResult> Edit(int id)
        {
            var e = await Bang.FindAsync(id);
            if (e == null) return NotFound();
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            // POST: lấy dòng cũ từ SQL → Nap() ghi đè các trường được phép từ form → lưu.
            var e = await Bang.FindAsync(id);
            if (e == null) return NotFound();
            if (!await Nap(e)) return View("Form", e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ── Xóa ── POST (nút "Xóa" có hộp xác nhận ở trang danh sách)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await Bang.FindAsync(id);
            if (e != null)
            {
                try
                {
                    Bang.Remove(e);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    TempData["Loi"] = $"Không xóa được {TenGoi} này vì còn dữ liệu liên quan.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Chỉ cập nhật các trường cho phép, giữ nguyên dữ liệu khác trong database
        private Task<bool> Nap(T e) => TryUpdateModelAsync(e, "", TruongChoPhep);
    }
}
