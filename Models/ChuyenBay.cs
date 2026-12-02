using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Chuyến bay (bảng chuyen_bay)</summary>
[Table("chuyen_bay")]
[Index("MaDi", "MaDen", "GioDi", Name = "idx_chuyen_bay_hanh_trinh")]
public class ChuyenBay
{
    [Key]
    [Column("ma_chuyen_bay")]
    public int Ma { get; set; }

    [Column("so_hieu")]
    [StringLength(10)]
    [Unicode(false)]
    public string SoHieu { get; set; } = null!;

    [Column("ma_hang")]
    public int MaHang { get; set; }

    [Column("ma_may_bay")]
    public int? MaMayBay { get; set; }

    [Column("san_bay_di")]
    public int MaDi { get; set; }

    [Column("san_bay_den")]
    public int MaDen { get; set; }

    [Column("gio_khoi_hanh")]
    [Precision(0)]
    public DateTime GioDi { get; set; }

    [Column("gio_den")]
    [Precision(0)]
    public DateTime GioDen { get; set; }

    [Column("gia_ve", TypeName = "decimal(12, 2)")]
    public decimal? GiaVe { get; set; }

    [Column("trang_thai")]
    [StringLength(30)]
    public string TrangThai { get; set; } = null!;

    [ForeignKey("MaHang")]
    public virtual Hang Hang { get; set; } = null!;

    [ForeignKey("MaMayBay")]
    public virtual MayBay? MayBay { get; set; }

    [ForeignKey("MaDi")]
    [InverseProperty("ChuyenBayDis")]
    public virtual SanBay NoiDi { get; set; } = null!;

    [ForeignKey("MaDen")]
    [InverseProperty("ChuyenBayDens")]
    public virtual SanBay NoiDen { get; set; } = null!;

    // ---- Thuộc tính phụ (không lưu vào database) ----
    [NotMapped] public TimeSpan ThoiGianBay => GioDen - GioDi;
    [NotMapped] public string ThoiLuongText => $"{(int)ThoiGianBay.TotalHours}h {ThoiGianBay.Minutes:00}m";
    [NotMapped] public string GiaText => GiaVe.HasValue ? GiaVe.Value.ToString("N0") + "đ" : "Liên hệ";

    /// <summary>Ảnh máy bay nếu có, không thì logo hãng</summary>
    [NotMapped] public string Anh => HamChuyenHTML.Anh(MayBay?.HinhAnh, Hang?.Logo ?? "/images/logo.png");
}
