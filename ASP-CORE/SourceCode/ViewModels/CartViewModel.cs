namespace MSSV31241026984_NguyenThanhDat.ViewModels;

public sealed class CartViewModel
{
    public IReadOnlyList<CartLineViewModel> Items { get; init; } = [];
    public decimal Total { get; init; }
    public int ItemCount => Items.Sum(item => item.Quantity);
}

public sealed class CartLineViewModel
{
    public required int MovieID { get; init; }
    public required string Title { get; init; }
    public required string PicturePath { get; init; }
    public required decimal UnitPrice { get; init; }
    public required int Quantity { get; init; }
    public decimal LineTotal => UnitPrice * Quantity;
}
