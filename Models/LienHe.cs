using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

// Tin nhắn khách gửi từ trang Liên hệ (bảng lien_he).
[Table("lien_he")]
public class LienHe
{
    [Key]
    [Column("ma_lien_he")]
    public int Ma { get; set; }

    [Column("ho_ten")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    public string HoTen { get; set; } = "";

    [Column("email")]
    [StringLength(150, ErrorMessage = "Email tối đa 150 ký tự")]
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = "";

    [Column("so_dien_thoai")]
    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự")]
    [Unicode(false)]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [RegularExpression(@"^[0-9+ .-]{8,20}$", ErrorMessage = "Số điện thoại không hợp lệ")]
    public string SoDienThoai { get; set; } = "";

    [Column("chu_de")]
    [StringLength(200, ErrorMessage = "Chủ đề tối đa 200 ký tự")]
    [Required(ErrorMessage = "Vui lòng nhập chủ đề")]
    public string ChuDe { get; set; } = "";

    [Column("noi_dung")]
    [StringLength(2000, ErrorMessage = "Nội dung tối đa 2000 ký tự")]
    [Required(ErrorMessage = "Vui lòng nhập nội dung")]
    public string NoiDung { get; set; } = "";

    [Column("ngay_gui")]
    public DateTime NgayGui { get; set; } = DateTime.Now;

    [Column("trang_thai")]
    [StringLength(20)]
    public string TrangThai { get; set; } = "Chưa xử lý";

    [NotMapped] public bool DaXuLy => TrangThai == "Đã xử lý";
}
