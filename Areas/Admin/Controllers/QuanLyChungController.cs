using System.Linq.Expressions;
using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    public abstract class QuanLyChungController<T> : AdminBaseController where T : class, new()
    {
        protected readonly AppDb _context;
        protected QuanLyChungController(AppDb context)
        {
            _context = context;
        }

        protected abstract DbSet<T> Bang { get; }
        protected abstract string TenGoi { get; }
        protected abstract IQueryable<T> TimKiem(IQueryable<T> d, string tuKhoa);
        protected abstract IQueryable<T> SapXep(IQueryable<T> d);
        protected abstract Expression<Func<T, object>>[] TruongChoPhep { get; }

        // ── Danh sách ── GET /Admin/ChuyenTau  (hoặc /Admin/DuThuyen)
        public async Task<IActionResult> Index(string? q)
        {
            var d = Bang.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                d = TimKiem(d, q.Trim());
            }
            ViewBag.Q = q;
            return View(await SapXep(d).ToListAsync());
        }

        // ── Thêm mới ── GET: hiện form trống dùng chung với trang Sửa (Form.cshtml)
        public IActionResult Create() => View("Form", new T());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection _)
        {
            var e = new T();
            if (!await Nap(e))
            {
                return View("Form", e);
            }
            Bang.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ── Sửa ── GET /Admin/ChuyenTau/Edit/3: hiện form có sẵn dữ liệu cũ
        public async Task<IActionResult> Edit(int id)
        {
            var e = await Bang.FindAsync(id);
            if (e == null)
            {
                return NotFound();
            }
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await Bang.FindAsync(id);
            if (e == null)
            {
                return NotFound();
            }
            if (!await Nap(e))
            {
                return View("Form", e);
            }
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
