using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSSV31241026984_NguyenThanhDat.Data;
using MSSV31241026984_NguyenThanhDat.Models;

namespace MSSV31241026984_NguyenThanhDat.Controllers;

public class GenresController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var genres = await context.Genres.AsNoTracking()
            .Include(genre => genre.Movies)
            .OrderBy(genre => genre.Name)
            .ToListAsync();
        return View(genres);
    }

    [Authorize]
    public IActionResult Create() => View(new Genre());

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Genre genre)
    {
        var normalizedName = genre.Name?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(normalizedName) && await context.Genres.AnyAsync(item => item.Name == normalizedName))
        {
            ModelState.AddModelError(nameof(genre.Name), "Tên thể loại này đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(genre);
        }

        genre.Name = normalizedName;
        context.Genres.Add(genre);
        await context.SaveChangesAsync();
        TempData["FlashMessage"] = "Đã thêm thể loại.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var genre = await context.Genres.FindAsync(id);
        return genre is null ? NotFound() : View(genre);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Genre input)
    {
        if (id != input.ID)
        {
            return NotFound();
        }

        var genre = await context.Genres.FindAsync(id);
        if (genre is null)
        {
            return NotFound();
        }

        var normalizedName = input.Name?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(normalizedName) && await context.Genres.AnyAsync(item => item.ID != id && item.Name == normalizedName))
        {
            ModelState.AddModelError(nameof(input.Name), "Tên thể loại này đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        genre.Name = normalizedName;
        genre.Description = input.Description?.Trim();
        await context.SaveChangesAsync();
        TempData["FlashMessage"] = "Đã cập nhật thể loại.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var genre = await context.Genres.AsNoTracking()
            .Include(item => item.Movies)
            .FirstOrDefaultAsync(item => item.ID == id);
        return genre is null ? NotFound() : View(genre);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var genre = await context.Genres.Include(item => item.Movies)
            .FirstOrDefaultAsync(item => item.ID == id);
        if (genre is null)
        {
            return NotFound();
        }

        if (genre.Movies.Count > 0)
        {
            TempData["ErrorMessage"] = "Thể loại đang có phim. Hãy chuyển hoặc xóa phim trước.";
            return RedirectToAction(nameof(Index));
        }

        context.Genres.Remove(genre);
        await context.SaveChangesAsync();
        TempData["FlashMessage"] = "Đã xóa thể loại.";
        return RedirectToAction(nameof(Index));
    }
}
