using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LTW.Models;

public class TrangChuVM
{
    public List<ChuyenBay> ChuyenBays { get; set; } = new();
    public List<ChuyenTau> ChuyenTaus { get; set; } = new();
    public List<DuThuyen> DuThuyens { get; set; } = new();
}
