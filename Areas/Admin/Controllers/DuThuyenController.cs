using System.Linq.Expressions;
using LTW.Models;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>Quản lý du thuyền (danh sách, thêm, sửa, xóa lấy từ QuanLyChungController)</summary>
    public class DuThuyenController : QuanLyChungController<DuThuyen>
    {
        public DuThuyenController(AppDb context) : base(context) { }

        protected override DbSet<DuThuyen> Bang => _context.DuThuyens;
        protected override string TenGoi => "du thuyền";

        protected override IQueryable<DuThuyen> TimKiem(IQueryable<DuThuyen> d, string k) =>
            d.Where(x => x.Ten.Contains(k) || x.DiaDiem.Contains(k));

        protected override IQueryable<DuThuyen> SapXep(IQueryable<DuThuyen> d) => d.OrderBy(x => x.Ten);

        protected override Expression<Func<DuThuyen, object>>[] TruongChoPhep => new Expression<Func<DuThuyen, object>>[]
        {
            x => x.Ten, x => x.DiaDiem, x => x.NamHaThuy, x => x.VoTau, x => x.SoPhong, x => x.SoSao,
            x => x.GiaTu, x => x.HinhAnh, x => x.DanhGia, x => x.SoDanhGia, x => x.TienIch, x => x.DiemNoiBat,
            x => x.GioiThieu, x => x.DiaChiCang, x => x.HanhTrinh, x => x.DieuHanh, x => x.NoiBat, x => x.TrangThai
        };
    }
}
