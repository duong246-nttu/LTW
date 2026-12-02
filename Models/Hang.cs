using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Hãng hàng không (bảng hang_hang_khong)</summary>
[Table("hang_hang_khong")]
[Index("Iata", Name = "UQ__hang_han__76AEBF7F0CED2453", IsUnique = true)]
public class Hang
{
    [Key]
    [Column("ma_hang")]
    public int Ma { get; set; }

    [Column("ma_iata")]
    [StringLength(2)]
    [Unicode(false)]
    public string Iata { get; set; } = null!;

    [Column("ten_hang")]
    [StringLength(100)]
    public string Ten { get; set; } = null!;

    [Column("quoc_gia")]
    [StringLength(50)]
    public string? QuocGia { get; set; }

    public virtual ICollection<ChuyenBay> ChuyenBays { get; set; } = new List<ChuyenBay>();

    public virtual ICollection<MayBay> MayBays { get; set; } = new List<MayBay>();

    /// <summary>Logo hãng theo mã IATA (tự dò file trong wwwroot/images)</summary>
    [NotMapped]
    public string Logo => HamChuyenHTML.Anh((Iata ?? "").Trim() switch
    {
        "VN" => "/images/vnairline",
        "VJ" => "/images/vietjet",
        "QH" => "/images/bamboo",
        _    => "/images/logo"
    });
}
