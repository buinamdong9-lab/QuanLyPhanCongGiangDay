SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

DECLARE @HashMacDinh varchar(255);
SELECT TOP (1) @HashMacDinh = MatKhau
FROM dbo.NGUOIDUNG
WHERE VaiTro = N'Admin' AND LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$')
ORDER BY MaND;

IF @HashMacDinh IS NULL
    THROW 51002, N'Không tìm thấy mật khẩu băm BCrypt hợp lệ để chuẩn hóa tài khoản.', 1;

/* 1. Chuẩn hóa mật khẩu cũ chưa băm BCrypt */
UPDATE dbo.NGUOIDUNG
SET MatKhau = @HashMacDinh
WHERE NOT (LEN(MatKhau) = 60 AND LEFT(MatKhau, 4) IN ('$2a$', '$2b$', '$2y$'));

/* 2. Gán hồ sơ giáo viên cho tài khoản non-Admin còn thiếu MaGV */
DECLARE @MaNDThieu varchar(10), @MaGVMoi varchar(10);
DECLARE curThieu CURSOR LOCAL FAST_FORWARD FOR
    SELECT MaND FROM dbo.NGUOIDUNG WHERE VaiTro <> N'Admin' AND MaGV IS NULL ORDER BY MaND;

OPEN curThieu;
FETCH NEXT FROM curThieu INTO @MaNDThieu;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @MaGVMoi = NULL;
    SELECT TOP (1) @MaGVMoi = gv.MaGV
    FROM dbo.GIAOVIEN AS gv
    WHERE gv.TrangThai = N'Đang giảng dạy'
      AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
    ORDER BY gv.MaGV;

    IF @MaGVMoi IS NOT NULL
        UPDATE dbo.NGUOIDUNG SET MaGV = @MaGVMoi WHERE MaND = @MaNDThieu;

    FETCH NEXT FROM curThieu INTO @MaNDThieu;
END
CLOSE curThieu;
DEALLOCATE curThieu;

/* 3. Bổ sung Trưởng khoa cho khoa còn thiếu (ví dụ khoa Kinh tế - KT) */
DECLARE @SttND int = ISNULL((
    SELECT MAX(TRY_CAST(SUBSTRING(MaND, 3, 10) AS int))
    FROM dbo.NGUOIDUNG
    WHERE MaND LIKE 'ND[0-9]%'
), 200);

DECLARE @MaKhoa varchar(10), @TenDn varchar(50), @MaNDMoi varchar(10);
DECLARE curKhoa CURSOR LOCAL FAST_FORWARD FOR
    SELECT k.MaKhoa
    FROM dbo.KHOA AS k
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.NGUOIDUNG AS nd
        JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE bm.MaKhoa = k.MaKhoa
          AND nd.VaiTro = N'Trưởng khoa'
          AND nd.TrangThai = N'Hoạt động'
    )
    ORDER BY k.MaKhoa;

OPEN curKhoa;
FETCH NEXT FROM curKhoa INTO @MaKhoa;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @MaGVMoi = NULL;
    SELECT TOP (1) @MaGVMoi = gv.MaGV
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
    WHERE bm.MaKhoa = @MaKhoa
      AND gv.TrangThai = N'Đang giảng dạy'
      AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
    ORDER BY gv.MaGV;

    IF @MaGVMoi IS NOT NULL
    BEGIN
        SET @TenDn = LEFT('tk.' + LOWER(REPLACE(@MaKhoa, ' ', '')), 50);
        IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE TenDangNhap = @TenDn)
            SET @TenDn = LEFT('tk.' + LOWER(@MaGVMoi), 50);

        SET @SttND += 1;
        SET @MaNDMoi = 'ND' + RIGHT('000' + CAST(@SttND AS varchar(10)), 3);
        WHILE EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = @MaNDMoi)
        BEGIN
            SET @SttND += 1;
            SET @MaNDMoi = 'ND' + RIGHT('000' + CAST(@SttND AS varchar(10)), 3);
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE TenDangNhap = @TenDn)
            INSERT dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV)
            VALUES (@MaNDMoi, @TenDn, @HashMacDinh, N'Trưởng khoa', N'Hoạt động', @MaGVMoi);
    END

    FETCH NEXT FROM curKhoa INTO @MaKhoa;
END
CLOSE curKhoa;
DEALLOCATE curKhoa;
GO
