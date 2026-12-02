using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Phòng (cabin) trên du thuyền (bảng phong_du_thuyen)</summary>
[Table("phong_du_thuyen")]
public class PhongDuThuyen
{
    [Key]
    [Column("ma_phong")]
    public int Ma { get; set; }

    [Column("ma_du_thuyen")]
    public int MaDuThuyen { get; set; }

    [Column("ten_phong")]
    [StringLength(150)]
    public string Ten { get; set; } = null!;

    [Column("dien_tich")]
    public int? DienTich { get; set; }

    [Column("so_nguoi_toi_da")]
    public int SoNguoi { get; set; }

    [Column("gia", TypeName = "decimal(12, 2)")]
    public decimal Gia { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [ForeignKey("MaDuThuyen")]
    public virtual DuThuyen DuThuyen { get; set; } = null!;

    [NotMapped] public string Anh => HamChuyenHTML.Anh(HinhAnh);
    [NotMapped] public string GiaText => HamChuyenHTML.Tien(Gia);
}
