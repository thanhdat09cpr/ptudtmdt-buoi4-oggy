namespace MSSV31241026984_NguyenThanhDat.ViewModels;

public sealed class MovieCatalogViewModel
{
    public required IReadOnlyList<MovieCardViewModel> Movies { get; init; }
    public required IReadOnlyList<GenreFilterViewModel> Genres { get; init; }
    public int? SelectedGenreId { get; init; }
    public string? Search { get; init; }
}

public sealed class MovieCardViewModel
{
    public required int ID { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }
    public required string PicturePath { get; init; }
    public required string GenreName { get; init; }
    public required int Year { get; init; }
    public required decimal Price { get; init; }
    public required int Rated { get; init; }
}

public sealed class GenreFilterViewModel
{
    public required int ID { get; init; }
    public required string Name { get; init; }
}
