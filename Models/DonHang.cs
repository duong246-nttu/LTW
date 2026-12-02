using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Đơn đặt vé / dịch vụ (bảng don_hang)</summary>
[Table("don_hang")]
[Index("MaDon", Name = "UQ_don_hang_ma_don", IsUnique = true)]
public class DonHang
{
    [Key]
    [Column("ma_don_hang")]
    public int Ma { get; set; }

    /// <summary>Mã hiển thị cho khách, ví dụ 6TT-892461</summary>
    [Column("ma_don")]
    [StringLength(20)]
    [Unicode(false)]
    public string MaDon { get; set; } = null!;

    [Column("ma_nguoi_dung")]
    public int MaNguoiDung { get; set; }

    /// <summary>bay / tau / thuyen</summary>
    [Column("loai")]
    [StringLength(10)]
    [Unicode(false)]
    public string Loai { get; set; } = null!;

    [Column("ma_dich_vu")]
    public int MaDichVu { get; set; }

    [Column("ten_dich_vu")]
    [StringLength(200)]
    public string TenDichVu { get; set; } = null!;

    [Column("hanh_trinh")]
    [StringLength(200)]
    public string? HanhTrinh { get; set; }

    [Column("thoi_gian")]
    public DateTime? ThoiGian { get; set; }

    [Column("so_luong")]
    public int SoLuong { get; set; }

    [Column("don_gia", TypeName = "decimal(12, 2)")]
    public decimal DonGia { get; set; }

    [Column("tong_tien", TypeName = "decimal(14, 2)")]
    public decimal TongTien { get; set; }

    [Column("ho_ten")]
    [StringLength(100)]
    public string HoTen { get; set; } = null!;

    [Column("email")]
    [StringLength(150)]
    public string Email { get; set; } = null!;

    [Column("so_dien_thoai")]
    [StringLength(20)]
    [Unicode(false)]
    public string SoDienThoai { get; set; } = null!;

    [Column("ghi_chu")]
    [StringLength(500)]
    public string? GhiChu { get; set; }

    /// <summary>QR / Tại quầy (để trống khi chưa chọn)</summary>
    [Column("phuong_thuc")]
    [StringLength(20)]
    public string? PhuongThuc { get; set; }

    [Column("trang_thai")]
    [StringLength(30)]
    public string TrangThai { get; set; } = "Chờ thanh toán";

    [Column("ngay_dat")]
    public DateTime NgayDat { get; set; } = DateTime.Now;

    public virtual ICollection<KhachDi> Khachs { get; set; } = new List<KhachDi>();

    [NotMapped] public string LoaiText => Loai switch { "bay" => "Vé máy bay", "tau" => "Vé tàu hỏa", "thuyen" => "Du thuyền", _ => Loai };
    [NotMapped] public string TongText => HamChuyenHTML.Tien(TongTien);
    [NotMapped] public string DonGiaText => HamChuyenHTML.Tien(DonGia);
}
