using System.ComponentModel.DataAnnotations.Schema;

namespace LTW.Models;

// Phần mở rộng (không đụng file scaffold) - không map vào database
public partial class ChuyenBay
{
    [NotMapped]
    public TimeSpan ThoiGianBay => GioDen - GioKhoiHanh;

    [NotMapped]
    public string ThoiLuongText => $"{(int)ThoiGianBay.TotalHours}h {ThoiGianBay.Minutes:00}m";

    [NotMapped]
    public string GiaVeText => GiaVe.HasValue ? GiaVe.Value.ToString("N0") + "đ" : "Liên hệ";

    // Ảnh máy bay nếu có, không thì logo hãng
    [NotMapped]
    public string HinhAnhHienThi
        => DichVuHelper.Anh(MaMayBayNavigation?.HinhAnh, MaHangNavigation?.Logo ?? "/images/logo.png");
}
