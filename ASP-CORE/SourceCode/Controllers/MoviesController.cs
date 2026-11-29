using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MSSV31241026984_NguyenThanhDat.Data;
using MSSV31241026984_NguyenThanhDat.Models;
using MSSV31241026984_NguyenThanhDat.ViewModels;

namespace MSSV31241026984_NguyenThanhDat.Controllers;

public class MoviesController(
    ApplicationDbContext context,
    IWebHostEnvironment environment,
    ILogger<MoviesController> logger) : Controller
{
    private const string DefaultPoster = "/images/poster-placeholder.svg";
    private const long MaxPosterBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    public async Task<IActionResult> Index(string? search, int? genreId)
    {
        var query = context.Movies.AsNoTracking().Include(movie => movie.GenreObj).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(movie => movie.Title.Contains(term) || movie.Summary.Contains(term));
        }

        if (genreId is not null)
        {
            query = query.Where(movie => movie.GenreID == genreId);
        }

        var movies = await query.OrderBy(movie => movie.Title).ToListAsync();
        var model = new MovieCatalogViewModel
        {
            Movies = movies.Select(movie => new MovieCardViewModel
            {
                ID = movie.ID,
                Title = movie.Title,
                Summary = movie.Summary,
                PicturePath = movie.PicturePath,
                GenreName = movie.GenreObj?.Name ?? "Chưa phân loại",
                Year = movie.ReleaseDate.Year,
                Price = movie.Price,
                Rated = movie.Rated
            }).ToList(),
            Genres = await context.Genres.AsNoTracking()
                .OrderBy(genre => genre.Name)
                .Select(genre => new GenreFilterViewModel { ID = genre.ID, Name = genre.Name })
                .ToListAsync(),
            SelectedGenreId = genreId,
            Search = search
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await context.Movies.AsNoTracking()
            .Include(item => item.GenreObj)
            .FirstOrDefaultAsync(item => item.ID == id);

        return movie is null ? NotFound() : View(movie);
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await SetGenresAsync();
        return View(new Movie { ReleaseDate = DateTime.Today, PicturePath = DefaultPoster });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        await ValidateMovieAsync(movie);
        var hasUpload = HasUpload(movie.PictureUpload);
        if (hasUpload && !IsValidImageUpload(movie.PictureUpload!))
        {
            ModelState.AddModelError(nameof(movie.PictureUpload), "Chỉ nhận ảnh JPG, PNG hoặc WEBP, tối đa 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            await SetGenresAsync(movie.GenreID);
            return View(movie);
        }

        var uploadedPath = hasUpload ? await SaveImageAsync(movie.PictureUpload!) : null;
        movie.PicturePath = uploadedPath ?? DefaultPoster;
        context.Movies.Add(movie);
        try
        {
            await context.SaveChangesAsync();
        }
        catch
        {
            DeleteUploadedImage(uploadedPath);
            throw;
        }

        TempData["FlashMessage"] = $"Đã thêm phim {movie.Title}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await context.Movies.AsNoTracking().FirstOrDefaultAsync(item => item.ID == id);
        if (movie is null)
        {
            return NotFound();
        }

        await SetGenresAsync(movie.GenreID);
        return View(movie);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie input)
    {
        if (id != input.ID)
        {
            return NotFound();
        }

        var movie = await context.Movies.FirstOrDefaultAsync(item => item.ID == id);
        if (movie is null)
        {
            return NotFound();
        }

        await ValidateMovieAsync(input);
        var hasUpload = HasUpload(input.PictureUpload);
        if (hasUpload && !IsValidImageUpload(input.PictureUpload!))
        {
            ModelState.AddModelError(nameof(input.PictureUpload), "Chỉ nhận ảnh JPG, PNG hoặc WEBP, tối đa 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            input.PicturePath = movie.PicturePath;
            await SetGenresAsync(input.GenreID);
            return View(input);
        }

        var uploadedPath = hasUpload ? await SaveImageAsync(input.PictureUpload!) : null;
        var previousPath = movie.PicturePath;
        movie.Title = input.Title.Trim();
        movie.Summary = input.Summary.Trim();
        movie.ReleaseDate = input.ReleaseDate.Date;
        movie.GenreID = input.GenreID;
        movie.Price = input.Price;
        movie.Rated = input.Rated;
        if (uploadedPath is not null)
        {
            movie.PicturePath = uploadedPath;
        }

        try
        {
            await context.SaveChangesAsync();
        }
        catch
        {
            DeleteUploadedImage(uploadedPath);
            throw;
        }

        if (uploadedPath is not null)
        {
            DeleteUploadedImage(previousPath);
        }

        TempData["FlashMessage"] = $"Đã cập nhật {movie.Title}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await context.Movies.AsNoTracking()
            .Include(item => item.GenreObj)
            .FirstOrDefaultAsync(item => item.ID == id);
        return movie is null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await context.Movies.FirstOrDefaultAsync(item => item.ID == id);
        if (movie is null)
        {
            return NotFound();
        }

        var imagePath = movie.PicturePath;
        context.Movies.Remove(movie);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException exception)
        {
            logger.LogInformation(exception, "Movie {MovieId} is still referenced by a saved order.", id);
            TempData["ErrorMessage"] = "Phim đã có trong đơn hàng nên không thể xóa.";
            return RedirectToAction(nameof(Index));
        }

        DeleteUploadedImage(imagePath);
        TempData["FlashMessage"] = "Đã xóa phim.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateMovieAsync(Movie movie)
    {
        if (movie.GenreID is null || !await context.Genres.AnyAsync(genre => genre.ID == movie.GenreID))
        {
            ModelState.AddModelError(nameof(movie.GenreID), "Vui lòng chọn một thể loại đang tồn tại.");
        }
    }

    private async Task SetGenresAsync(int? selectedId = null)
    {
        var genres = await context.Genres.AsNoTracking().OrderBy(genre => genre.Name).ToListAsync();
        ViewData["GenreID"] = new SelectList(genres, "ID", "Name", selectedId);
    }

    private static bool HasUpload(IFormFile? file) => file is { Length: > 0 };

    private static bool IsValidImageUpload(IFormFile file) =>
        file.Length <= MaxPosterBytes && AllowedImageTypes.Contains(file.ContentType);

    private async Task<string?> SaveImageAsync(IFormFile file)
    {
        var extension = file.ContentType.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            _ => null
        };
        if (extension is null)
        {
            return null;
        }

        var directory = Path.Combine(environment.WebRootPath, "uploads", "movies");
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var absolutePath = Path.Combine(directory, fileName);

        try
        {
            await using var stream = new FileStream(absolutePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(stream);
        }
        catch
        {
            if (System.IO.File.Exists(absolutePath))
            {
                System.IO.File.Delete(absolutePath);
            }

            throw;
        }

        return $"/uploads/movies/{fileName}";
    }

    private void DeleteUploadedImage(string? webPath)
    {
        const string prefix = "/uploads/movies/";
        if (string.IsNullOrWhiteSpace(webPath) || !webPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(webPath);
        var path = Path.Combine(environment.WebRootPath, "uploads", "movies", fileName);
        if (System.IO.File.Exists(path))
        {
            System.IO.File.Delete(path);
        }
    }
}
