using System.ComponentModel.DataAnnotations.Schema;

namespace LTW.Models;

// Hàm tiện ích dùng chung (không map vào database)
public static class DichVuHelper
{
    // Thư mục wwwroot, gán 1 lần trong Program.cs
    public static string? WebRoot { get; set; }

    // Chuẩn hóa đường dẫn ảnh lưu trong DB thành đường dẫn web hợp lệ (gốc là wwwroot).
    // Tự dò file thật: không cần ghi đuôi (.png/.jpg...), không phân biệt hoa/thường,
    // và nếu chỉ ghi tên file thì tìm trong thư mục /images.
    public static string Anh(string? path, string macDinh = "/images/logo.png")
    {
        if (string.IsNullOrWhiteSpace(path)) return Resolve(macDinh);
        var p = path.Trim().Replace('\\', '/');
        if (p.StartsWith("http", StringComparison.OrdinalIgnoreCase) || p.StartsWith("data:")) return p;
        if (p.StartsWith("~/")) p = p.Substring(1);
        var i = p.IndexOf("wwwroot/", StringComparison.OrdinalIgnoreCase);
        if (i >= 0) p = p.Substring(i + 7);
        if (!p.StartsWith("/")) p = "/" + p;
        return TimFile(p) ?? TimFile("/images/" + p.Substring(p.LastIndexOf('/') + 1)) ?? Resolve(macDinh);
    }

    private static string Resolve(string p) => TimFile(p) ?? p;

    private static string? TimFile(string p)
    {
        if (string.IsNullOrEmpty(WebRoot)) return p;          // chưa biết wwwroot -> giữ nguyên
        var full = Path.Combine(WebRoot, p.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full)) return p;
        var dir = Path.GetDirectoryName(full);
        if (dir == null || !Directory.Exists(dir)) return null;
        var ten = Path.GetFileNameWithoutExtension(full);
        var f = Directory.EnumerateFiles(dir).FirstOrDefault(x =>
            string.Equals(Path.GetFileNameWithoutExtension(x), ten, StringComparison.OrdinalIgnoreCase));
        return f == null ? null : p.Substring(0, p.LastIndexOf('/') + 1) + Path.GetFileName(f);
    }

    public static string[] TachDau(string? s, char sep)
        => (s ?? "").Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static string Tien(decimal v) => v.ToString("N0") + "đ";
}

public partial class ChuyenTau
{
    [NotMapped] public string HinhAnhHienThi => DichVuHelper.Anh(HinhAnh);
    [NotMapped] public string[] TienIchList => DichVuHelper.TachDau(TienIch, ',');
    [NotMapped] public string[] DiemNoiBatList => DichVuHelper.TachDau(DiemNoiBat, '|');
    [NotMapped] public string GiaVeText => DichVuHelper.Tien(GiaVe);
    [NotMapped] public string GaDiNgan => GaDi.Replace("Ga ", "");
    [NotMapped] public string GaDenNgan => GaDen.Replace("Ga ", "");
    [NotMapped] public string DanhGiaText => DanhGia.HasValue ? $"{DanhGia:0.0} ({SoDanhGia}) đánh giá" : "Chưa có đánh giá";
    [NotMapped] public string GioDiText => GioKhoiHanh.ToString("HH:mm");
    [NotMapped] public string GioDenText =>
        GioDen.ToString("HH:mm") + (GioDen.Date > GioKhoiHanh.Date ? " (ngày hôm sau)" : "");
}

public partial class LoaiChoTau
{
    [NotMapped] public string HinhAnhHienThi => DichVuHelper.Anh(HinhAnh);
    [NotMapped] public string GiaText => DichVuHelper.Tien(Gia);
}

public partial class DuThuyen
{
    [NotMapped] public string HinhAnhHienThi => DichVuHelper.Anh(HinhAnh);
    [NotMapped] public string[] TienIchList => DichVuHelper.TachDau(TienIch, ',');
    [NotMapped] public string[] DiemNoiBatList => DichVuHelper.TachDau(DiemNoiBat, '|');
    [NotMapped] public string GiaText => DichVuHelper.Tien(GiaTu);
    [NotMapped] public string DanhGiaText => DanhGia.HasValue ? $"{DanhGia:0.0} ({SoDanhGia}) đánh giá" : "Chưa có đánh giá";
    [NotMapped] public string MoTaNgan => $"Hạ thủy {NamHaThuy} - Tàu vỏ {VoTau} - {SoPhong} phòng";
}

public partial class PhongDuThuyen
{
    [NotMapped] public string HinhAnhHienThi => DichVuHelper.Anh(HinhAnh);
    [NotMapped] public string GiaText => DichVuHelper.Tien(Gia);
}
