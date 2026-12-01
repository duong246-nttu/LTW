using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("hang_hang_khong")]
[Index("MaIata", Name = "UQ__hang_han__76AEBF7F0CED2453", IsUnique = true)]
public partial class HangHangKhong
{
    [Key]
    [Column("ma_hang")]
    public int MaHang { get; set; }

    [Column("ma_iata")]
    [StringLength(2)]
    [Unicode(false)]
    public string MaIata { get; set; } = null!;

    [Column("ten_hang")]
    [StringLength(100)]
    public string TenHang { get; set; } = null!;

    [Column("quoc_gia")]
    [StringLength(50)]
    public string? QuocGia { get; set; }

    [InverseProperty("MaHangNavigation")]
    public virtual ICollection<ChuyenBay> ChuyenBays { get; set; } = new List<ChuyenBay>();

    [InverseProperty("MaHangNavigation")]
    public virtual ICollection<MayBay> MayBays { get; set; } = new List<MayBay>();
}
