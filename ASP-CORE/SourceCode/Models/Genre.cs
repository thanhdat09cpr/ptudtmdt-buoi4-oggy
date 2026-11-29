using System.ComponentModel.DataAnnotations;

namespace MSSV31241026984_NguyenThanhDat.Models;

public class Genre
{
    public int ID { get; set; }

    [Display(Name = "Tên thể loại")]
    [Required(ErrorMessage = "Vui lòng nhập tên thể loại.")]
    [StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Mô tả")]
    [StringLength(240)]
    public string? Description { get; set; }

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
