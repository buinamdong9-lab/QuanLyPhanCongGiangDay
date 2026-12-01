SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NhatKy_Ghi
    @MaND varchar(10),
    @HanhDong nvarchar(60),
    @DoiTuong nvarchar(60),
    @MaDoiTuong nvarchar(40) = NULL,
    @ChiTiet nvarchar(400) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TenDangNhap varchar(50) = NULL;
    SELECT @TenDangNhap = TenDangNhap FROM dbo.NGUOIDUNG WHERE MaND = @MaND;
    INSERT dbo.NHATKY_HETHONG (MaND, TenDangNhap, HanhDong, DoiTuong, MaDoiTuong, ChiTiet)
    VALUES (@MaND, @TenDangNhap, @HanhDong, @DoiTuong, @MaDoiTuong, @ChiTiet);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_NhatKy_LayTrang
    @MaND varchar(10),
    @TuTim nvarchar(100),
    @LocDoiTuong nvarchar(60) = NULL,
    @TuNgay date = NULL,
    @DenNgay date = NULL,
    @Trang bigint,
    @CoTrang int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK) WHERE MaND = @MaND AND VaiTro = N'Admin' AND TrangThai = N'Hoạt động')
            THROW 51001, N'Tài khoản không có quyền xem nhật ký hệ thống.', 1;
        IF @Trang < 1 OR @CoTrang NOT IN (20, 50, 100)
            THROW 51002, N'Tham số trang không hợp lệ.', 1;

        DECLARE @DenThoiGian datetime2(0) = CASE WHEN @DenNgay IS NULL THEN NULL ELSE DATEADD(day, 1, CAST(@DenNgay AS datetime2(0))) END;
        DECLARE @Tong bigint, @TrangCuoi bigint;
        SELECT @Tong = COUNT_BIG(*)
        FROM dbo.NHATKY_HETHONG AS nk
        WHERE (@LocDoiTuong IS NULL OR nk.DoiTuong = @LocDoiTuong)
          AND (@TuNgay IS NULL OR nk.ThoiGian >= CAST(@TuNgay AS datetime2(0)))
          AND (@DenThoiGian IS NULL OR nk.ThoiGian < @DenThoiGian)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, ISNULL(nk.TenDangNhap, '')) > 0
               OR CHARINDEX(@TuTim, nk.HanhDong) > 0 OR CHARINDEX(@TuTim, nk.DoiTuong) > 0
               OR CHARINDEX(@TuTim, ISNULL(nk.MaDoiTuong, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(nk.ChiTiet, N'')) > 0);

        SET @TrangCuoi = CASE WHEN @Tong = 0 THEN 1 ELSE (@Tong - 1) / @CoTrang + 1 END;
        IF @Trang > @TrangCuoi SET @Trang = @TrangCuoi;
        SELECT @Tong AS Tong, @Trang AS Trang;

        SELECT nk.MaNK, nk.ThoiGian, ISNULL(nk.MaND, '') AS MaND, ISNULL(nk.TenDangNhap, '') AS TenDangNhap,
               nk.HanhDong, nk.DoiTuong, ISNULL(nk.MaDoiTuong, N'') AS MaDoiTuong, ISNULL(nk.ChiTiet, N'') AS ChiTiet
        FROM dbo.NHATKY_HETHONG AS nk
        WHERE (@LocDoiTuong IS NULL OR nk.DoiTuong = @LocDoiTuong)
          AND (@TuNgay IS NULL OR nk.ThoiGian >= CAST(@TuNgay AS datetime2(0)))
          AND (@DenThoiGian IS NULL OR nk.ThoiGian < @DenThoiGian)
          AND (@TuTim = N'' OR CHARINDEX(@TuTim, ISNULL(nk.TenDangNhap, '')) > 0
               OR CHARINDEX(@TuTim, nk.HanhDong) > 0 OR CHARINDEX(@TuTim, nk.DoiTuong) > 0
               OR CHARINDEX(@TuTim, ISNULL(nk.MaDoiTuong, N'')) > 0 OR CHARINDEX(@TuTim, ISNULL(nk.ChiTiet, N'')) > 0)
        ORDER BY nk.ThoiGian DESC, nk.MaNK DESC
        OFFSET ((@Trang - 1) * @CoTrang) ROWS FETCH NEXT @CoTrang ROWS ONLY;
        COMMIT;
    END TRY
    BEGIN CATCH IF XACT_STATE() <> 0 ROLLBACK; THROW; END CATCH
END;
GO
