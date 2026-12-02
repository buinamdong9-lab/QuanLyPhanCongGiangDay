SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* Tạo/nâng cấp tài khoản Chủ nhiệm bộ môn (mật khẩu kế thừa từ tài khoản quản trị hệ thống) */
DECLARE @HashMacDinh varchar(255);
SELECT TOP (1) @HashMacDinh = MatKhau
FROM dbo.NGUOIDUNG
WHERE VaiTro = N'Admin' AND LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
ORDER BY MaND;

IF @HashMacDinh IS NULL
    THROW 51002, N'Không tìm thấy mật khẩu băm BCrypt hợp lệ để khởi tạo tài khoản Chủ nhiệm bộ môn.', 1;

DECLARE @Stt int = ISNULL((
    SELECT MAX(TRY_CAST(SUBSTRING(MaND, 4, 10) AS int))
    FROM dbo.NGUOIDUNG
    WHERE MaND LIKE 'CBM[0-9]%'
), 0);

DECLARE @MaBM varchar(20), @MaGV varchar(10), @MaNDHien varchar(10), @TenDn varchar(50), @MaNDMoi varchar(10);

DECLARE curBM CURSOR LOCAL FAST_FORWARD FOR
    SELECT bm.MaBM
    FROM dbo.BOMON AS bm
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.NGUOIDUNG AS nd
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        WHERE gv.MaBM = bm.MaBM
          AND nd.VaiTro = N'Chủ nhiệm bộ môn'
          AND nd.TrangThai = N'Hoạt động'
    )
    ORDER BY bm.MaBM;

OPEN curBM;
FETCH NEXT FROM curBM INTO @MaBM;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @MaGV = NULL;
    SET @MaNDHien = NULL;

    /* Ưu tiên giảng viên đang giảng dạy chưa giữ vai trò Admin/Trưởng khoa */
    SELECT TOP (1) @MaGV = gv.MaGV
    FROM dbo.GIAOVIEN AS gv
    WHERE gv.MaBM = @MaBM
      AND gv.TrangThai = N'Đang giảng dạy'
      AND NOT EXISTS (
          SELECT 1 FROM dbo.NGUOIDUNG AS nd
          WHERE nd.MaGV = gv.MaGV AND nd.VaiTro IN (N'Admin', N'Trưởng khoa')
      )
    ORDER BY CASE WHEN EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd2 WHERE nd2.MaGV = gv.MaGV AND nd2.TrangThai = N'Hoạt động') THEN 0 ELSE 1 END,
             gv.MaGV;

    IF @MaGV IS NOT NULL
    BEGIN
        SELECT TOP (1) @MaNDHien = nd.MaND
        FROM dbo.NGUOIDUNG AS nd
        WHERE nd.MaGV = @MaGV AND nd.VaiTro = N'Giảng viên'
        ORDER BY CASE WHEN nd.TrangThai = N'Hoạt động' THEN 0 ELSE 1 END, nd.MaND;

        IF @MaNDHien IS NOT NULL
        BEGIN
            UPDATE dbo.NGUOIDUNG
            SET VaiTro = N'Chủ nhiệm bộ môn', TrangThai = N'Hoạt động'
            WHERE MaND = @MaNDHien;
        END
        ELSE
        BEGIN
            SET @TenDn = LEFT('cnbm.' + LOWER(REPLACE(@MaBM, ' ', '')), 50);
            IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE TenDangNhap = @TenDn)
                SET @TenDn = LEFT('cnbm.' + LOWER(@MaGV), 50);

            SET @Stt += 1;
            SET @MaNDMoi = 'CBM' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3);
            WHILE EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaNDMoi)
            BEGIN
                SET @Stt += 1;
                SET @MaNDMoi = 'CBM' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3);
            END

            IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE TenDangNhap = @TenDn)
                INSERT dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV)
                VALUES (@MaNDMoi, @TenDn, @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', @MaGV);
        END
    END

    FETCH NEXT FROM curBM INTO @MaBM;
END

CLOSE curBM;
DEALLOCATE curBM;
GO
