SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ============================================================================
   Script idempotent cân chỉnh ca học (Sáng 1-6 / Chiều 7-12) cho dữ liệu seed
   Học viện (MaLHP LIKE 'HV%' trong HK2627_1 & HK2627_2) theo đúng quy tắc kíp:
     - Khóa chẵn (K62, K64, K66): HK1 đúng kíp Chiều (7-12), trái kíp Sáng (1-6);
                                  HK2 đúng kíp Sáng (1-6), trái kíp Chiều (7-12).
     - Khóa lẻ   (K65):           HK1 đúng kíp Sáng (1-6), trái kíp Chiều (7-12);
                                  HK2 đúng kíp Chiều (7-12), trái kíp Sáng (1-6).
     - ~85% lớp HP xếp vào ca Đúng kíp; ~15% lớp HP xếp vào ca Trái kíp.
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID('tempdb..#MucTieuLhp') IS NOT NULL DROP TABLE #MucTieuLhp;
    SELECT hp.MaLHP,
           hp.MaHK,
           hk.NgayBatDau,
           hk.NgayKetThuc,
           ISNULL(NULLIF(hp.SiSoToiDa, 0), MAX(lcn.SiSo)) AS SiSoCan,
           CAST(
               CASE
                   WHEN CASE WHEN ABS(CHECKSUM(hp.MaLHP)) % 6 = 0 THEN 1 ELSE 0 END = 1
                       THEN 1 - CASE WHEN MIN(TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2) = 0
                                     THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                                     ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
                   ELSE CASE WHEN MIN(TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2) = 0
                             THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                             ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
               END AS bit) AS MucTieuLaSang
    INTO #MucTieuLhp
    FROM dbo.LOPHOCPHAN AS hp
    JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
    JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
    WHERE hp.MaLHP LIKE 'HV%'
      AND hp.MaHK IN ('HK2627_1', 'HK2627_2')
      AND hp.TrangThai <> N'Đã hủy'
      AND TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) IS NOT NULL
    GROUP BY hp.MaLHP, hp.MaHK, hk.NgayBatDau, hk.NgayKetThuc, hp.SiSoToiDa
    HAVING MIN(TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2) = MAX(TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2);

    IF OBJECT_ID('tempdb..#CanChuyen') IS NOT NULL DROP TABLE #CanChuyen;
    SELECT ROW_NUMBER() OVER (ORDER BY l.NgayHoc, l.TietBatDau, l.MaLich) AS Seq,
           l.MaLich,
           l.MaLHP,
           l.NgayHoc,
           CASE WHEN (l.TietKetThuc - l.TietBatDau + 1) BETWEEN 1 AND 3
                THEN CAST(l.TietKetThuc - l.TietBatDau + 1 AS tinyint)
                ELSE CAST(3 AS tinyint) END AS SoTiet,
           l.MaPhong AS MaPhongCu,
           p.LoaiPhong AS LoaiPhongCu,
           l.MaPC,
           pc.MaGV AS MaGvCu,
           m.NgayBatDau,
           m.NgayKetThuc,
           m.SiSoCan,
           m.MucTieuLaSang
    INTO #CanChuyen
    FROM dbo.LICHGIANGDAY AS l
    JOIN #MucTieuLhp AS m ON m.MaLHP = l.MaLHP
    JOIN dbo.PHONGHOC AS p ON p.MaPhong = l.MaPhong
    LEFT JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
    WHERE l.TrangThai <> N'Nghỉ'
      AND (
          (m.MucTieuLaSang = 1 AND l.TietKetThuc >= 7)
          OR (m.MucTieuLaSang = 0 AND l.TietBatDau <= 6)
      );

    DECLARE @Total int = (SELECT COUNT(*) FROM #CanChuyen);
    DECLARE @Moved int = 0;
    DECLARE @Idx int = 1;

    WHILE @Idx <= @Total
    BEGIN
        DECLARE @MaLich int, @MaLHP varchar(15), @NgayCu date, @SoTiet tinyint;
        DECLARE @MaPhongCu varchar(10), @LoaiPhongCu nvarchar(30), @MaPC int, @MaGvCu varchar(10);
        DECLARE @NgayBD date, @NgayKT date, @SiSoCan int, @MucTieuLaSang bit;

        SELECT @MaLich = MaLich, @MaLHP = MaLHP, @NgayCu = NgayHoc, @SoTiet = SoTiet,
               @MaPhongCu = MaPhongCu, @LoaiPhongCu = LoaiPhongCu, @MaPC = MaPC, @MaGvCu = MaGvCu,
               @NgayBD = NgayBatDau, @NgayKT = NgayKetThuc, @SiSoCan = SiSoCan, @MucTieuLaSang = MucTieuLaSang
        FROM #CanChuyen WHERE Seq = @Idx;

        DECLARE @Found bit = 0;
        DECLARE @DayStep int = 0;
        DECLARE @Span int = DATEDIFF(DAY, @NgayBD, @NgayKT);

        WHILE @DayStep <= 40 AND @Found = 0
        BEGIN
            DECLARE @Offset int = CASE WHEN @DayStep = 0 THEN 0
                                       WHEN @DayStep % 2 = 1 THEN (@DayStep + 1) / 2
                                       ELSE -(@DayStep / 2) END;
            DECLARE @CandDate date = DATEADD(DAY, @Offset, @NgayCu);
            IF @CandDate < @NgayBD OR @CandDate > @NgayKT
                SET @CandDate = DATEADD(DAY, (@DayStep + ABS(CHECKSUM(@MaLHP))) % (@Span + 1), @NgayBD);

            IF @CandDate BETWEEN @NgayBD AND @NgayKT
               AND ((DATEDIFF(DAY, '1900-01-01', @CandDate) % 7) + 7) % 7 <> 6
            BEGIN
                DECLARE @BlockIdx int = 0;
                WHILE @BlockIdx < 2 AND @Found = 0
                BEGIN
                    DECLARE @TietBD tinyint =
                        CASE
                            WHEN @MucTieuLaSang = 1 THEN CASE WHEN ((@MaLich + @BlockIdx) % 2) = 0 THEN 1 ELSE 4 END
                            ELSE CASE WHEN ((@MaLich + @BlockIdx) % 2) = 0 THEN 7 ELSE 10 END
                        END;
                    DECLARE @TietKT tinyint = @TietBD + @SoTiet - 1;

                    DECLARE @TrungGvLcn bit = 0;
                    IF EXISTS (
                        SELECT 1
                        FROM dbo.LICHGIANGDAY AS l
                        JOIN dbo.PHANCONGGIANGDAY AS pcL
                          ON (l.MaPC IS NOT NULL AND pcL.MaPC = l.MaPC)
                          OR (l.MaPC IS NULL AND pcL.MaLHP = l.MaLHP AND pcL.TrangThai = N'Đã duyệt')
                        WHERE l.MaLich <> @MaLich
                          AND l.NgayHoc = @CandDate
                          AND l.TrangThai <> N'Nghỉ'
                          AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                          AND (
                              (@MaPC IS NOT NULL AND pcL.MaGV = @MaGvCu)
                              OR (@MaPC IS NULL AND pcL.MaGV IN (
                                  SELECT pThis.MaGV FROM dbo.PHANCONGGIANGDAY AS pThis
                                  WHERE pThis.MaLHP = @MaLHP AND pThis.TrangThai = N'Đã duyệt'
                              ))
                          )
                    )
                        SET @TrungGvLcn = 1;

                    IF @TrungGvLcn = 0 AND EXISTS (
                        SELECT 1
                        FROM dbo.LICHGIANGDAY AS l
                        JOIN dbo.LHP_LCN AS ll1 ON ll1.MaLHP = l.MaLHP
                        JOIN dbo.LHP_LCN AS ll2 ON ll2.MaLCN = ll1.MaLCN
                        WHERE ll2.MaLHP = @MaLHP
                          AND l.MaLich <> @MaLich
                          AND l.NgayHoc = @CandDate
                          AND l.TrangThai <> N'Nghỉ'
                          AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                    )
                        SET @TrungGvLcn = 1;

                    IF @TrungGvLcn = 0
                    BEGIN
                        DECLARE @NewPhong varchar(10) = NULL;
                        SELECT TOP (1) @NewPhong = p.MaPhong
                        FROM dbo.PHONGHOC AS p
                        WHERE p.SucChua >= @SiSoCan
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS l
                              WHERE l.MaLich <> @MaLich
                                AND l.MaPhong = p.MaPhong
                                AND l.NgayHoc = @CandDate
                                AND (
                                    l.TietBatDau = @TietBD
                                    OR (l.TrangThai <> N'Nghỉ' AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc)
                                )
                          )
                        ORDER BY
                            CASE WHEN p.MaPhong = @MaPhongCu THEN 0 ELSE 1 END,
                            CASE WHEN p.LoaiPhong = @LoaiPhongCu THEN 0 ELSE 1 END,
                            p.SucChua, p.MaPhong;

                        IF @NewPhong IS NOT NULL
                        BEGIN
                            UPDATE dbo.LICHGIANGDAY
                            SET NgayHoc = @CandDate,
                                TietBatDau = @TietBD,
                                TietKetThuc = @TietKT,
                                MaPhong = @NewPhong
                            WHERE MaLich = @MaLich;

                            SET @Found = 1;
                            SET @Moved += 1;
                        END
                    END
                    SET @BlockIdx += 1;
                END
            END
            SET @DayStep += 1;
        END

        SET @Idx += 1;
    END

    PRINT N'Da can chinh ' + CAST(@Moved AS nvarchar(20)) + N' / ' + CAST(@Total AS nvarchar(20)) + N' buoi sai kip.';

    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

/* Kiểm chứng phân bố Sáng / Chiều theo học kỳ và khóa học */
SELECT hp.MaHK, lcn.KhoaHoc,
       SUM(CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) AS BuoiSang,
       SUM(CASE WHEN l.TietBatDau >= 7 THEN 1 ELSE 0 END) AS BuoiChieu
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
GROUP BY hp.MaHK, lcn.KhoaHoc
ORDER BY hp.MaHK, lcn.KhoaHoc;

/* Kiểm chứng 0 xung đột phòng / giảng viên / lớp chuyên ngành */
SELECT
    (SELECT COUNT(*)
     FROM dbo.LICHGIANGDAY a
     JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc AND a.MaPhong = b.MaPhong
     WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
       AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc) AS TrungPhong,
    (SELECT COUNT(*)
     FROM dbo.LICHGIANGDAY a
     JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc
     JOIN dbo.LHP_LCN la ON la.MaLHP = a.MaLHP
     JOIN dbo.LHP_LCN lb ON lb.MaLHP = b.MaLHP AND lb.MaLCN = la.MaLCN
     WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
       AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc) AS TrungLCN;
GO
