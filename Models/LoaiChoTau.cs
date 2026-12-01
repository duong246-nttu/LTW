using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("loai_cho_tau")]
public partial class LoaiChoTau
{
    [Key]
    [Column("ma_loai_cho")]
    public int MaLoaiCho { get; set; }

    [Column("ma_chuyen_tau")]
    public int MaChuyenTau { get; set; }

    [Column("ten_loai_cho")]
    [StringLength(150)]
    public string TenLoaiCho { get; set; } = null!;

    [Column("gia", TypeName = "decimal(12, 2)")]
    public decimal Gia { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [Column("icon_1")]
    [StringLength(40)]
    [Unicode(false)]
    public string? Icon1 { get; set; }

    [Column("tinh_nang_1")]
    [StringLength(100)]
    public string? TinhNang1 { get; set; }

    [Column("icon_2")]
    [StringLength(40)]
    [Unicode(false)]
    public string? Icon2 { get; set; }

    [Column("tinh_nang_2")]
    [StringLength(100)]
    public string? TinhNang2 { get; set; }

    [ForeignKey("MaChuyenTau")]
    [InverseProperty("LoaiChoTaus")]
    public virtual ChuyenTau MaChuyenTauNavigation { get; set; } = null!;
}
