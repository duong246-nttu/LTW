using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Chuyến tàu hỏa (bảng chuyen_tau)</summary>
[Table("chuyen_tau")]
public class ChuyenTau
{
    [Key]
    [Column("ma_chuyen_tau")]
    public int Ma { get; set; }

    [Column("mac_tau")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mac { get; set; } = null!;

    [Column("ten_tau")]
    [StringLength(100)]
    public string Ten { get; set; } = null!;

    [Column("phu_de")]
    [StringLength(150)]
    public string? PhuDe { get; set; }

    [Column("ga_di")]
    [StringLength(100)]
    public string GaDi { get; set; } = null!;

    [Column("ga_den")]
    [StringLength(100)]
    public string GaDen { get; set; } = null!;

    [Column("hanh_trinh")]
    [StringLength(300)]
    public string? HanhTrinh { get; set; }

    [Column("gio_khoi_hanh")]
    [Precision(0)]
    public DateTime GioDi { get; set; }

    [Column("gio_den")]
    [Precision(0)]
    public DateTime GioDen { get; set; }

    [Column("gia_ve", TypeName = "decimal(12, 2)")]
    public decimal GiaVe { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [Column("danh_gia", TypeName = "decimal(3, 1)")]
    public decimal? DanhGia { get; set; }

    [Column("so_danh_gia")]
    public int SoDanhGia { get; set; }

    [Column("tien_ich")]
    [StringLength(500)]
    public string? TienIch { get; set; }

    [Column("diem_noi_bat")]
    public string? DiemNoiBat { get; set; }

    [Column("gioi_thieu")]
    public string? GioiThieu { get; set; }

    [Column("dieu_hanh")]
    [StringLength(200)]
    public string? DieuHanh { get; set; }

    [Column("nhan_noi_bat")]
    [StringLength(30)]
    public string? Nhan { get; set; }

    [Column("trang_thai")]
    [StringLength(30)]
    public string TrangThai { get; set; } = "Đang mở bán";

    public virtual ICollection<GheTau> GheTaus { get; set; } = new List<GheTau>();

    // ---- Thuộc tính phụ (không lưu vào database) ----
    [NotMapped] public string Anh => HamChuyenHTML.Anh(HinhAnh);
    [NotMapped] public string[] DsTienIch => HamChuyenHTML.TachDau(TienIch, ',');
    [NotMapped] public string[] DsNoiBat => HamChuyenHTML.TachDau(DiemNoiBat, '|');
    [NotMapped] public string GiaText => HamChuyenHTML.Tien(GiaVe);
    [NotMapped] public string GaDiNgan => GaDi.Replace("Ga ", "");
    [NotMapped] public string GaDenNgan => GaDen.Replace("Ga ", "");
    [NotMapped] public string DanhGiaText => DanhGia.HasValue ? $"{DanhGia:0.0} ({SoDanhGia}) đánh giá" : "Chưa có đánh giá";
    [NotMapped] public string GioDiText => GioDi.ToString("HH:mm");
    [NotMapped] public string GioDenText => GioDen.ToString("HH:mm") + (GioDen.Date > GioDi.Date ? " (ngày hôm sau)" : "");
}
