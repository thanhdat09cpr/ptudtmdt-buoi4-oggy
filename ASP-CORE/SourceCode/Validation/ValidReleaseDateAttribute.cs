using System.ComponentModel.DataAnnotations;

namespace MSSV31241026984_NguyenThanhDat.Validation;

/// <summary>Checks dates from today onward without comparing midnight input to the current time.</summary>
public sealed class ValidReleaseDateAttribute : ValidationAttribute
{
    public ValidReleaseDateAttribute()
    {
        ErrorMessage = "Ngày phát hành phải từ hôm nay trở đi.";
    }

    public override bool IsValid(object? value)
    {
        if (value is not DateTime releaseDate)
        {
            return false;
        }

        return releaseDate.Date >= DateTime.Today;
    }
}
