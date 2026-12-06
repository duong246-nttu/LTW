using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("san_bay")]
[Index("Iata", Name = "UQ__san_bay__76AEBF7F2CA29289", IsUnique = true)]
public class SanBay
{
    [Key]
    [Column("ma_san_bay")]
    public int Ma { get; set; }

    [Column("ma_iata")]
    [StringLength(3)]
    [Unicode(false)]
    public string Iata { get; set; } = null!;

    [Column("ten_san_bay")]
    [StringLength(150)]
    public string Ten { get; set; } = null!;

    [Column("thanh_pho")]
    [StringLength(100)]
    public string ThanhPho { get; set; } = null!;

    [Column("quoc_gia")]
    [StringLength(50)]
    public string QuocGia { get; set; } = null!;

    [InverseProperty("NoiDi")]
    public virtual ICollection<ChuyenBay> ChuyenBayDis { get; set; } = new List<ChuyenBay>();

    [InverseProperty("NoiDen")]
    public virtual ICollection<ChuyenBay> ChuyenBayDens { get; set; } = new List<ChuyenBay>();
}
