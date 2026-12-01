using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

// Phần mở rộng của DbContext (class gốc là partial) - thêm bảng tàu hỏa & du thuyền
public partial class CoSoDuLieuChuyenBayContext
{
    public virtual DbSet<ChuyenTau> ChuyenTaus { get; set; }

    public virtual DbSet<LoaiChoTau> LoaiChoTaus { get; set; }

    public virtual DbSet<DuThuyen> DuThuyens { get; set; }

    public virtual DbSet<PhongDuThuyen> PhongDuThuyens { get; set; }
}
