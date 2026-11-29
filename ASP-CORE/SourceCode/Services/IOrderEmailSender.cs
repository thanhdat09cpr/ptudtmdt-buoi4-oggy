namespace MSSV31241026984_NguyenThanhDat.Services;

public interface IOrderEmailSender
{
    Task<bool> SendOrderConfirmationAsync(
        string recipient,
        string orderNumber,
        string customerName,
        decimal total,
        CancellationToken cancellationToken = default);
}
