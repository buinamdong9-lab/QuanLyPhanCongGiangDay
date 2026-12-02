SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ============================================================================
   005_MoRongLopK64K65.sql (Idempotent, UTF-8)
   Mở rộng quy mô lớp chuyên ngành K64 và K65 đồng đều với K62 & K66 (36 lớp/khóa):
     - Bổ sung 30 phòng giảng đường/thực hành khu H3, H5, H7, H9, S6, S11, T125.
     - Bổ sung 34 lớp K64 (-> 36 lớp) và 30 lớp K65 (-> 36 lớp), tổng 144 lớp.
     - Tạo LOPHOCPHAN (MTB261.*, MTB262.*), phân công giảng viên và xếp lịch
       định kỳ 0 xung đột (K64: 21/20 TC; K65: 19/20 TC; Trái kíp chỉ NN & TT).
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    /* 1. Bổ sung 30 giảng đường / phòng thực hành Học viện */
    DECLARE @PhongMoi TABLE (
        MaPhong varchar(10) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        TenPhong nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        SucChua int NOT NULL,
        Toa nvarchar(60) COLLATE DATABASE_DEFAULT NOT NULL,
        LoaiPhong nvarchar(60) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @PhongMoi VALUES
        ('H3-212',  N'Giảng đường H3-212',  90,  N'Khu H3',  N'Lý thuyết'),
        ('H3-404',  N'Giảng đường H3-404',  90,  N'Khu H3',  N'Lý thuyết'),
        ('H3-405',  N'Giảng đường H3-405',  90,  N'Khu H3',  N'Lý thuyết'),
        ('H3-408',  N'Giảng đường H3-408',  100, N'Khu H3',  N'Lý thuyết'),
        ('H3-501',  N'Giảng đường H3-501',  90,  N'Khu H3',  N'Lý thuyết'),
        ('H3-504',  N'Giảng đường H3-504',  100, N'Khu H3',  N'Lý thuyết'),
        ('H3-505',  N'Giảng đường H3-505',  100, N'Khu H3',  N'Lý thuyết'),
        ('H3-512',  N'Giảng đường H3-512',  120, N'Khu H3',  N'Lý thuyết'),
        ('H5-407',  N'Giảng đường H5-407',  100, N'Khu H5',  N'Lý thuyết'),
        ('H5-408',  N'Giảng đường H5-408',  100, N'Khu H5',  N'Lý thuyết'),
        ('H5-413',  N'Giảng đường H5-413',  100, N'Khu H5',  N'Lý thuyết'),
        ('H5-504',  N'Giảng đường H5-504',  120, N'Khu H5',  N'Lý thuyết'),
        ('H5-508',  N'Giảng đường H5-508',  100, N'Khu H5',  N'Lý thuyết'),
        ('H5-511',  N'Giảng đường H5-511',  120, N'Khu H5',  N'Lý thuyết'),
        ('H7-102',  N'Giảng đường H7-102',  80,  N'Khu H7',  N'Lý thuyết'),
        ('H7-104',  N'Giảng đường H7-104',  80,  N'Khu H7',  N'Lý thuyết'),
        ('H7-106',  N'Giảng đường H7-106',  80,  N'Khu H7',  N'Lý thuyết'),
        ('H9-204',  N'Giảng đường H9-204',  150, N'Khu H9',  N'Lý thuyết'),
        ('H9-206',  N'Giảng đường H9-206',  100, N'Khu H9',  N'Lý thuyết'),
        ('H9-303',  N'Giảng đường H9-303',  100, N'Khu H9',  N'Lý thuyết'),
        ('S6-206',  N'Giảng đường S6-206',  80,  N'Nhà S6',  N'Lý thuyết'),
        ('S6-401',  N'Giảng đường S6-401',  90,  N'Nhà S6',  N'Lý thuyết'),
        ('S6-412',  N'Phòng máy S6-412',    80,  N'Nhà S6',  N'Thực hành'),
        ('S6-414',  N'Phòng máy S6-414',    80,  N'Nhà S6',  N'Thực hành'),
        ('S6-523',  N'Phòng máy S6-523',    80,  N'Nhà S6',  N'Thực hành'),
        ('S11-223', N'Giảng đường S11-223', 100, N'Nhà S11', N'Lý thuyết'),
        ('S11-318', N'Phòng TH S11-318',    80,  N'Nhà S11', N'Thực hành'),
        ('S11-518', N'Phòng TH S11-518',    80,  N'Nhà S11', N'Thực hành'),
        ('S11-523', N'Giảng đường S11-523', 90,  N'Nhà S11', N'Lý thuyết'),
        ('T125-TH', N'Xưởng thực tập T125', 80,  N'Xưởng T125', N'Thực hành');

    INSERT INTO dbo.PHONGHOC (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
    SELECT p.MaPhong, p.TenPhong, p.SucChua, p.Toa, p.LoaiPhong
    FROM @PhongMoi AS p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PHONGHOC AS x WHERE x.MaPhong = p.MaPhong);

    /* 2. Mở rộng K64 lên 36 lớp và K65 lên 36 lớp */
    DECLARE @SoK64HienCo int = (SELECT COUNT(*) FROM dbo.LOPCHUYENNGANH WHERE KhoaHoc = 'K64');
    DECLARE @CanThemK64 int = CASE WHEN @SoK64HienCo < 36 THEN 36 - @SoK64HienCo ELSE 0 END;
    IF @CanThemK64 > 0
    BEGIN
        ;WITH BmK64 AS (
            SELECT TOP (@CanThemK64) bm.MaBM, bm.TenBM, ROW_NUMBER() OVER (ORDER BY bm.MaKhoa, bm.MaBM) AS rn
            FROM dbo.BOMON AS bm
            WHERE NOT EXISTS (SELECT 1 FROM dbo.LOPCHUYENNGANH AS l WHERE l.MaBM = bm.MaBM AND l.KhoaHoc = 'K64')
              AND NOT EXISTS (SELECT 1 FROM dbo.LOPCHUYENNGANH AS l WHERE l.MaLCN = bm.MaBM + '-K64')
            ORDER BY bm.MaKhoa, bm.MaBM
        )
        INSERT INTO dbo.LOPCHUYENNGANH (MaLCN, TenLCN, KhoaHoc, SiSo, MaBM)
        SELECT CAST(MaBM + '-K64' AS varchar(15)),
               CAST(TenBM + N' - Khóa 64' AS nvarchar(100)),
               'K64',
               26 + ((rn * 3) % 16),
               MaBM
        FROM BmK64;
    END;

    DECLARE @SoK65HienCo int = (SELECT COUNT(*) FROM dbo.LOPCHUYENNGANH WHERE KhoaHoc = 'K65');
    DECLARE @CanThemK65 int = CASE WHEN @SoK65HienCo < 36 THEN 36 - @SoK65HienCo ELSE 0 END;
    IF @CanThemK65 > 0
    BEGIN
        ;WITH BmK65 AS (
            SELECT TOP (@CanThemK65) bm.MaBM, bm.TenBM, ROW_NUMBER() OVER (ORDER BY bm.MaKhoa, bm.MaBM) AS rn
            FROM dbo.BOMON AS bm
            WHERE NOT EXISTS (SELECT 1 FROM dbo.LOPCHUYENNGANH AS l WHERE l.MaBM = bm.MaBM AND l.KhoaHoc = 'K65')
              AND NOT EXISTS (SELECT 1 FROM dbo.LOPCHUYENNGANH AS l WHERE l.MaLCN = bm.MaBM + '-K65')
            ORDER BY bm.MaKhoa, bm.MaBM
        )
        INSERT INTO dbo.LOPCHUYENNGANH (MaLCN, TenLCN, KhoaHoc, SiSo, MaBM)
        SELECT CAST(MaBM + '-K65' AS varchar(15)),
               CAST(TenBM + N' - Khóa 65' AS nvarchar(100)),
               'K65',
               26 + ((rn * 5) % 16),
               MaBM
        FROM BmK65;
    END;

    /* 3. Nếu chưa có dữ liệu học phần mở rộng MTB261.001 thì tạo & xếp lịch cho các lớp mới */
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = 'MTB261.001')
    BEGIN
        DECLARE @KhungCT TABLE (
            KhoaHoc varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            Stt int NOT NULL,
            MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            LaTraiKip bit NOT NULL
        );
        INSERT INTO @KhungCT VALUES
            -- K65 HK1 (19 TC) & HK2 (20 TC)
            ('K65','HK2627_1',1,'CT201',0),('K65','HK2627_1',2,'QS201',0),('K65','HK2627_1',3,'TH201',0),
            ('K65','HK2627_1',4,'CS201',0),('K65','HK2627_1',5,'CS202',0),('K65','HK2627_1',6,'CS203',0),
            ('K65','HK2627_1',7,'NN201',1),('K65','HK2627_1',8,'TT201',1),
            ('K65','HK2627_2',1,'CT202',0),('K65','HK2627_2',2,'QS202',0),('K65','HK2627_2',3,'CS204',0),
            ('K65','HK2627_2',4,'CS205',0),('K65','HK2627_2',5,'CS206',0),('K65','HK2627_2',6,'CS207',0),
            ('K65','HK2627_2',7,'NN202',1),('K65','HK2627_2',8,'TT202',1),
            -- K64 HK1 (21 TC) & HK2 (20 TC)
            ('K64','HK2627_1',1,'CT301',0),('K64','HK2627_1',2,'QS301',0),('K64','HK2627_1',3,'CS301',0),
            ('K64','HK2627_1',4,'CS302',0),('K64','HK2627_1',5,'CS303',0),('K64','HK2627_1',6,'CS304',0),
            ('K64','HK2627_1',7,'NN301',1),('K64','HK2627_1',8,'TT301',1),
            ('K64','HK2627_2',1,'CT302',0),('K64','HK2627_2',2,'CS305',0),('K64','HK2627_2',3,'CS306',0),
            ('K64','HK2627_2',4,'CS307',0),('K64','HK2627_2',5,'CS308',0),('K64','HK2627_2',6,'CS309',0),
            ('K64','HK2627_2',7,'NN302',1),('K64','HK2627_2',8,'TT302',1);

        IF OBJECT_ID('tempdb..#LcnMoi') IS NOT NULL DROP TABLE #LcnMoi;
        SELECT lcn.KhoaHoc,
               lcn.MaLCN,
               lcn.SiSo,
               ROW_NUMBER() OVER (PARTITION BY lcn.KhoaHoc ORDER BY lcn.SiSo ASC, lcn.MaLCN ASC) AS RnAsc,
               COUNT(*) OVER (PARTITION BY lcn.KhoaHoc) AS TongKhoa
        INTO #LcnMoi
        FROM dbo.LOPCHUYENNGANH AS lcn
        WHERE lcn.KhoaHoc IN ('K64', 'K65')
          AND NOT EXISTS (
              SELECT 1 FROM dbo.LHP_LCN AS gl
              JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = gl.MaLHP
              WHERE gl.MaLCN = lcn.MaLCN
                AND hp.MaHK = 'HK2627_1'
                AND hp.TrangThai <> N'Đã hủy'
          );

        IF OBJECT_ID('tempdb..#CumMoi') IS NOT NULL DROP TABLE #CumMoi;
        SELECT a.KhoaHoc,
               ROW_NUMBER() OVER (PARTITION BY a.KhoaHoc ORDER BY a.RnAsc) AS CumIdx,
               a.MaLCN AS MaLCN1,
               b.MaLCN AS MaLCN2,
               a.SiSo + ISNULL(b.SiSo, 0) AS TongSiSo
        INTO #CumMoi
        FROM #LcnMoi AS a
        LEFT JOIN #LcnMoi AS b
          ON b.KhoaHoc = a.KhoaHoc
         AND b.RnAsc = a.TongKhoa - a.RnAsc + 1
         AND a.RnAsc < b.RnAsc
        WHERE a.RnAsc <= (a.TongKhoa + 1) / 2;

        IF OBJECT_ID('tempdb..#KeHoachMoi') IS NOT NULL DROP TABLE #KeHoachMoi;
        SELECT CAST((CASE WHEN k.MaHK = 'HK2627_1' THEN 'MTB261.' ELSE 'MTB262.' END)
                    + RIGHT('000' + CAST(ROW_NUMBER() OVER (PARTITION BY k.MaHK ORDER BY k.KhoaHoc, c.CumIdx, k.Stt) AS varchar(4)), 3)
                    AS varchar(15)) COLLATE DATABASE_DEFAULT AS MaLHP,
               CAST(m.MaMH + N' - ' + c.MaLCN1 + ISNULL(N'+' + c.MaLCN2, N'') AS nvarchar(100)) COLLATE DATABASE_DEFAULT AS TenLop,
               k.MaHK, k.KhoaHoc, k.Stt, c.MaLCN1, c.MaLCN2, c.TongSiSo,
               m.MaMH, m.MaBM, bm.MaKhoa,
               ISNULL(m.TongSoTiet, m.SoTietLT + m.SoTietTH) AS TongSoTiet,
               m.SoTietTH, k.LaTraiKip,
               CAST(CASE
                        WHEN k.LaTraiKip = 1 THEN
                            1 - CASE WHEN TRY_CAST(REPLACE(k.KhoaHoc, 'K', '') AS int) % 2 = 0
                                     THEN CASE WHEN k.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                                     ELSE CASE WHEN k.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
                        ELSE
                            CASE WHEN TRY_CAST(REPLACE(k.KhoaHoc, 'K', '') AS int) % 2 = 0
                                 THEN CASE WHEN k.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                                 ELSE CASE WHEN k.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
                    END AS bit) AS LaBuoiSang,
               hk.NgayBatDau
        INTO #KeHoachMoi
        FROM #CumMoi AS c
        JOIN @KhungCT AS k ON k.KhoaHoc = c.KhoaHoc
        JOIN dbo.MONHOC AS m ON m.MaMH = k.MaMH
        JOIN dbo.BOMON AS bm ON bm.MaBM = m.MaBM
        JOIN dbo.HOCKY AS hk ON hk.MaHK = k.MaHK;

        INSERT INTO dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        SELECT MaLHP, TenLop, TongSiSo, N'Đang mở', MaMH, MaHK
        FROM #KeHoachMoi;

        INSERT INTO dbo.LHP_LCN (MaLHP, MaLCN)
        SELECT MaLHP, MaLCN1 FROM #KeHoachMoi
        UNION ALL
        SELECT MaLHP, MaLCN2 FROM #KeHoachMoi WHERE MaLCN2 IS NOT NULL;

        IF OBJECT_ID('tempdb..#LoopMoi') IS NOT NULL DROP TABLE #LoopMoi;
        SELECT ROW_NUMBER() OVER (ORDER BY MaHK, LaTraiKip DESC, TongSoTiet DESC, KhoaHoc, MaLHP) AS RowId, *
        INTO #LoopMoi
        FROM #KeHoachMoi;

        DECLARE @TongKH int = (SELECT COUNT(*) FROM #LoopMoi);
        DECLARE @i int = 1, @Unscheduled int = 0;

        WHILE @i <= @TongKH
        BEGIN
            DECLARE @MaLHP varchar(15), @MaHK varchar(10), @MaMH varchar(10), @MaBM varchar(20), @MaKhoa varchar(10);
            DECLARE @TongTiet int, @SoTietTH int, @SiSoCan int, @LaBuoiSang bit, @NgayBD date;
            DECLARE @MaLCN1 varchar(15), @MaLCN2 varchar(15);

            SELECT @MaLHP = MaLHP, @MaHK = MaHK, @MaMH = MaMH, @MaBM = MaBM, @MaKhoa = MaKhoa,
                   @TongTiet = TongSoTiet, @SoTietTH = SoTietTH, @SiSoCan = TongSiSo,
                   @LaBuoiSang = LaBuoiSang, @NgayBD = NgayBatDau,
                   @MaLCN1 = MaLCN1, @MaLCN2 = MaLCN2
            FROM #LoopMoi WHERE RowId = @i;

            DECLARE @StartW int = CASE WHEN @MaMH LIKE 'TT%' AND @TongTiet = 30 THEN 5 ELSE 0 END;
            DECLARE @PrimaryWeeks int = CASE WHEN @TongTiet = 30 THEN 10 ELSE 15 END;
            DECLARE @UuTienTH bit = CASE WHEN @MaMH LIKE 'TT%' OR @SoTietTH >= @TongTiet THEN 1 ELSE 0 END;

            DECLARE @SlotFound bit = 0, @PickedDay int = 0, @PickedCa int = 0;
            DECLARE @PickedGV varchar(10) = NULL, @PickedPhong varchar(10) = NULL;
            DECLARE @TrySlot int = 0;

            WHILE @TrySlot < 12 AND @SlotFound = 0
            BEGIN
                DECLARE @D int = CASE WHEN @TrySlot < 10 THEN ((@i + @TrySlot) % 5) ELSE 5 END;
                DECLARE @B int = CASE WHEN @TrySlot < 10 THEN (((@i / 5) + @TrySlot) % 2) ELSE (@TrySlot % 2) END;
                DECLARE @TietBD tinyint = CASE WHEN @LaBuoiSang = 1 THEN CASE WHEN @B = 0 THEN 1 ELSE 4 END
                                               ELSE CASE WHEN @B = 0 THEN 7 ELSE 10 END END;
                DECLARE @TietKT tinyint = @TietBD + 2;

                IF NOT EXISTS (
                    SELECT 1 FROM dbo.LICHGIANGDAY AS l
                    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = l.MaLHP
                    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                    WHERE hp.MaHK = @MaHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                      AND gl.MaLCN IN (@MaLCN1, @MaLCN2)
                      AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                        AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                      AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                      AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                )
                BEGIN
                    SET @PickedGV = NULL;
                    SELECT TOP (1) @PickedGV = gv.MaGV
                    FROM dbo.GIAOVIEN AS gv
                    JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                    WHERE gv.TrangThai = N'Đang giảng dạy'
                      AND (gv.MaBM = @MaBM OR bm.MaKhoa = @MaKhoa)
                      AND NOT EXISTS (
                          SELECT 1
                          FROM dbo.PHANCONGGIANGDAY AS pc
                          JOIN dbo.LICHGIANGDAY AS l ON l.MaPC = pc.MaPC
                          JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                          WHERE pc.MaGV = gv.MaGV AND hp.MaHK = @MaHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                            AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                              AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                            AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                            AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                      )
                      AND NOT EXISTS (
                          SELECT 1
                          FROM dbo.PHANCONGGIANGDAY AS pc
                          JOIN dbo.LICHGIANGDAY AS l ON l.MaLHP = pc.MaLHP AND l.MaPC IS NULL
                          JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                          WHERE pc.MaGV = gv.MaGV AND pc.TrangThai = N'Đã duyệt' AND hp.MaHK = @MaHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                            AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                              AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                            AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                            AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                      )
                    ORDER BY CASE WHEN gv.MaBM = @MaBM THEN 0 ELSE 1 END, ABS(CHECKSUM(gv.MaGV + @MaLHP));

                    IF @PickedGV IS NOT NULL
                    BEGIN
                        SET @PickedPhong = NULL;
                        SELECT TOP (1) @PickedPhong = p.MaPhong
                        FROM dbo.PHONGHOC AS p
                        WHERE p.SucChua >= @SiSoCan
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS l
                              WHERE l.MaPhong = p.MaPhong
                                AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                                  AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                                AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                                AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                          )
                        ORDER BY
                            CASE WHEN @UuTienTH = 1 AND p.LoaiPhong = N'Thực hành' THEN 0
                                 WHEN @UuTienTH = 0 AND p.LoaiPhong = N'Lý thuyết' THEN 0
                                 WHEN p.LoaiPhong = N'Lý thuyết' THEN 1
                                 ELSE 2 END,
                            p.SucChua ASC, ABS(CHECKSUM(p.MaPhong + @MaLHP));

                        IF @PickedPhong IS NOT NULL
                        BEGIN
                            SET @SlotFound = 1;
                            SET @PickedDay = @D;
                            SET @PickedCa = @B;
                        END
                    END
                END
                SET @TrySlot += 1;
            END

            IF @SlotFound = 1
            BEGIN
                INSERT INTO dbo.PHANCONGGIANGDAY (MaGV, MaLHP, VaiTro, SoTietPhanCong, TrangThai)
                VALUES (@PickedGV, @MaLHP, N'Giảng chính', @TongTiet, N'Đã duyệt');
                DECLARE @MaPC int = SCOPE_IDENTITY();

                DECLARE @PrimaryBD tinyint = CASE WHEN @LaBuoiSang = 1 THEN CASE WHEN @PickedCa = 0 THEN 1 ELSE 4 END
                                                  ELSE CASE WHEN @PickedCa = 0 THEN 7 ELSE 10 END END;
                DECLARE @PrimaryKT tinyint = @PrimaryBD + 2;

                DECLARE @w int = 0;
                WHILE @w < @PrimaryWeeks
                BEGIN
                    DECLARE @NgayBuoi date = DATEADD(WEEK, @StartW + @w, DATEADD(DAY, @PickedDay, @NgayBD));
                    INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
                    VALUES (
                        @NgayBuoi, @PrimaryBD, @PrimaryKT,
                        CASE WHEN @NgayBuoi < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END,
                        @MaLHP, @PickedPhong, @MaPC
                    );
                    SET @w += 1;
                END
            END
            ELSE
                SET @Unscheduled += 1;

            SET @i += 1;
        END

        PRINT N'Mo rong K64/K65 thanh cong: ' + CAST(@TongKH AS nvarchar(20))
              + N' lop HP moi, chua xep duoc: ' + CAST(@Unscheduled AS nvarchar(20));
        IF @Unscheduled > 0
            THROW 51099, N'Có lớp học phần mở rộng K64/K65 chưa xếp được lịch không xung đột.', 1;
    END
    ELSE
        PRINT N'Du lieu mo rong MTB26* da ton tai, bo qua buoc tao moi (idempotent).';

    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

/* Kiểm chứng tổng số lớp & tín chỉ từng khóa */
SELECT KhoaHoc, COUNT(*) AS SoLopChuyenNganh
FROM dbo.LOPCHUYENNGANH
GROUP BY KhoaHoc
ORDER BY KhoaHoc;

SELECT hp.MaHK, lcn.KhoaHoc, COUNT(DISTINCT lcn.MaLCN) AS SoLopCoTKB,
       MIN(tc.TongTC) AS MinTC, MAX(tc.TongTC) AS MaxTC
FROM (
    SELECT hp.MaHK, gl.MaLCN, SUM(CAST(mh.SoTinChi AS int)) AS TongTC
    FROM dbo.LOPHOCPHAN AS hp
    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
    WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2') AND hp.TrangThai <> N'Đã hủy'
    GROUP BY hp.MaHK, gl.MaLCN
) AS tc
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = tc.MaLCN
JOIN dbo.HOCKY AS hp ON hp.MaHK = tc.MaHK
GROUP BY hp.MaHK, lcn.KhoaHoc
ORDER BY hp.MaHK, lcn.KhoaHoc;

SELECT COUNT(*) AS BuoiTraiKipNgoaiNgoaiNguVaThucTap
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
  AND hp.TrangThai <> N'Đã hủy'
  AND l.TrangThai <> N'Nghỉ'
  AND (
      CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END <>
      CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
           THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
           ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END
  )
  AND hp.MaMH NOT LIKE 'NN%'
  AND hp.MaMH NOT LIKE 'TT%';

SELECT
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
