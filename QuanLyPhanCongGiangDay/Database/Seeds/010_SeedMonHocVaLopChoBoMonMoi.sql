SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* Bổ sung môn học chuyên ngành và lớp học phần đang mở cho các bộ môn mới mở rộng chưa có môn học/lớp học phần */
DECLARE @MaHK varchar(10);
SELECT @MaHK = MaHK FROM dbo.HOCKY WHERE MaHK = 'HK2627_1';
IF @MaHK IS NULL
    SELECT TOP (1) @MaHK = MaHK FROM dbo.HOCKY ORDER BY NgayBatDau DESC, MaHK;

IF @MaHK IS NULL
    THROW 51002, N'Chưa có học kỳ hợp lệ để khởi tạo lớp học phần.', 1;

DECLARE @Stt int = 0;
DECLARE @MaBM varchar(20), @TenBM nvarchar(100);
DECLARE @MaMH1 varchar(10), @MaMH2 varchar(10), @TenMH1 nvarchar(150), @TenMH2 nvarchar(150);
DECLARE @MaLHP1 varchar(15), @MaLHP2 varchar(15), @MaLHP3 varchar(15), @MaLHP4 varchar(15);

DECLARE curBM CURSOR LOCAL FAST_FORWARD FOR
    SELECT bm.MaBM, bm.TenBM
    FROM dbo.BOMON AS bm
    WHERE NOT EXISTS (SELECT 1 FROM dbo.MONHOC AS mh WHERE mh.MaBM = bm.MaBM)
    ORDER BY bm.MaBM;

OPEN curBM;
FETCH NEXT FROM curBM INTO @MaBM, @TenBM;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Stt += 1;
    SET @MaMH1 = 'M' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3) + 'A';
    SET @MaMH2 = 'M' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3) + 'B';
    WHILE EXISTS (SELECT 1 FROM dbo.MONHOC WHERE MaMH IN (@MaMH1, @MaMH2))
    BEGIN
        SET @Stt += 1;
        SET @MaMH1 = 'M' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3) + 'A';
        SET @MaMH2 = 'M' + RIGHT('000' + CAST(@Stt AS varchar(10)), 3) + 'B';
    END

    SET @TenMH1 = LEFT(N'Cơ sở ' + @TenBM, 150);
    SET @TenMH2 = LEFT(N'Chuyên đề ' + @TenBM, 150);

    INSERT dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM)
    VALUES (@MaMH1, @TenMH1, 3, 30, 15, @MaBM),
           (@MaMH2, @TenMH2, 2, 20, 10, @MaBM);

    SET @MaLHP1 = 'PC26.' + @MaMH1 + '.1';
    SET @MaLHP2 = 'PC26.' + @MaMH1 + '.2';
    SET @MaLHP3 = 'PC26.' + @MaMH2 + '.1';
    SET @MaLHP4 = 'PC26.' + @MaMH2 + '.2';

    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = @MaLHP1)
        INSERT dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        VALUES (@MaLHP1, LEFT(@TenMH1 + N' - Nhóm 01', 100), 50, N'Đang mở', @MaMH1, @MaHK);
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = @MaLHP2)
        INSERT dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        VALUES (@MaLHP2, LEFT(@TenMH1 + N' - Nhóm 02', 100), 50, N'Đang mở', @MaMH1, @MaHK);
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = @MaLHP3)
        INSERT dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        VALUES (@MaLHP3, LEFT(@TenMH2 + N' - Nhóm 01', 100), 45, N'Đang mở', @MaMH2, @MaHK);
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = @MaLHP4)
        INSERT dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        VALUES (@MaLHP4, LEFT(@TenMH2 + N' - Nhóm 02', 100), 45, N'Đang mở', @MaMH2, @MaHK);

    FETCH NEXT FROM curBM INTO @MaBM, @TenBM;
END
CLOSE curBM;
DEALLOCATE curBM;
GO
