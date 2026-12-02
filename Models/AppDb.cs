using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>DbContext của website (database quanlycacchuyen)</summary>
public class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options)
    {
    }

    public DbSet<ChuyenBay> ChuyenBays { get; set; }
    public DbSet<Hang> Hangs { get; set; }
    public DbSet<MayBay> MayBays { get; set; }
    public DbSet<HangGheBay> HangGheBays { get; set; }
    public DbSet<SanBay> SanBays { get; set; }

    public DbSet<ChuyenTau> ChuyenTaus { get; set; }
    public DbSet<GheTau> GheTaus { get; set; }

    public DbSet<DuThuyen> DuThuyens { get; set; }
    public DbSet<PhongDuThuyen> PhongDuThuyens { get; set; }

    public DbSet<NguoiDung> NguoiDungs { get; set; }
    public DbSet<DonHang> DonHangs { get; set; }
    public DbSet<KhachDi> KhachDis { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_CI_AS");

        modelBuilder.Entity<ChuyenBay>(e =>
        {
            e.Property(x => x.TrangThai).HasDefaultValue("Đang lên lịch");

            e.HasOne(x => x.Hang).WithMany(h => h.ChuyenBays)
                .OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("fk_cb_hang");
            e.HasOne(x => x.MayBay).WithMany(m => m.ChuyenBays).HasConstraintName("fk_cb_may_bay");
            e.HasOne(x => x.NoiDi).WithMany(s => s.ChuyenBayDis)
                .OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("fk_cb_di");
            e.HasOne(x => x.NoiDen).WithMany(s => s.ChuyenBayDens)
                .OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("fk_cb_den");
        });

        modelBuilder.Entity<Hang>().Property(x => x.Iata).IsFixedLength();
        modelBuilder.Entity<SanBay>().Property(x => x.Iata).IsFixedLength();

        modelBuilder.Entity<MayBay>(e =>
        {
            e.HasOne(x => x.Hang).WithMany(h => h.MayBays)
                .OnDelete(DeleteBehavior.ClientSetNull).HasConstraintName("fk_may_bay_hang");
        });
    }
}
