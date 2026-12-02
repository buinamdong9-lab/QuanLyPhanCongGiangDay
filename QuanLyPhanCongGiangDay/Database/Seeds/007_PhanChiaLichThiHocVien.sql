SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ============================================================================
   007_PhanChiaLichThiHocVien.sql (Idempotent, UTF-8)
   Phân chia Lịch thi kết thúc học phần (TrangThai = N'Thi', hiển thị ô cam **)
   vào Tuần 16–18 cho toàn bộ 144 lớp (4 khóa K62, K64, K65, K66) ở 2 học kỳ:
     - 6 môn Kíp chính (Đúng kíp, loại trừ Thực tập TT%): mỗi môn 1 ngày thi riêng,
       xếp kín 6 tiết (2 ca nối tiếp cùng phòng thi) trong Tuần 16–18.
     - Môn Tiếng Anh (NN%, Trái kíp): 1 ca thi 3 tiết (thuộc kíp Trái kíp) vào
       ngày chưa có môn thi nào khác trong Tuần 16–18.
     - Không trùng ngày thi trong 1 lớp, 0 trùng phòng, 0 trùng GV, 0 trùng LCN.
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY WHERE TrangThai = N'Thi')
    BEGIN
        PRINT N'Du lieu lich thi (TrangThai = Thi) da ton tai, bo qua (idempotent).';
        COMMIT;
    END
    ELSE
    BEGIN
        IF OBJECT_ID('tempdb..#MonThi') IS NOT NULL DROP TABLE #MonThi;
        SELECT ROW_NUMBER() OVER (
                   PARTITION BY hp.MaHK, lcn.KhoaHoc, MIN(gl.MaLCN)
                   ORDER BY CASE WHEN hp.MaMH LIKE 'NN%' THEN 1 ELSE 0 END, hp.MaMH
               ) AS MonOrd,
               ROW_NUMBER() OVER (ORDER BY hp.MaHK, hp.MaLHP) AS SeqId,
               hp.MaLHP,
               hp.MaHK,
               hp.MaMH,
               hp.SiSoToiDa,
               hk.NgayBatDau,
               lcn.KhoaHoc,
               MIN(gl.MaLCN) AS MaLCN1,
               CASE WHEN MAX(gl.MaLCN) = MIN(gl.MaLCN) THEN NULL ELSE MAX(gl.MaLCN) END AS MaLCN2,
               (SELECT TOP 1 pc.MaPC FROM dbo.PHANCONGGIANGDAY AS pc
                WHERE pc.MaLHP = hp.MaLHP AND pc.TrangThai = N'Đã duyệt' ORDER BY pc.MaPC) AS MaPC,
               (SELECT TOP 1 pc.MaGV FROM dbo.PHANCONGGIANGDAY AS pc
                WHERE pc.MaLHP = hp.MaLHP AND pc.TrangThai = N'Đã duyệt' ORDER BY pc.MaPC) AS MaGV,
               mh.MaBM,
               bm.MaKhoa,
               CAST(CASE WHEN hp.MaMH LIKE 'NN%' THEN 1 ELSE 0 END AS bit) AS LaTraiKip,
               CAST(CASE
                        WHEN hp.MaMH LIKE 'NN%' THEN
                            1 - CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
                                     THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                                     ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
                        ELSE
                            CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
                                 THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                                 ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
                    END AS bit) AS LaBuoiSang
        INTO #MonThi
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
        JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
        JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
        WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
          AND hp.TrangThai <> N'Đã hủy'
          AND hp.MaMH NOT LIKE 'TT%'
        GROUP BY hp.MaLHP, hp.MaHK, hp.MaMH, hp.SiSoToiDa, hk.NgayBatDau, lcn.KhoaHoc, mh.MaBM, bm.MaKhoa;

        DECLARE @ExamDays TABLE (
            SlotOrd int IDENTITY(1,1) NOT NULL PRIMARY KEY,
            WOff int NOT NULL,
            DOff int NOT NULL
        );
        /* 18 ngày thi khả dụng trong Tuần 16–18 (ưu tiên Thứ 2..6 giãn cách, Thứ 7 dự phòng) */
        INSERT INTO @ExamDays (WOff, DOff) VALUES
            (15, 0), (15, 3), (16, 0), (16, 3), (17, 0), (17, 3), (17, 4),
            (15, 1), (15, 4), (16, 1), (16, 4), (17, 1),
            (15, 2), (16, 2), (17, 2),
            (15, 5), (16, 5), (17, 5);

        DECLARE @TotalM int = (SELECT COUNT(*) FROM #MonThi);
        DECLARE @i int = 1;

        WHILE @i <= @TotalM
        BEGIN
            DECLARE @MaLHP varchar(15), @MaHK varchar(10), @SiSo int, @NgayBD date;
            DECLARE @L1 varchar(15), @L2 varchar(15), @MaPC int, @MaGV varchar(10), @MaBM varchar(20), @MaKhoa varchar(10);
            DECLARE @LaTraiKip bit, @LaSang bit, @MonOrd int;

            SELECT @MaLHP = MaLHP, @MaHK = MaHK, @SiSo = SiSoToiDa, @NgayBD = NgayBatDau,
                   @L1 = MaLCN1, @L2 = MaLCN2, @MaPC = MaPC, @MaGV = MaGV, @MaBM = MaBM, @MaKhoa = MaKhoa,
                   @LaTraiKip = LaTraiKip, @LaSang = LaBuoiSang, @MonOrd = MonOrd
            FROM #MonThi WHERE SeqId = @i;

            DECLARE @Tiet1BD tinyint = CASE WHEN @LaSang = 1 THEN 1 ELSE 7 END;
            DECLARE @Tiet1KT tinyint = @Tiet1BD + 2;
            DECLARE @Tiet2BD tinyint = @Tiet1BD + 3;
            DECLARE @Tiet2KT tinyint = CASE WHEN @LaTraiKip = 1 THEN @Tiet1KT ELSE @Tiet1BD + 5 END;

            DECLARE @Found bit = 0;
            DECLARE @PickedDate date = NULL;
            DECLARE @PickedRoom varchar(10) = NULL;
            DECLARE @StartIdx int = ((@MonOrd - 1 + ABS(CHECKSUM(@L1))) % 15);
            DECLARE @Step int = 0;

            WHILE @Step < 18 AND @Found = 0
            BEGIN
                DECLARE @SlotOrd int = ((@StartIdx + @Step) % 18) + 1;
                DECLARE @WOff int, @DOff int;
                SELECT @WOff = WOff, @DOff = DOff FROM @ExamDays WHERE SlotOrd = @SlotOrd;
                DECLARE @CandDate date = DATEADD(WEEK, @WOff, DATEADD(DAY, @DOff, @NgayBD));

                /* Một lớp không thi 2 môn trong cùng 1 ngày */
                IF NOT EXISTS (
                    SELECT 1 FROM dbo.LICHGIANGDAY AS l
                    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = l.MaLHP
                    WHERE l.NgayHoc = @CandDate
                      AND l.TrangThai = N'Thi'
                      AND gl.MaLCN IN (@L1, @L2)
                )
                BEGIN
                    /* Kiểm tra GV hiện tại có rảnh khung tiết thi hôm đó không */
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.LICHGIANGDAY AS l
                        JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                        WHERE l.NgayHoc = @CandDate
                          AND l.TrangThai <> N'Nghỉ'
                          AND pc.MaGV = @MaGV
                          AND l.TietBatDau <= @Tiet2KT AND @Tiet1BD <= l.TietKetThuc
                    )
                    BEGIN
                        SET @PickedRoom = NULL;
                        SELECT TOP (1) @PickedRoom = p.MaPhong
                        FROM dbo.PHONGHOC AS p
                        WHERE p.SucChua >= @SiSo
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS l
                              WHERE l.MaPhong = p.MaPhong
                                AND l.NgayHoc = @CandDate
                                AND l.TietBatDau <= @Tiet2KT AND @Tiet1BD <= l.TietKetThuc
                          )
                        ORDER BY
                            CASE WHEN p.LoaiPhong = N'Lý thuyết' THEN 0 ELSE 1 END,
                            p.SucChua ASC,
                            ABS(CHECKSUM(p.MaPhong + @MaLHP));

                        IF @PickedRoom IS NOT NULL
                        BEGIN
                            SET @Found = 1;
                            SET @PickedDate = @CandDate;
                        END
                    END
                END
                SET @Step += 1;
            END

            IF @Found = 0
                THROW 51096, N'Không tìm được ngày/phòng thi hợp lệ trong Tuần 16–18.', 1;

            INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
            VALUES (@PickedDate, @Tiet1BD, @Tiet1KT, N'Thi', @MaLHP, @PickedRoom, @MaPC);

            IF @LaTraiKip = 0
            BEGIN
                INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
                VALUES (@PickedDate, @Tiet2BD, @Tiet2KT, N'Thi', @MaLHP, @PickedRoom, @MaPC);
            END

            SET @i += 1;
        END

        PRINT N'Da phan chia lich thi cho ' + CAST(@TotalM AS nvarchar(20)) + N' lop hoc phan trong Tuan 16-18.';
        COMMIT;
    END;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

/* ============================================================================
   Kiểm chứng lịch thi toàn học viện
   ============================================================================ */
SELECT hp.MaHK,
       lcn.KhoaHoc,
       COUNT(DISTINCT CASE WHEN l.TrangThai = N'Thi' THEN hp.MaLHP END) AS SoMonCoLichThi,
       COUNT(DISTINCT CASE WHEN l.TrangThai = N'Thi' THEN l.MaLich END) AS TongBuoiThi
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
LEFT JOIN dbo.LICHGIANGDAY AS l ON l.MaLHP = hp.MaLHP AND l.TrangThai = N'Thi'
WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
  AND hp.TrangThai <> N'Đã hủy'
GROUP BY hp.MaHK, lcn.KhoaHoc
ORDER BY hp.MaHK, lcn.KhoaHoc;

SELECT
    (SELECT COUNT(*)
     FROM (
         SELECT gl.MaLCN, l.NgayHoc
         FROM dbo.LICHGIANGDAY AS l
         JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = l.MaLHP
         WHERE l.TrangThai = N'Thi'
         GROUP BY gl.MaLCN, l.NgayHoc
         HAVING COUNT(DISTINCT l.MaLHP) > 1
     ) AS t) AS SoNgayThiTrung2MonCua1Lop,
    (SELECT COUNT(*)
     FROM (
         SELECT hp.MaHK, gl.MaLCN, l.NgayHoc, SUM(l.TietKetThuc - l.TietBatDau + 1) AS TongTiet
         FROM dbo.LICHGIANGDAY AS l
         JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
         JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
         JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
         WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2') AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
           AND (CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) =
               (CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
                     THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                     ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END)
         GROUP BY hp.MaHK, gl.MaLCN, l.NgayHoc
         HAVING SUM(l.TietKetThuc - l.TietBatDau + 1) <> 6
     ) AS k) AS SoNgayKipChinhThieu6Tiet,
    (SELECT COUNT(*)
     FROM dbo.LICHGIANGDAY a
     JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc AND a.MaPhong = b.MaPhong
     WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
       AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc) AS TrungPhong,
    (SELECT COUNT(*)
     FROM dbo.LICHGIANGDAY a
     JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc
     JOIN dbo.PHANCONGGIANGDAY pa ON pa.MaPC = a.MaPC
     JOIN dbo.PHANCONGGIANGDAY pb ON pb.MaPC = b.MaPC AND pb.MaGV = pa.MaGV
     WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
       AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc) AS TrungGV,
    (SELECT COUNT(*)
     FROM dbo.LICHGIANGDAY a
     JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc
     JOIN dbo.LHP_LCN la ON la.MaLHP = a.MaLHP
     JOIN dbo.LHP_LCN lb ON lb.MaLHP = b.MaLHP AND lb.MaLCN = la.MaLCN
     WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
       AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc) AS TrungLCN;
GO
