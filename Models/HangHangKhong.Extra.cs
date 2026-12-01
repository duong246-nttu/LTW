using System.ComponentModel.DataAnnotations.Schema;

namespace LTW.Models;

// Phần mở rộng (không đụng file scaffold) - không map vào database
public partial class HangHangKhong
{
    [NotMapped]
    public string Logo => DichVuHelper.Anh((MaIata ?? "").Trim() switch
    {
        "VN" => "/images/vnairline",
        "VJ" => "/images/vietjet",
        "QH" => "/images/bamboo",
        _    => "/images/logo"
    });
}
