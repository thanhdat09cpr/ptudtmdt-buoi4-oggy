-- Idempotent import for the fictional Vietnamese collection in catalog-bo-suu-tap.json.
-- Original poster assets are shipped under wwwroot/images/bo-suu-tap/.
-- This script inserts missing rows only; it does not overwrite, delete, or reseed existing catalog data.
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Genres TABLE
    (
        Name nvarchar(80) NOT NULL,
        Description nvarchar(240) NULL
    );

    INSERT INTO @Genres (Name, Description)
    VALUES
        (N'Chuyện kể đô thị', N'Những ngã rẽ thân quen của thành phố mở ra các cuộc gặp gỡ và bí mật rất riêng.'),
        (N'Phiêu lưu huyền tưởng', N'Các chuyến đi giàu trí tưởng tượng qua những vùng đất và chân trời chưa có trên bản đồ.'),
        (N'Tình cảm gia đình', N'Những câu chuyện ấm áp về ký ức, tình thân và những điều nhỏ bé được gìn giữ.');

    INSERT INTO dbo.Genres (Name, Description)
    SELECT source.Name, source.Description
    FROM @Genres AS source
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Genres AS existing WHERE existing.Name = source.Name);

    DECLARE @Movies TABLE
    (
        Title nvarchar(180) NOT NULL,
        Summary nvarchar(1200) NOT NULL,
        ReleaseDate date NOT NULL,
        GenreName nvarchar(80) NOT NULL,
        Price decimal(18, 2) NOT NULL,
        Rated int NOT NULL,
        PicturePath nvarchar(500) NOT NULL
    );

    INSERT INTO @Movies (Title, Summary, ReleaseDate, GenreName, Price, Rated, PicturePath)
    VALUES
        (N'Bến Mưa Cuối Phố', N'Mỗi tối, người giữ ga cũ nhận một tấm bưu thiếp không đề tên. Khi cơn mưa đầu mùa xóa mất tuyến tàu cuối cùng, cô lần theo những lời nhắn để tìm người đã chờ mình suốt nhiều năm.', CONVERT(date, N'20270416', 112), N'Chuyện kể đô thị', 89000, 5, N'/images/bo-suu-tap/ben-mua-cuoi-pho.png'),
        (N'Bản Đồ Gió Mùa', N'Một cô bé sửa diều cùng người ông chuyên vẽ bản đồ gió. Trên chuyến đi qua những miền biển đổi chiều, hai ông cháu học cách đọc các tín hiệu mà la bàn không thể chỉ ra.', CONVERT(date, N'20270611', 112), N'Phiêu lưu huyền tưởng', 109000, 4, N'/images/bo-suu-tap/ban-do-gio-mua.png'),
        (N'Tiệm Ký Ức Mùa Thu', N'Trong con hẻm nhỏ có một tiệm sửa đồ cũ không nhận tiền, chỉ xin khách kể một kỷ niệm. Cô chủ tiệm bất ngờ tìm được câu chuyện của chính gia đình mình trong chiếc máy cassette hỏng.', CONVERT(date, N'20270820', 112), N'Chuyện kể đô thị', 99000, 5, N'/images/bo-suu-tap/tiem-ky-uc-mua-thu.png'),
        (N'Hải Đăng Trôi Giữa Sao', N'Một người gác đèn thức tỉnh trên mỏm đá lơ lửng giữa bầu trời đêm. Để đưa con thuyền lạc hướng về nhà, anh phải lần theo chòm sao chỉ xuất hiện trong ký ức của mình.', CONVERT(date, N'20271008', 112), N'Phiêu lưu huyền tưởng', 129000, 5, N'/images/bo-suu-tap/hai-dang-troi-giua-sao.png'),
        (N'Mùa Hè Trong Ngăn Kéo', N'Khi dọn căn nhà cũ của bà, hai chị em tìm thấy những lá thư được cất trong chiếc bàn gỗ. Mỗi lá thư đưa họ trở về một mùa hè đã qua và giúp họ hiểu vì sao căn nhà luôn sáng đèn.', CONVERT(date, N'20280114', 112), N'Tình cảm gia đình', 95000, 4, N'/images/bo-suu-tap/mua-he-trong-ngan-keo.png');

    INSERT INTO dbo.Movies (Title, Summary, ReleaseDate, GenreID, Price, Rated, PicturePath)
    SELECT source.Title, source.Summary, source.ReleaseDate, genre.ID, source.Price, source.Rated, source.PicturePath
    FROM @Movies AS source
    INNER JOIN dbo.Genres AS genre ON genre.Name = source.GenreName
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Movies AS existing WHERE existing.Title = source.Title);

    COMMIT TRANSACTION;

    SELECT
        (SELECT COUNT(*) FROM dbo.Genres WHERE Name IN (N'Chuyện kể đô thị', N'Phiêu lưu huyền tưởng', N'Tình cảm gia đình')) AS CollectionGenreCount,
        (SELECT COUNT(*) FROM dbo.Movies WHERE Title IN (N'Bến Mưa Cuối Phố', N'Bản Đồ Gió Mùa', N'Tiệm Ký Ức Mùa Thu', N'Hải Đăng Trôi Giữa Sao', N'Mùa Hè Trong Ngăn Kéo')) AS CollectionMovieCount;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
