using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSSV31241026984_NguyenThanhDat.Models;

public class ChiTietHoaDon
{
    public int MaChiTietHoaDon { get; set; }

    public int MaHoaDon { get; set; }
    public HoaDon HoaDonObj { get; set; } = null!;

    public int MaMovie { get; set; }
    public Movie MovieObj { get; set; } = null!;

    [Required, StringLength(180)]
    public string TenPhim { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DonGia { get; set; }

    [Range(1, 99)]
    public int SoLuong { get; set; }
}
