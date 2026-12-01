using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("chuyen_bay")]
[Index("SanBayDi", "SanBayDen", "GioKhoiHanh", Name = "idx_chuyen_bay_hanh_trinh")]
public partial class ChuyenBay
{
    [Key]
    [Column("ma_chuyen_bay")]
    public int MaChuyenBay { get; set; }

    [Column("so_hieu")]
    [StringLength(10)]
    [Unicode(false)]
    public string SoHieu { get; set; } = null!;

    [Column("ma_hang")]
    public int MaHang { get; set; }

    [Column("ma_may_bay")]
    public int? MaMayBay { get; set; }

    [Column("san_bay_di")]
    public int SanBayDi { get; set; }

    [Column("san_bay_den")]
    public int SanBayDen { get; set; }

    [Column("gio_khoi_hanh")]
    [Precision(0)]
    public DateTime GioKhoiHanh { get; set; }

    [Column("gio_den")]
    [Precision(0)]
    public DateTime GioDen { get; set; }

    [Column("gia_ve", TypeName = "decimal(12, 2)")]
    public decimal? GiaVe { get; set; }

    [Column("trang_thai")]
    [StringLength(30)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaHang")]
    [InverseProperty("ChuyenBays")]
    public virtual HangHangKhong MaHangNavigation { get; set; } = null!;

    [ForeignKey("MaMayBay")]
    [InverseProperty("ChuyenBays")]
    public virtual MayBay? MaMayBayNavigation { get; set; }

    [ForeignKey("SanBayDen")]
    [InverseProperty("ChuyenBaySanBayDenNavigations")]
    public virtual SanBay SanBayDenNavigation { get; set; } = null!;

    [ForeignKey("SanBayDi")]
    [InverseProperty("ChuyenBaySanBayDiNavigations")]
    public virtual SanBay SanBayDiNavigation { get; set; } = null!;
}
