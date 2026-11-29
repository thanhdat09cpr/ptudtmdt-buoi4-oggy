using System.ComponentModel.DataAnnotations;

namespace MSSV31241026984_NguyenThanhDat.ViewModels;

public sealed class CheckoutViewModel
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")]
    [StringLength(180)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Địa chỉ giao hàng")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(240, MinimumLength = 5)]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại chưa đúng định dạng.")]
    [StringLength(24)]
    public string Mobile { get; set; } = string.Empty;

    [Display(Name = "Ghi chú")]
    [StringLength(500)]
    public string? Note { get; set; }
}

public sealed class CheckoutCompletedViewModel
{
    public required string OrderNumber { get; init; }
    public required bool EmailConfigured { get; init; }
    public required bool EmailSent { get; init; }
}
