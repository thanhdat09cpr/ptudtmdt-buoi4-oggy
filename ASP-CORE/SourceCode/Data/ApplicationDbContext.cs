using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MSSV31241026984_NguyenThanhDat.Models;

namespace MSSV31241026984_NguyenThanhDat.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<HoaDon> HoaDons => Set<HoaDon>();
    public DbSet<ChiTietHoaDon> ChiTietHoaDons => Set<ChiTietHoaDon>();
    public DbSet<ShippingDetail> ShippingDetails => Set<ShippingDetail>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Movie>().HasKey(movie => movie.ID);
        builder.Entity<Genre>().HasKey(genre => genre.ID);
        builder.Entity<HoaDon>().HasKey(order => order.MaHoaDon);
        builder.Entity<ChiTietHoaDon>().HasKey(item => item.MaChiTietHoaDon);
        builder.Entity<ShippingDetail>().HasKey(shipping => shipping.ID);

        builder.Entity<Movie>().Property(movie => movie.Price).HasPrecision(18, 2);
        builder.Entity<Movie>().Property(movie => movie.ReleaseDate).HasColumnType("date");
        builder.Entity<Movie>()
            .HasOne(movie => movie.GenreObj)
            .WithMany(genre => genre.Movies)
            .HasForeignKey(movie => movie.GenreID)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Genre>().HasIndex(genre => genre.Name).IsUnique();
        builder.Entity<HoaDon>().Property(order => order.TongTien).HasPrecision(18, 2);
        builder.Entity<ChiTietHoaDon>().Property(item => item.DonGia).HasPrecision(18, 2);
        builder.Entity<HoaDon>()
            .HasMany(order => order.ChiTietHoaDons)
            .WithOne(item => item.HoaDonObj)
            .HasForeignKey(item => item.MaHoaDon)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ChiTietHoaDon>()
            .HasOne(item => item.MovieObj)
            .WithMany()
            .HasForeignKey(item => item.MaMovie)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Entity<HoaDon>()
            .HasOne(order => order.ShippingDetail)
            .WithOne(shipping => shipping.HoaDonObj)
            .HasForeignKey<ShippingDetail>(shipping => shipping.MaHoaDon)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ShippingDetail>().HasIndex(shipping => shipping.MaHoaDon).IsUnique();

        builder.Entity<Genre>().HasData(
            new Genre { ID = 1, Name = "Khoa học viễn tưởng", Description = "Những hành trình vượt khỏi giới hạn của thế giới quen thuộc." },
            new Genre { ID = 2, Name = "Hoạt hình", Description = "Những cuộc phiêu lưu được kể bằng màu sắc và trí tưởng tượng." },
            new Genre { ID = 3, Name = "Chính kịch", Description = "Những câu chuyện giàu cảm xúc về con người." });

        builder.Entity<Movie>().HasData(
            new Movie { ID = 1, Title = "Ice Age: Boiling Point", Summary = "Manny, Sid and the herd venture into a volcanic Lost World filled with unexpected dangers.", ReleaseDate = new DateTime(2027, 2, 5), GenreID = 2, Price = 159000m, Rated = 5, PicturePath = "/images/posters/ice-age.svg" },
            new Movie { ID = 2, Title = "Gatto", Summary = "A Venetian cat begins to question the life he has lived and finds an unexpected friendship.", ReleaseDate = new DateTime(2027, 3, 5), GenreID = 2, Price = 169000m, Rated = 5, PicturePath = "/images/posters/gatto.svg" },
            new Movie { ID = 3, Title = "Star Wars: Starfighter", Summary = "A lone pilot is pulled into a dangerous adventure across the galaxy and toward his past.", ReleaseDate = new DateTime(2027, 5, 28), GenreID = 1, Price = 189000m, Rated = 5, PicturePath = "/images/posters/starfighter.svg" },
            new Movie { ID = 4, Title = "The Bluey Movie", Summary = "A family adventure begins when a big surprise changes an ordinary day for Bluey and her family.", ReleaseDate = new DateTime(2027, 8, 6), GenreID = 2, Price = 149000m, Rated = 5, PicturePath = "/images/posters/bluey.svg" },
            new Movie { ID = 5, Title = "The Simpsons", Summary = "The Simpsons return for a new feature film adventure on the big screen.", ReleaseDate = new DateTime(2027, 9, 3), GenreID = 2, Price = 159000m, Rated = 4, PicturePath = "/images/posters/simpsons.svg" },
            new Movie { ID = 6, Title = "Frozen 3", Summary = "Anna, Elsa, Olaf and their friends set out on their next journey together.", ReleaseDate = new DateTime(2027, 11, 24), GenreID = 2, Price = 179000m, Rated = 5, PicturePath = "/images/posters/frozen-3.svg" });
    }
}
