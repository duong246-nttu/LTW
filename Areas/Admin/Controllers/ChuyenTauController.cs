using System.Linq.Expressions;
using LTW.Models;
using Microsoft.EntityFrameworkCore;

namespace LTW.Areas.Admin.Controllers
{
    /// <summary>Quản lý chuyến tàu (danh sách, thêm, sửa, xóa lấy từ QuanLyChungController)</summary>
    public class ChuyenTauController : QuanLyChungController<ChuyenTau>
    {
        public ChuyenTauController(AppDb context) : base(context) { }

        protected override DbSet<ChuyenTau> Bang => _context.ChuyenTaus;
        protected override string TenGoi => "chuyến tàu";

        protected override IQueryable<ChuyenTau> TimKiem(IQueryable<ChuyenTau> d, string k) =>
            d.Where(x => x.Mac.Contains(k) || x.Ten.Contains(k) || x.GaDi.Contains(k) || x.GaDen.Contains(k));

        protected override IQueryable<ChuyenTau> SapXep(IQueryable<ChuyenTau> d) => d.OrderBy(x => x.GioDi);

        protected override Expression<Func<ChuyenTau, object>>[] TruongChoPhep => new Expression<Func<ChuyenTau, object>>[]
        {
            x => x.Mac, x => x.Ten, x => x.PhuDe, x => x.GaDi, x => x.GaDen, x => x.HanhTrinh,
            x => x.GioDi, x => x.GioDen, x => x.GiaVe, x => x.HinhAnh, x => x.DanhGia, x => x.SoDanhGia,
            x => x.TienIch, x => x.DiemNoiBat, x => x.GioiThieu, x => x.DieuHanh, x => x.Nhan, x => x.TrangThai
        };
    }
}
