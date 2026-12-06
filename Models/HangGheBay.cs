using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LTW.Models;

[Table("hang_ghe_bay")]
public class HangGheBay
{
    [Key]
    [Column("ma_hang_ghe")]
    public int Ma { get; set; }

    [Column("ma_chuyen_bay")]
    public int MaChuyenBay { get; set; }

    [Column("ten_hang")]
    [StringLength(100)]
    public string Ten { get; set; } = null!;

    [Column("gia", TypeName = "decimal(12, 2)")]
    public decimal Gia { get; set; }

    [Column("mo_ta")]
    [StringLength(300)]
    public string? MoTa { get; set; }

    [ForeignKey("MaChuyenBay")]
    public virtual ChuyenBay ChuyenBay { get; set; } = null!;

    [NotMapped] public string GiaText => HamChuyenHTML.Tien(Gia);
}
