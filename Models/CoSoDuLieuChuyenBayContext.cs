using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

public partial class CoSoDuLieuChuyenBayContext : DbContext
{
    public CoSoDuLieuChuyenBayContext()
    {
    }

    public CoSoDuLieuChuyenBayContext(DbContextOptions<CoSoDuLieuChuyenBayContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChuyenBay> ChuyenBays { get; set; }

    public virtual DbSet<HangHangKhong> HangHangKhongs { get; set; }

    public virtual DbSet<MayBay> MayBays { get; set; }

    public virtual DbSet<SanBay> SanBays { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Vietnamese_CI_AS");

        modelBuilder.Entity<ChuyenBay>(entity =>
        {
            entity.HasKey(e => e.MaChuyenBay).HasName("PK__chuyen_b__214EC4EFB6F15B0E");

            entity.Property(e => e.TrangThai).HasDefaultValue("Đang lên lịch");

            entity.HasOne(d => d.MaHangNavigation).WithMany(p => p.ChuyenBays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cb_hang");

            entity.HasOne(d => d.MaMayBayNavigation).WithMany(p => p.ChuyenBays).HasConstraintName("fk_cb_may_bay");

            entity.HasOne(d => d.SanBayDenNavigation).WithMany(p => p.ChuyenBaySanBayDenNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cb_den");

            entity.HasOne(d => d.SanBayDiNavigation).WithMany(p => p.ChuyenBaySanBayDiNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cb_di");
        });

        modelBuilder.Entity<HangHangKhong>(entity =>
        {
            entity.HasKey(e => e.MaHang).HasName("PK__hang_han__6DE84043F1B1655F");

            entity.Property(e => e.MaIata).IsFixedLength();
        });

        modelBuilder.Entity<MayBay>(entity =>
        {
            entity.HasKey(e => e.MaMayBay).HasName("PK__may_bay__20E7D6EA84AB1403");

            entity.HasOne(d => d.MaHangNavigation).WithMany(p => p.MayBays)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_may_bay_hang");
        });

        modelBuilder.Entity<SanBay>(entity =>
        {
            entity.HasKey(e => e.MaSanBay).HasName("PK__san_bay__8A2061A9C67F2A9B");

            entity.Property(e => e.MaIata).IsFixedLength();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
