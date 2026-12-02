using System.ComponentModel.DataAnnotations;

namespace LTW.Models;

/// <summary>Dữ liệu trang nhập thông tin đặt vé</summary>
public class ThongTinDatVeVM
{
    public string Loai { get; set; } = "";
    public int MaDichVu { get; set; }

    [Range(1, 9, ErrorMessage = "Số lượng từ 1 đến 9")]
    public int SoLuong { get; set; } = 1;

    [Required(ErrorMessage = "Vui lòng nhập họ tên người đặt")]
    [StringLength(100)]
    public string HoTen { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^(0|\+84)\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    public string SoDienThoai { get; set; } = "";

    /// <summary>Thông tin từng hành khách / khách</summary>
    public List<KhachVM> HanhKhach { get; set; } = new();

    [StringLength(500)]
    public string? GhiChu { get; set; }

    // Thông tin dịch vụ để hiển thị (không do người dùng nhập)
    public string TenDichVu { get; set; } = "";
    public string? HanhTrinh { get; set; }
    public DateTime? ThoiGian { get; set; }
    public decimal DonGia { get; set; }
    public string? Anh { get; set; }

    /// <summary>Hạng ghế đã chọn (chỉ với vé máy bay có hạng ghế)</summary>
    public int? MaHangGhe { get; set; }
    public List<HangGheBay> HangGhes { get; set; } = new();
}

public class KhachVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    [StringLength(100)]
    public string HoTen { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập CCCD / Hộ chiếu")]
    [RegularExpression(@"^[A-Za-z0-9]{8,20}$", ErrorMessage = "CCCD / Hộ chiếu không hợp lệ (8–20 ký tự, chỉ chữ và số)")]
    public string Cccd { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^(0|\+84)\d{9,10}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    public string SoDienThoai { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập năm sinh")]
    [Range(1900, 2026, ErrorMessage = "Năm sinh không hợp lệ")]
    public int? NamSinh { get; set; }
}
