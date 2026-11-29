using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSSV31241026984_NguyenThanhDat.Models;

public class HoaDon
{
    public int MaHoaDon { get; set; }

    [Required, StringLength(24)]
    public string MaDonHang { get; set; } = string.Empty;

    public DateTime NgayLap { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }

    public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    public ShippingDetail ShippingDetail { get; set; } = null!;
}
