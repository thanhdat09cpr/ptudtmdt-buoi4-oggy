using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MSSV31241026984_NguyenThanhDat.Data;
using MSSV31241026984_NguyenThanhDat.Extensions;
using MSSV31241026984_NguyenThanhDat.Models;
using MSSV31241026984_NguyenThanhDat.Services;
using MSSV31241026984_NguyenThanhDat.ViewModels;

namespace MSSV31241026984_NguyenThanhDat.Controllers;

public class CheckoutController(
    ApplicationDbContext context,
    IOrderEmailSender emailSender,
    IOptions<SmtpOptions> smtpOptions,
    ILogger<CheckoutController> logger) : Controller
{
    public async Task<IActionResult> Index()
    {
        var cart = await BuildCartAsync();
        if (cart.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Giỏ hàng đang trống. Hãy thêm phim trước khi thanh toán.";
            return RedirectToAction("Index", "Cart");
        }

        ViewData["Cart"] = cart;
        return View(new CheckoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel input)
    {
        var cart = await BuildCartAsync();
        if (cart.Items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Giỏ hàng đang trống. Hãy thêm phim trước khi thanh toán.");
        }

        ViewData["Cart"] = cart;
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var movieIds = cart.Items.Select(item => item.MovieID).ToArray();
        var movies = await context.Movies.AsNoTracking()
            .Where(movie => movieIds.Contains(movie.ID))
            .ToDictionaryAsync(movie => movie.ID);

        if (movies.Count != cart.Items.Count)
        {
            ModelState.AddModelError(string.Empty, "Một số phim trong giỏ hàng không còn khả dụng. Hãy kiểm tra lại giỏ hàng.");
            ViewData["Cart"] = await BuildCartAsync();
            return View(input);
        }

        var orderNumber = $"MD{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid():N}"[..19].ToUpperInvariant();
        var order = new HoaDon
        {
            MaDonHang = orderNumber,
            NgayLap = DateTime.UtcNow,
            TongTien = cart.Items.Sum(item => movies[item.MovieID].Price * item.Quantity),
            ChiTietHoaDons = cart.Items.Select(item => new ChiTietHoaDon
            {
                MaMovie = item.MovieID,
                TenPhim = movies[item.MovieID].Title,
                DonGia = movies[item.MovieID].Price,
                SoLuong = item.Quantity
            }).ToList(),
            ShippingDetail = new ShippingDetail
            {
                Name = input.Name.Trim(),
                Email = input.Email.Trim(),
                Address = input.Address.Trim(),
                Mobile = input.Mobile.Trim(),
                Note = input.Note?.Trim()
            }
        };

        context.HoaDons.Add(order);
        await context.SaveChangesAsync();

        HttpContext.Session.SetCart([]);
        var emailConfigured = smtpOptions.Value.IsConfigured;
        var emailSent = false;
        if (emailConfigured)
        {
            emailSent = await emailSender.SendOrderConfirmationAsync(
                input.Email.Trim(), orderNumber, input.Name.Trim(), order.TongTien,
                HttpContext.RequestAborted);
        }
        else
        {
            logger.LogInformation("Order {OrderNumber} was saved. SMTP confirmation email is not configured.", orderNumber);
        }

        return View("Completed", new CheckoutCompletedViewModel
        {
            OrderNumber = orderNumber,
            EmailConfigured = emailConfigured,
            EmailSent = emailSent
        });
    }

    private async Task<CartViewModel> BuildCartAsync()
    {
        var sessionItems = HttpContext.Session.GetCart()
            .Where(item => item.MovieID > 0 && item.Quantity > 0)
            .GroupBy(item => item.MovieID)
            .Select(group => new CartSessionItem
            {
                MovieID = group.Key,
                Quantity = Math.Clamp(group.Sum(item => item.Quantity), 1, 99)
            })
            .ToList();

        var ids = sessionItems.Select(item => item.MovieID).ToArray();
        var movies = await context.Movies.AsNoTracking()
            .Where(movie => ids.Contains(movie.ID))
            .ToDictionaryAsync(movie => movie.ID);
        var lines = sessionItems
            .Where(item => movies.ContainsKey(item.MovieID))
            .Select(item => new CartLineViewModel
            {
                MovieID = item.MovieID,
                Title = movies[item.MovieID].Title,
                PicturePath = movies[item.MovieID].PicturePath,
                UnitPrice = movies[item.MovieID].Price,
                Quantity = item.Quantity
            })
            .ToList();

        return new CartViewModel
        {
            Items = lines,
            Total = lines.Sum(item => item.LineTotal)
        };
    }
}
