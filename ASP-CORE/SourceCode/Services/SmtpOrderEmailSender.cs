using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Options;

namespace MSSV31241026984_NguyenThanhDat.Services;

public sealed class SmtpOrderEmailSender(
    IOptions<SmtpOptions> options,
    ILogger<SmtpOrderEmailSender> logger) : IOrderEmailSender
{
    private readonly SmtpOptions _options = options.Value;

    public async Task<bool> SendOrderConfirmationAsync(
        string recipient,
        string orderNumber,
        string customerName,
        decimal total,
        CancellationToken cancellationToken = default)
    {
        if (!_options.IsConfigured)
        {
            logger.LogInformation("Order email skipped because SMTP settings are not configured.");
            return false;
        }

        var safeName = HtmlEncoder.Default.Encode(customerName);
        var safeOrder = HtmlEncoder.Default.Encode(orderNumber);
        var body = new StringBuilder()
            .Append("<p>Xin chào ").Append(safeName).AppendLine(",</p>")
            .Append("<p>Đơn hàng <strong>").Append(safeOrder).AppendLine("</strong> đã được tiếp nhận.</p>")
            .Append("<p>Tổng thanh toán: <strong>").Append(total.ToString("N0"))
            .AppendLine(" VND</strong>.</p>")
            .AppendLine("<p>Cảm ơn bạn đã chọn bộ sưu tập phim của chúng tôi.</p>")
            .ToString();

        using var message = new MailMessage(_options.From, recipient)
        {
            Subject = $"Xác nhận đơn hàng {orderNumber}",
            Body = body,
            IsBodyHtml = true,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            Credentials = new NetworkCredential(_options.User, _options.Password),
            EnableSsl = _options.EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        try
        {
            await client.SendMailAsync(message, cancellationToken);
            return true;
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Order {OrderNumber} was saved, but its confirmation email could not be sent.", orderNumber);
            return false;
        }
    }
}
