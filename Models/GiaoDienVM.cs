namespace LTW.Models;

// ════════════════════════════════════════════════════════════════════════
//  Dữ liệu nhỏ cho các partial view dùng chung (Views/Shared/_*.cshtml)
// ════════════════════════════════════════════════════════════════════════

// Một lựa chọn: giá trị gửi lên server + chữ hiển thị.
public record LuaChon(string GiaTri, string Nhan);

// _TuyChonChuyen: 2 nút radio + 1 ô tick ở đầu form tìm kiếm.
public record TuyChonVM(string Radio1, string Radio2, string OTick);

// _SoKhach: hàng nhập số khách + nút tìm.
public record SoKhachVM(int NguoiLon, string NutTim);

// _DauKetQua: dòng "Tìm thấy ..." + ô sắp xếp.
public record DauKetQuaVM(string TieuDe, string SapXep, List<LuaChon> CachSapXep);

// _NhomLoc: một nhóm checkbox trong cột lọc.
public record NhomLocVM(string TieuDe, string TenO, IEnumerable<LuaChon> DanhSach, IEnumerable<string> DaChon);

// _ThanhDatVe: thanh tổng tiền + nút đặt ở trang chi tiết.
public record ThanhDatVeVM(string NutPhu, string Loai, int Ma);

// _GiaPhong: giá + nút tăng/giảm số lượng của một hạng vé / phòng.
public record GiaPhongVM(string Gia, string DonVi);
