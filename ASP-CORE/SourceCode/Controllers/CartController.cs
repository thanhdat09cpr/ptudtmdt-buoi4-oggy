using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSSV31241026984_NguyenThanhDat.Data;
using MSSV31241026984_NguyenThanhDat.Extensions;
using MSSV31241026984_NguyenThanhDat.Models;
using MSSV31241026984_NguyenThanhDat.ViewModels;

namespace MSSV31241026984_NguyenThanhDat.Controllers;

public class CartController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await BuildCartAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id, int quantity = 1)
    {
        var movie = await context.Movies.AsNoTracking().FirstOrDefaultAsync(item => item.ID == id);
        if (movie is null)
        {
            TempData["ErrorMessage"] = "Phim không còn trong cửa hàng.";
            return RedirectToAction("Index", "Movies");
        }

        var cart = HttpContext.Session.GetCart();
        var line = cart.FirstOrDefault(item => item.MovieID == id);
        if (line is null)
        {
            cart.Add(new CartSessionItem { MovieID = id, Quantity = Math.Clamp(quantity, 1, 99) });
        }
        else
        {
            line.Quantity = Math.Clamp(line.Quantity + Math.Clamp(quantity, 1, 99), 1, 99);
        }

        HttpContext.Session.SetCart(cart);
        TempData["FlashMessage"] = $"Đã thêm {movie.Title} vào giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int id, int quantity)
    {
        var cart = HttpContext.Session.GetCart();
        var line = cart.FirstOrDefault(item => item.MovieID == id);
        if (line is not null)
        {
            if (quantity <= 0)
            {
                cart.Remove(line);
            }
            else
            {
                line.Quantity = Math.Clamp(quantity, 1, 99);
            }
        }

        HttpContext.Session.SetCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var cart = HttpContext.Session.GetCart();
        cart.RemoveAll(item => item.MovieID == id);
        HttpContext.Session.SetCart(cart);
        TempData["FlashMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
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

        if (sessionItems.Count == 0)
        {
            HttpContext.Session.SetCart([]);
            return new CartViewModel();
        }

        var ids = sessionItems.Select(item => item.MovieID).ToArray();
        var movies = await context.Movies.AsNoTracking()
            .Where(movie => ids.Contains(movie.ID))
            .ToDictionaryAsync(movie => movie.ID);
        var availableItems = sessionItems.Where(item => movies.ContainsKey(item.MovieID)).ToList();
        HttpContext.Session.SetCart(availableItems);

        var lines = availableItems.Select(item =>
        {
            var movie = movies[item.MovieID];
            return new CartLineViewModel
            {
                MovieID = movie.ID,
                Title = movie.Title,
                PicturePath = movie.PicturePath,
                UnitPrice = movie.Price,
                Quantity = item.Quantity
            };
        }).ToList();

        return new CartViewModel
        {
            Items = lines,
            Total = lines.Sum(item => item.LineTotal)
        };
    }
}
