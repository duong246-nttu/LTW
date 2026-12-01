using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("may_bay")]
[Index("SoDangKy", Name = "UQ__may_bay__4B2B773EF82E48B4", IsUnique = true)]
public partial class MayBay
{
    [Key]
    [Column("ma_may_bay")]
    public int MaMayBay { get; set; }

    [Column("dong_may_bay")]
    [StringLength(50)]
    public string DongMayBay { get; set; } = null!;

    [Column("so_dang_ky")]
    [StringLength(20)]
    [Unicode(false)]
    public string? SoDangKy { get; set; }

    [Column("suc_chua")]
    public int SucChua { get; set; }

    [Column("hinh_anh")]
    [StringLength(255)]
    public string? HinhAnh { get; set; }

    [Column("ma_hang")]
    public int MaHang { get; set; }

    [InverseProperty("MaMayBayNavigation")]
    public virtual ICollection<ChuyenBay> ChuyenBays { get; set; } = new List<ChuyenBay>();

    [ForeignKey("MaHang")]
    [InverseProperty("MayBays")]
    public virtual HangHangKhong MaHangNavigation { get; set; } = null!;
}
