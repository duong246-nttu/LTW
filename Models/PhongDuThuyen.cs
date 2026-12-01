using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("phong_du_thuyen")]
public partial class PhongDuThuyen
{
    [Key]
    [Column("ma_phong")]
    public int MaPhong { get; set; }

    [Column("ma_du_thuyen")]
    public int MaDuThuyen { get; set; }

    [Column("ten_phong")]
    [StringLength(150)]
    public string TenPhong { get; set; } = null!;

    [Column("dien_tich")]
    public int? DienTich { get; set; }

    [Column("so_nguoi_toi_da")]
    public int SoNguoiToiDa { get; set; }

    [Column("gia", TypeName = "decimal(12, 2)")]
    public decimal Gia { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [ForeignKey("MaDuThuyen")]
    [InverseProperty("PhongDuThuyens")]
    public virtual DuThuyen MaDuThuyenNavigation { get; set; } = null!;
}
