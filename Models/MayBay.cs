using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

/// <summary>Máy bay (bảng may_bay)</summary>
[Table("may_bay")]
[Index("SoDK", Name = "UQ__may_bay__4B2B773EF82E48B4", IsUnique = true)]
public class MayBay
{
    [Key]
    [Column("ma_may_bay")]
    public int Ma { get; set; }

    [Column("dong_may_bay")]
    [StringLength(50)]
    public string Dong { get; set; } = null!;

    [Column("so_dang_ky")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SoDK { get; set; }

    [Column("suc_chua")]
    public int SucChua { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [Column("ma_hang")]
    public int MaHang { get; set; }

    [ForeignKey("MaHang")]
    public virtual Hang Hang { get; set; } = null!;

    public virtual ICollection<ChuyenBay> ChuyenBays { get; set; } = new List<ChuyenBay>();
}
