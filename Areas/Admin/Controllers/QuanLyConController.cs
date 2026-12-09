using LTW.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    // ════════════════════════════════════════════════════════════════════════
    //  Khuôn chung cho trang quản lý "mục con" của một chuyến:
    //  hạng ghế (chuyến bay), loại ghế (chuyến tàu), phòng (du thuyền).
    //  Lớp con chỉ cần khai báo phần riêng; Thêm / Sửa / Xóa dùng chung ở đây.
    // ════════════════════════════════════════════════════════════════════════
    public abstract class QuanLyConController<T> : AdminBaseController where T : class
    {
        protected readonly AppDb _context;
        protected QuanLyConController(AppDb context)
        {
            _context = context;
        }

        // ── Phần lớp con phải khai báo ──
        protected abstract string ThamSoCha { get; }      // tên tham số chuyến cha trên URL: "bay" / "tau" / "thuyen"
        protected abstract DbSet<T> Bang { get; }
        protected abstract int MaCha(T e);
        protected abstract Task<T?> TaoMoi(int maCha);     // trả null nếu chuyến cha không tồn tại
        protected abstract Task<T?> TimKemCha(int id);
        protected abstract Task<bool> Nap(T e);

        // ── Thêm mới ──
        protected async Task<IActionResult> HienFormMoi(int maCha)
        {
            var e = await TaoMoi(maCha);
            if (e == null)
            {
                return NotFound();
            }
            return View("Form", e);
        }

        protected async Task<IActionResult> LuuMoi(int maCha)
        {
            var e = await TaoMoi(maCha);
            if (e == null)
            {
                return NotFound();
            }
            if (!await Nap(e))
            {
                return View("Form", e);
            }
            Bang.Add(e);
            await _context.SaveChangesAsync();
            return VeDanhSach(maCha);
        }

        // ── Sửa ──
        public async Task<IActionResult> Edit(int id)
        {
            var e = await TimKemCha(id);
            if (e == null)
            {
                return NotFound();
            }
            return View("Form", e);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection _)
        {
            var e = await TimKemCha(id);
            if (e == null)
            {
                return NotFound();
            }
            if (!await Nap(e))
            {
                return View("Form", e);
            }
            await _context.SaveChangesAsync();
            return VeDanhSach(MaCha(e));
        }

        // ── Xóa ──
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            var e = await Bang.FindAsync(id);
            if (e == null)
            {
                return NotFound();
            }
            Bang.Remove(e);
            await _context.SaveChangesAsync();
            return VeDanhSach(MaCha(e));
        }

        // Quay về danh sách của chuyến cha, ví dụ /Admin/GheBay?bay=3
        private IActionResult VeDanhSach(int maCha) =>
            RedirectToAction("Index", new RouteValueDictionary { [ThamSoCha] = maCha });
    }
}
