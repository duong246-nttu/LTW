using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Du thuyền (bảng du_thuyen)</summary>
[Table("du_thuyen")]
public class DuThuyen
{
    [Key]
    [Column("ma_du_thuyen")]
    public int Ma { get; set; }

    [Column("ten_du_thuyen")]
    [StringLength(150)]
    public string Ten { get; set; } = null!;

    [Column("dia_diem")]
    [StringLength(100)]
    public string DiaDiem { get; set; } = null!;

    [Column("nam_ha_thuy")]
    public int? NamHaThuy { get; set; }

    [Column("vo_tau")]
    [StringLength(50)]
    public string? VoTau { get; set; }

    [Column("so_phong")]
    public int SoPhong { get; set; }

    [Column("so_sao")]
    public int SoSao { get; set; }

    [Column("gia_tu", TypeName = "decimal(12, 2)")]
    public decimal GiaTu { get; set; }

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

    [Column("dia_chi_cang")]
    [StringLength(250)]
    public string? DiaChiCang { get; set; }

    [Column("hanh_trinh")]
    [StringLength(300)]
    public string? HanhTrinh { get; set; }

    [Column("dieu_hanh")]
    [StringLength(200)]
    public string? DieuHanh { get; set; }

    [Column("noi_bat")]
    public bool NoiBat { get; set; }

    [Column("trang_thai")]
    [StringLength(30)]
    public string TrangThai { get; set; } = "Đang mở bán";

    public virtual ICollection<PhongDuThuyen> PhongDuThuyens { get; set; } = new List<PhongDuThuyen>();

    // ---- Thuộc tính phụ (không lưu vào database) ----
    [NotMapped] public string Anh => HamChuyenHTML.Anh(HinhAnh);
    [NotMapped] public string[] DsTienIch => HamChuyenHTML.TachDau(TienIch, ',');
    [NotMapped] public string[] DsNoiBat => HamChuyenHTML.TachDau(DiemNoiBat, '|');
    [NotMapped] public string GiaText => HamChuyenHTML.Tien(GiaTu);
    [NotMapped] public string DanhGiaText => DanhGia.HasValue ? $"{DanhGia:0.0} ({SoDanhGia}) đánh giá" : "Chưa có đánh giá";
    [NotMapped] public string MoTaNgan => $"Hạ thủy {NamHaThuy} - Tàu vỏ {VoTau} - {SoPhong} phòng";
}
