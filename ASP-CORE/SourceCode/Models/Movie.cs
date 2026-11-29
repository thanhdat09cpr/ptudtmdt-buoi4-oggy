using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MSSV31241026984_NguyenThanhDat.Validation;

namespace MSSV31241026984_NguyenThanhDat.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tên phim")]
    [Required(ErrorMessage = "Vui lòng nhập tên phim.")]
    [StringLength(180, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Tóm tắt")]
    [Required(ErrorMessage = "Vui lòng nhập phần tóm tắt.")]
    [StringLength(1200, MinimumLength = 10)]
    public string Summary { get; set; } = string.Empty;

    [Display(Name = "Ngày phát hành")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [ValidReleaseDate]
    public DateTime ReleaseDate { get; set; } = DateTime.Today;

    [Display(Name = "Thể loại")]
    [Required(ErrorMessage = "Vui lòng chọn thể loại.")]
    public int? GenreID { get; set; }

    public Genre? GenreObj { get; set; }

    [Display(Name = "Giá (VND)")]
    [Range(typeof(decimal), "5000", "10000000", ErrorMessage = "Giá phải từ 5.000 đến 10.000.000 VND.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng")]
    [Range(1, 5, ErrorMessage = "Xếp hạng phải từ 1 đến 5 sao.")]
    public int Rated { get; set; } = 4;

    [StringLength(500)]
    public string PicturePath { get; set; } = "/images/poster-placeholder.svg";

    [NotMapped]
    [Display(Name = "Ảnh bìa")]
    public IFormFile? PictureUpload { get; set; }
}
