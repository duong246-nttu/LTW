using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Hành khách / khách đi cùng trong một đơn (bảng hanh_khach)</summary>
[Table("hanh_khach")]
public class KhachDi
{
    [Key]
    [Column("ma_hanh_khach")]
    public int Ma { get; set; }

    [Column("ma_don_hang")]
    public int MaDonHang { get; set; }

    [Column("ho_ten")]
    [StringLength(100)]
    public string HoTen { get; set; } = null!;

    [Column("cccd")]
    [StringLength(20)]
    [Unicode(false)]
    public string Cccd { get; set; } = null!;

    [Column("so_dien_thoai")]
    [StringLength(20)]
    [Unicode(false)]
    public string SoDienThoai { get; set; } = null!;

    [Column("nam_sinh")]
    public int NamSinh { get; set; }

    [ForeignKey("MaDonHang")]
    public virtual DonHang DonHang { get; set; } = null!;
}
