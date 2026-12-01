using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

[Table("san_bay")]
[Index("MaIata", Name = "UQ__san_bay__76AEBF7F2CA29289", IsUnique = true)]
public partial class SanBay
{
    [Key]
    [Column("ma_san_bay")]
    public int MaSanBay { get; set; }

    [Column("ma_iata")]
    [StringLength(3)]
    [Unicode(false)]
    public string MaIata { get; set; } = null!;

    [Column("ten_san_bay")]
    [StringLength(150)]
    public string TenSanBay { get; set; } = null!;

    [Column("thanh_pho")]
    [StringLength(100)]
    public string ThanhPho { get; set; } = null!;

    [Column("quoc_gia")]
    [StringLength(50)]
    public string QuocGia { get; set; } = null!;

    [InverseProperty("SanBayDenNavigation")]
    public virtual ICollection<ChuyenBay> ChuyenBaySanBayDenNavigations { get; set; } = new List<ChuyenBay>();

    [InverseProperty("SanBayDiNavigation")]
    public virtual ICollection<ChuyenBay> ChuyenBaySanBayDiNavigations { get; set; } = new List<ChuyenBay>();
}
