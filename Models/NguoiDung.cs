using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Tài khoản người dùng (bảng nguoi_dung)</summary>
[Table("nguoi_dung")]
[Index("Email", Name = "UQ_nguoi_dung_email", IsUnique = true)]
public class NguoiDung
{
    [Key]
    [Column("ma_nguoi_dung")]
    public int Ma { get; set; }

    [Column("ho_ten")]
    [StringLength(100)]
    public string HoTen { get; set; } = null!;

    [Column("email")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Column("so_dien_thoai")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SoDienThoai { get; set; }

    [Column("mat_khau")]
    [StringLength(255)]
    [Unicode(false)]
    public string MatKhau { get; set; } = null!;

    [Column("vai_tro")]
    [StringLength(20)]
    [Unicode(false)]
    public string VaiTro { get; set; } = "User";

    [Column("ngay_tao")]
    public DateTime NgayTao { get; set; } = DateTime.Now;
}
