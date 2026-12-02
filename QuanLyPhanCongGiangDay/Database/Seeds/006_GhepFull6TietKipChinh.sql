SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ============================================================================
   006_GhepFull6TietKipChinh.sql (Idempotent, UTF-8)
   Ghép toàn bộ các lớp học phần Kíp chính (Đúng kíp) của cả 4 khóa K62, K64,
   K65, K66 (144 lớp) trong HK2627_1 & HK2627_2 thành 3 ngày học kín 6 tiết:
     - Đã lên giảng đường học Đúng kíp ngày nào là học đủ cả 6 tiết ngày đó
       (Block 1: tiết 1-3/7-9 + Block 2: tiết 4-6/10-12), cùng phòng trong ngày.
     - Giữ K66 = đúng 17 TC/kỳ (thêm TD101 1 TC ở HK1, chỉnh QS102 thành 2 TC
       60 tiết và TH104 ở HK2 thành 60 tiết giữ 2 TC).
     - K65: 20/21 TC; K64: 22/21 TC; K62: 21/19 TC (toàn bộ trong 17-23 TC).
     - Các môn Trái kíp giữ nguyên (chỉ Tiếng Anh NN% & Thực tập TT%).
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    /* Kiểm tra nếu đã hoàn tất ghép 6 tiết trước đó thì bỏ qua (idempotent) */
    DECLARE @SoNgayThieuPre int = ISNULL((
        SELECT COUNT(*)
        FROM (
            SELECT hp.MaHK, gl.MaLCN, l.NgayHoc, SUM(l.TietKetThuc - l.TietBatDau + 1) AS TongTietNgay
            FROM dbo.LICHGIANGDAY AS l
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
            JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
            JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
              AND hp.TrangThai <> N'Đã hủy'
              AND l.TrangThai <> N'Nghỉ'
              AND (CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) =
                  (CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
                        THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                        ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END)
            GROUP BY hp.MaHK, gl.MaLCN, l.NgayHoc
            HAVING SUM(l.TietKetThuc - l.TietBatDau + 1) < 6
        ) AS x
    ), 0);

    IF EXISTS (SELECT 1 FROM dbo.MONHOC WHERE MaMH = 'TD101') AND @SoNgayThieuPre = 0
    BEGIN
        PRINT N'Du lieu kip chinh da du 6 tiet/ngay, bo qua (idempotent).';
        COMMIT;
    END
    ELSE
    BEGIN
        /* 1. Chuẩn hóa danh mục môn để mọi khóa đều ghép tròn 3 ngày x 6 tiết */
        IF NOT EXISTS (SELECT 1 FROM dbo.MONHOC WHERE MaMH = 'TD101')
        BEGIN
            INSERT INTO dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM)
            VALUES ('TD101', N'Giáo dục thể chất & Võ chiến đấu 1', 1, 0, 30, 'VTT');
        END;

        UPDATE dbo.MONHOC SET SoTinChi = 2, SoTietLT = 15, SoTietTH = 45 WHERE MaMH = 'QS102'; -- 60t, giữ K66 HK1 = 17 TC
        UPDATE dbo.MONHOC SET SoTinChi = 2, SoTietLT = 15, SoTietTH = 45 WHERE MaMH = 'TH104'; -- 60t, giữ K66 HK2 = 17 TC
        UPDATE dbo.MONHOC SET SoTinChi = 4, SoTietLT = 30, SoTietTH = 30 WHERE MaMH IN ('CS201', 'CS206', 'CS301', 'CS308');

        UPDATE pc
        SET pc.SoTietPhanCong = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
        FROM dbo.PHANCONGGIANGDAY AS pc
        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
        JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
        WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
          AND hp.TrangThai <> N'Đã hủy'
          AND mh.MaMH IN ('QS102', 'TH104', 'CS201', 'CS206', 'CS301', 'CS308')
          AND pc.TrangThai = N'Đã duyệt';

        /* 2. Xây dựng danh sách 72 cụm lớp (2 lớp/cụm) ở mỗi học kỳ từ dữ liệu LHP hiện có */
        IF OBJECT_ID('tempdb..#CumKy') IS NOT NULL DROP TABLE #CumKy;
        ;WITH CumRaw AS (
            SELECT hp.MaHK,
                   lcn.KhoaHoc,
                   CASE WHEN gl.MaLCN = MIN(gl.MaLCN) OVER (PARTITION BY hp.MaHK, hp.MaLHP) THEN gl.MaLCN END AS L1,
                   MAX(gl.MaLCN) OVER (PARTITION BY hp.MaHK, hp.MaLHP) AS L2,
                   hp.SiSoToiDa,
                   hk.NgayBatDau
            FROM dbo.LOPHOCPHAN AS hp
            JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
            JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
            JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
            WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
              AND hp.TrangThai <> N'Đã hủy'
        ),
        CumDistinct AS (
            SELECT DISTINCT
                   MaHK,
                   KhoaHoc,
                   L1 AS MaLCN1,
                   CASE WHEN L2 = L1 THEN NULL ELSE L2 END AS MaLCN2,
                   SiSoToiDa,
                   NgayBatDau
            FROM CumRaw
            WHERE L1 IS NOT NULL
        )
        SELECT ROW_NUMBER() OVER (ORDER BY MaHK, KhoaHoc, MaLCN1) AS CumId, *
        INTO #CumKy
        FROM CumDistinct;

        /* Tạo LHP TD101 (MTD261.001..018) cho 18 cụm K66 ở HK2627_1 nếu chưa có */
        IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = 'MTD261.001')
        BEGIN
            ;WITH K66Cum AS (
                SELECT ROW_NUMBER() OVER (ORDER BY MaLCN1) AS Rn, MaLCN1, MaLCN2, SiSoToiDa
                FROM #CumKy WHERE MaHK = 'HK2627_1' AND KhoaHoc = 'K66'
            ),
            GvVtt AS (
                SELECT gv.MaGV, ROW_NUMBER() OVER (ORDER BY gv.MaGV) AS Rn, COUNT(*) OVER () AS Cnt
                FROM dbo.GIAOVIEN AS gv
                JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                WHERE gv.TrangThai = N'Đang giảng dạy' AND bm.MaKhoa = 'GDTC'
            )
            SELECT CAST('MTD261.' + RIGHT('000' + CAST(c.Rn AS varchar(3)), 3) AS varchar(15)) COLLATE DATABASE_DEFAULT AS MaLHP,
                   CAST(N'TD101 - ' + c.MaLCN1 + ISNULL(N'+' + c.MaLCN2, N'') AS nvarchar(100)) COLLATE DATABASE_DEFAULT AS TenLop,
                   c.SiSoToiDa,
                   c.MaLCN1,
                   c.MaLCN2,
                   g.MaGV
            INTO #NewTd
            FROM K66Cum AS c
            JOIN GvVtt AS g ON g.Rn = ((c.Rn - 1) % g.Cnt) + 1;

            INSERT INTO dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
            SELECT MaLHP, TenLop, SiSoToiDa, N'Đang mở', 'TD101', 'HK2627_1' FROM #NewTd;

            INSERT INTO dbo.LHP_LCN (MaLHP, MaLCN)
            SELECT MaLHP, MaLCN1 FROM #NewTd
            UNION ALL
            SELECT MaLHP, MaLCN2 FROM #NewTd WHERE MaLCN2 IS NOT NULL;

            INSERT INTO dbo.PHANCONGGIANGDAY (MaGV, MaLHP, VaiTro, SoTietPhanCong, TrangThai)
            SELECT MaGV, MaLHP, N'Giảng chính', 30, N'Đã duyệt' FROM #NewTd;

            /* Chèn 10 buổi tạm (cuối kỳ ngày 106+) để gán vào Day 3 Block 2 ở bước sau */
            ;WITH W AS (
                SELECT 0 AS w UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4
                UNION ALL SELECT 5 UNION ALL SELECT 6 UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9
            ),
            RowsTd AS (
                SELECT ROW_NUMBER() OVER (ORDER BY n.MaLHP, w.w) - 1 AS Idx,
                       n.MaLHP, pc.MaPC,
                       ROW_NUMBER() OVER (ORDER BY p.MaPhong) - 1 AS UnusedRm
                FROM #NewTd AS n
                JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = n.MaLHP AND pc.TrangThai = N'Đã duyệt'
                CROSS JOIN W AS w
                CROSS APPLY (SELECT TOP 1 MaPhong FROM dbo.PHONGHOC ORDER BY MaPhong) AS p
            ),
            RoomsOrd AS (
                SELECT MaPhong, ROW_NUMBER() OVER (ORDER BY MaPhong) - 1 AS RmIdx, COUNT(*) OVER () AS RmCnt
                FROM dbo.PHONGHOC
            )
            INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
            SELECT DATEADD(DAY, 119 + ((r.Idx / (rm.RmCnt * 12)) % 12), CAST('2026-09-07' AS date)),
                   CAST((r.Idx / rm.RmCnt) % 12 + 1 AS tinyint),
                   CAST((r.Idx / rm.RmCnt) % 12 + 1 AS tinyint),
                   N'Bình thường',
                   r.MaLHP,
                   rm.MaPhong,
                   r.MaPC
            FROM RowsTd AS r
            JOIN RoomsOrd AS rm ON rm.RmIdx = r.Idx % rm.RmCnt;
        END;

        /* Thêm 5 buổi còn thiếu cho các LHP đã nâng từ 45t -> 60t (QS102, TH104, CS201, CS206, CS301, CS308) */
        IF OBJECT_ID('tempdb..#Need5Lhp') IS NOT NULL DROP TABLE #Need5Lhp;
        SELECT hp.MaLHP, hp.MaHK, hk.NgayBatDau,
               (SELECT TOP 1 MaPC FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = hp.MaLHP AND TrangThai = N'Đã duyệt') AS MaPC,
               ROW_NUMBER() OVER (PARTITION BY hp.MaHK ORDER BY hp.MaLHP) - 1 AS LhpIdx
        INTO #Need5Lhp
        FROM dbo.LOPHOCPHAN AS hp
        JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
        WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
          AND hp.TrangThai <> N'Đã hủy'
          AND hp.MaMH IN ('QS102', 'TH104', 'CS201', 'CS206', 'CS301', 'CS308')
          AND (SELECT COUNT(*) FROM dbo.LICHGIANGDAY l WHERE l.MaLHP = hp.MaLHP AND l.TrangThai <> N'Nghỉ') = 15;

        IF EXISTS (SELECT 1 FROM #Need5Lhp)
        BEGIN
            ;WITH K AS (SELECT 0 AS k UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4),
            Expand5 AS (
                SELECT n.MaLHP, n.MaHK, n.NgayBatDau, n.MaPC,
                       ROW_NUMBER() OVER (PARTITION BY n.MaHK ORDER BY n.MaLHP, k.k) - 1 AS Idx
                FROM #Need5Lhp AS n
                CROSS JOIN K AS k
            ),
            RoomsOrd AS (
                SELECT MaPhong, ROW_NUMBER() OVER (ORDER BY MaPhong) - 1 AS RmIdx, COUNT(*) OVER () AS RmCnt
                FROM dbo.PHONGHOC
            )
            INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
            SELECT DATEADD(DAY,
                       CASE WHEN e.MaHK = 'HK2627_1' THEN 121 ELSE 113 END + ((e.Idx / (rm.RmCnt * 12)) % 10),
                       e.NgayBatDau),
                   CAST((e.Idx / rm.RmCnt) % 12 + 1 AS tinyint),
                   CAST((e.Idx / rm.RmCnt) % 12 + 1 AS tinyint),
                   N'Bình thường',
                   e.MaLHP,
                   rm.MaPhong,
                   e.MaPC
            FROM Expand5 AS e
            JOIN RoomsOrd AS rm ON rm.RmIdx = e.Idx % rm.RmCnt;
        END;

        /* 3. Dời tạm toàn bộ buổi Đúng kíp (ngoại trừ NN% & TT%) ra cuối kỳ để tránh trùng tạm thời UQ_LICH_Phong_Ngay_Tiet */
        IF OBJECT_ID('tempdb..#ParkRows') IS NOT NULL DROP TABLE #ParkRows;
        ;WITH ActiveDung AS (
            SELECT l.MaLich, hp.MaHK, hk.NgayBatDau,
                   ROW_NUMBER() OVER (PARTITION BY hp.MaHK ORDER BY l.MaLich) - 1 AS PIdx
            FROM dbo.LICHGIANGDAY AS l
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
            JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
            WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
              AND hp.TrangThai <> N'Đã hủy'
              AND l.TrangThai <> N'Nghỉ'
              AND hp.MaMH NOT LIKE 'NN%'
              AND hp.MaMH NOT LIKE 'TT%'
              AND (l.NgayHoc < DATEADD(DAY, 105, hk.NgayBatDau))
        ),
        RoomsOrd AS (
            SELECT MaPhong, ROW_NUMBER() OVER (ORDER BY MaPhong) - 1 AS RmIdx, COUNT(*) OVER () AS RmCnt
            FROM dbo.PHONGHOC
        )
        SELECT a.MaLich,
               DATEADD(DAY, 105 + ((a.PIdx / (rm.RmCnt * 12)) % 14), a.NgayBatDau) AS ParkNgay,
               CAST((a.PIdx / rm.RmCnt) % 12 + 1 AS tinyint) AS ParkTiet,
               rm.MaPhong AS ParkPhong
        INTO #ParkRows
        FROM ActiveDung AS a
        JOIN RoomsOrd AS rm ON rm.RmIdx = a.PIdx % rm.RmCnt;

        /* Bỏ qua Chủ nhật nếu ParkNgay trùng Chủ nhật để tách khỏi ArchivedSlots Chủ nhật */
        UPDATE p
        SET ParkNgay = CASE WHEN ((DATEDIFF(DAY, '1900-01-01', p.ParkNgay) % 7) + 7) % 7 = 6
                            THEN DATEADD(DAY, 1, p.ParkNgay) ELSE p.ParkNgay END
        FROM #ParkRows AS p;

        /* Thực hiện gán Park bằng tuần tự theo ngày-tiết bảo đảm 100% không trùng khóa phòng-ngày-tiết */
        ;WITH ParkUnique AS (
            SELECT a.MaLich, hp.MaHK, hk.NgayBatDau,
                   ROW_NUMBER() OVER (PARTITION BY hp.MaHK ORDER BY a.MaLich) - 1 AS Idx
            FROM dbo.LICHGIANGDAY AS a
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = a.MaLHP
            JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
            WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
              AND hp.TrangThai <> N'Đã hủy'
              AND a.TrangThai <> N'Nghỉ'
              AND hp.MaMH NOT LIKE 'NN%'
              AND hp.MaMH NOT LIKE 'TT%'
              AND a.NgayHoc < DATEADD(DAY, 105, hk.NgayBatDau)
        ),
        RoomsOrd AS (
            SELECT MaPhong, ROW_NUMBER() OVER (ORDER BY MaPhong) - 1 AS RmIdx, COUNT(*) OVER () AS RmCnt
            FROM dbo.PHONGHOC
        ),
        ParkSlots AS (
            SELECT DATEADD(DAY, d.d, hk.NgayBatDau) AS NgaySlot,
                   t.t AS TietSlot,
                   rm.MaPhong,
                   hk.MaHK,
                   ROW_NUMBER() OVER (PARTITION BY hk.MaHK ORDER BY d.d, t.t, rm.MaPhong) - 1 AS SlotIdx
            FROM dbo.HOCKY AS hk
            CROSS JOIN (SELECT TOP 20 105 + ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS d FROM sys.all_objects) AS d
            CROSS JOIN (SELECT 1 AS t UNION ALL SELECT 2 UNION ALL SELECT 3 UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6
                        UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 UNION ALL SELECT 10 UNION ALL SELECT 11 UNION ALL SELECT 12) AS t
            CROSS JOIN RoomsOrd AS rm
            WHERE hk.MaHK IN ('HK2627_1', 'HK2627_2')
              AND DATEADD(DAY, d.d, hk.NgayBatDau) <= hk.NgayKetThuc
              AND ((DATEDIFF(DAY, '1900-01-01', DATEADD(DAY, d.d, hk.NgayBatDau)) % 7) + 7) % 7 <> 6
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.LICHGIANGDAY AS lx
                  WHERE lx.MaPhong = rm.MaPhong
                    AND lx.NgayHoc = DATEADD(DAY, d.d, hk.NgayBatDau)
                    AND lx.TietBatDau <= t.t AND t.t <= lx.TietKetThuc
              )
        )
        UPDATE l
        SET l.NgayHoc = ps.NgaySlot,
            l.TietBatDau = CAST(ps.TietSlot AS tinyint),
            l.TietKetThuc = CAST(ps.TietSlot AS tinyint),
            l.MaPhong = ps.MaPhong
        FROM dbo.LICHGIANGDAY AS l
        JOIN ParkUnique AS pu ON pu.MaLich = l.MaLich
        JOIN ParkSlots AS ps ON ps.MaHK = pu.MaHK AND ps.SlotIdx = pu.Idx;

        /* 4. Bảng ánh xạ ghép cặp 6 tiết theo (KhoaHoc, MaHK, NgayIndex 1..3) */
        DECLARE @CapMon TABLE (
            KhoaHoc varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
            NgayIdx tinyint NOT NULL,
            Mh1 varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,      -- Block 1 (15tần) hoặc 10 tuần cho K62 HK2
            Mh2 varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,      -- Block 2 (tuần 1..15 hoặc 1..10)
            Mh2Ex varchar(10) COLLATE DATABASE_DEFAULT NULL,        -- Môn phụ tuần 11..15 của Block 2 (nếu Mh2 = 10 tuần)
            W1 tinyint NOT NULL,
            W2 tinyint NOT NULL
        );
        INSERT INTO @CapMon VALUES
            -- K66 HK1 (17 TC) & HK2 (17 TC)
            ('K66','HK2627_1',1,'TH101','TH102',NULL,   15,15),
            ('K66','HK2627_1',2,'CT101','QS102',NULL,   15,15),
            ('K66','HK2627_1',3,'QS101','TD101','QS102',15,10),
            ('K66','HK2627_2',1,'TH103','VL101',NULL,   15,15),
            ('K66','HK2627_2',2,'QS103','QS104',NULL,   15,15),
            ('K66','HK2627_2',3,'TH104','CT102','TH104',15,10),
            -- K65 HK1 (20 TC) & HK2 (21 TC)
            ('K65','HK2627_1',1,'TH201','CS201',NULL,   15,15),
            ('K65','HK2627_1',2,'CS202','CS203',NULL,   15,15),
            ('K65','HK2627_1',3,'QS201','CT201','CS201',15,10),
            ('K65','HK2627_2',1,'CS204','CS205',NULL,   15,15),
            ('K65','HK2627_2',2,'CS206','CS207',NULL,   15,15),
            ('K65','HK2627_2',3,'QS202','CT202','CS206',15,10),
            -- K64 HK1 (22 TC) & HK2 (21 TC)
            ('K64','HK2627_1',1,'CS301','CS302',NULL,   15,15),
            ('K64','HK2627_1',2,'CS303','CS304',NULL,   15,15),
            ('K64','HK2627_1',3,'CT301','QS301','CS301',15,10),
            ('K64','HK2627_2',1,'CS305','CS306',NULL,   15,15),
            ('K64','HK2627_2',2,'CS307','CS308',NULL,   15,15),
            ('K64','HK2627_2',3,'CS309','CT302','CS308',15,10),
            -- K62 HK1 (21 TC) & HK2 (19 TC)
            ('K62','HK2627_1',1,'KT401','KT402',NULL,   15,15),
            ('K62','HK2627_1',2,'KT403','KT404',NULL,   15,15),
            ('K62','HK2627_1',3,'CT301','QS301','KT401',15,10),
            ('K62','HK2627_2',1,'KT405','KT406',NULL,   15,15),
            ('K62','HK2627_2',2,'KT407','KT408',NULL,   15,15),
            ('K62','HK2627_2',3,'CT302','KT409',NULL,   10,10);

        /* 5. Duyệt qua 144 cụm-kỳ, mỗi cụm xếp trọn 3 ngày x 6 tiết không xung đột */
        DECLARE @TongCum int = (SELECT COUNT(*) FROM #CumKy);
        DECLARE @c int = 1;

        WHILE @c <= @TongCum
        BEGIN
            DECLARE @cHK varchar(10), @cKhoa varchar(10), @cL1 varchar(15), @cL2 varchar(15), @cSiSo int, @cBD date;
            SELECT @cHK = MaHK, @cKhoa = KhoaHoc, @cL1 = MaLCN1, @cL2 = MaLCN2, @cSiSo = SiSoToiDa, @cBD = NgayBatDau
            FROM #CumKy WHERE CumId = @c;

            DECLARE @LaSang bit = CASE WHEN TRY_CAST(REPLACE(@cKhoa, 'K', '') AS int) % 2 = 0
                                       THEN CASE WHEN @cHK = 'HK2627_2' THEN 1 ELSE 0 END
                                       ELSE CASE WHEN @cHK = 'HK2627_2' THEN 0 ELSE 1 END END;
            DECLARE @Tiet1BD tinyint = CASE WHEN @LaSang = 1 THEN 1 ELSE 7 END;
            DECLARE @Tiet1KT tinyint = @Tiet1BD + 2;
            DECLARE @Tiet2BD tinyint = @Tiet1BD + 3;
            DECLARE @Tiet2KT tinyint = @Tiet1BD + 5;

            DECLARE @Day1 int = -1, @Day2 int = -1;

            DECLARE @nIdx tinyint = 1;
            WHILE @nIdx <= 3
            BEGIN
                DECLARE @Mh1 varchar(10), @Mh2 varchar(10), @Mh2Ex varchar(10), @W1 tinyint, @W2 tinyint;
                SELECT @Mh1 = Mh1, @Mh2 = Mh2, @Mh2Ex = Mh2Ex, @W1 = W1, @W2 = W2
                FROM @CapMon WHERE KhoaHoc = @cKhoa AND MaHK = @cHK AND NgayIdx = @nIdx;

                DECLARE @Lhp1 varchar(15), @Lhp2 varchar(15), @LhpEx varchar(15) = NULL;
                SELECT TOP 1 @Lhp1 = hp.MaLHP FROM dbo.LOPHOCPHAN hp JOIN dbo.LHP_LCN gl ON gl.MaLHP = hp.MaLHP
                WHERE hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND gl.MaLCN = @cL1 AND hp.MaMH = @Mh1;

                SELECT TOP 1 @Lhp2 = hp.MaLHP FROM dbo.LOPHOCPHAN hp JOIN dbo.LHP_LCN gl ON gl.MaLHP = hp.MaLHP
                WHERE hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND gl.MaLCN = @cL1 AND hp.MaMH = @Mh2;

                IF @Mh2Ex IS NOT NULL
                    SELECT TOP 1 @LhpEx = hp.MaLHP FROM dbo.LOPHOCPHAN hp JOIN dbo.LHP_LCN gl ON gl.MaLHP = hp.MaLHP
                    WHERE hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND gl.MaLCN = @cL1 AND hp.MaMH = @Mh2Ex;

                DECLARE @PickedDay int = -1, @PickedRoom varchar(10) = NULL;
                DECLARE @TryD int = 0;

                WHILE @TryD < 6 AND @PickedDay = -1
                BEGIN
                    DECLARE @D int = CASE WHEN @TryD < 5 THEN ((@c + @nIdx + @TryD) % 5) ELSE 5 END;
                    IF @D <> @Day1 AND @D <> @Day2
                    BEGIN
                        /* Tìm 1 phòng đủ sĩ số, trống trọn cả 6 tiết trong 15 tuần */
                        SET @PickedRoom = NULL;
                        SELECT TOP (1) @PickedRoom = p.MaPhong
                        FROM dbo.PHONGHOC AS p
                        WHERE p.SucChua >= @cSiSo
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS l
                              WHERE l.MaPhong = p.MaPhong
                                AND l.NgayHoc BETWEEN DATEADD(DAY, @D, @cBD) AND DATEADD(WEEK, 14, DATEADD(DAY, @D, @cBD))
                                AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @D
                                AND l.TietBatDau <= @Tiet2KT AND @Tiet1BD <= l.TietKetThuc
                          )
                        ORDER BY
                            CASE WHEN p.LoaiPhong = N'Lý thuyết' THEN 0 ELSE 1 END,
                            p.SucChua ASC,
                            ABS(CHECKSUM(p.MaPhong + @Lhp1));

                        IF @PickedRoom IS NOT NULL
                            SET @PickedDay = @D;
                    END
                    SET @TryD += 1;
                END

                IF @PickedDay = -1
                    THROW 51098, N'Không tìm được phòng trống đủ 6 tiết/ngày.', 1;

                IF @nIdx = 1 SET @Day1 = @PickedDay;
                IF @nIdx = 2 SET @Day2 = @PickedDay;

                /* Bảo đảm GV rảnh cho @Lhp1 (Tuần 0..@W1-1, Block 1) */
                DECLARE @MaPc1 int, @Gv1 varchar(10), @Bm1 varchar(20), @Kh1 varchar(10);
                SELECT TOP 1 @MaPc1 = pc.MaPC, @Gv1 = pc.MaGV, @Bm1 = mh.MaBM, @Kh1 = bm.MaKhoa
                FROM dbo.PHANCONGGIANGDAY AS pc
                JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
                JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
                JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
                WHERE pc.MaLHP = @Lhp1 AND pc.TrangThai = N'Đã duyệt';

                IF EXISTS (
                    SELECT 1 FROM dbo.LICHGIANGDAY AS l
                    JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                    WHERE pc.MaGV = @Gv1 AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                      AND l.NgayHoc BETWEEN DATEADD(DAY, @PickedDay, @cBD) AND DATEADD(WEEK, @W1 - 1, DATEADD(DAY, @PickedDay, @cBD))
                      AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                      AND l.TietBatDau <= @Tiet1KT AND @Tiet1BD <= l.TietKetThuc
                )
                BEGIN
                    SET @Gv1 = NULL;
                    SELECT TOP (1) @Gv1 = gv.MaGV
                    FROM dbo.GIAOVIEN AS gv
                    JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                    WHERE gv.TrangThai = N'Đang giảng dạy' AND (gv.MaBM = @Bm1 OR bm.MaKhoa = @Kh1)
                      AND NOT EXISTS (
                          SELECT 1 FROM dbo.LICHGIANGDAY AS l
                          JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                          JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                          WHERE pc.MaGV = gv.MaGV AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                            AND l.NgayHoc BETWEEN DATEADD(DAY, @PickedDay, @cBD) AND DATEADD(WEEK, @W1 - 1, DATEADD(DAY, @PickedDay, @cBD))
                            AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                            AND l.TietBatDau <= @Tiet1KT AND @Tiet1BD <= l.TietKetThuc
                      )
                    ORDER BY CASE WHEN gv.MaBM = @Bm1 THEN 0 ELSE 1 END, ABS(CHECKSUM(gv.MaGV + @Lhp1));
                    IF @Gv1 IS NULL THROW 51097, N'Không tìm được giảng viên rảnh cho môn kíp chính 1.', 1;
                    UPDATE dbo.PHANCONGGIANGDAY SET MaGV = @Gv1 WHERE MaPC = @MaPc1;
                END;

                ;WITH L1Ord AS (
                    SELECT MaLich, ROW_NUMBER() OVER (ORDER BY NgayHoc, MaLich) - 1 AS w
                    FROM dbo.LICHGIANGDAY WHERE MaLHP = @Lhp1 AND TrangThai <> N'Nghỉ'
                )
                UPDATE l
                SET l.NgayHoc = DATEADD(WEEK, o.w, DATEADD(DAY, @PickedDay, @cBD)),
                    l.TietBatDau = @Tiet1BD,
                    l.TietKetThuc = @Tiet1KT,
                    l.MaPhong = @PickedRoom,
                    l.TrangThai = CASE WHEN DATEADD(WEEK, o.w, DATEADD(DAY, @PickedDay, @cBD)) < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END
                FROM dbo.LICHGIANGDAY AS l
                JOIN L1Ord AS o ON o.MaLich = l.MaLich
                WHERE o.w < @W1;

                /* Bảo đảm GV rảnh cho @Lhp2 (Tuần 0..@W2-1, Block 2) */
                DECLARE @MaPc2 int, @Gv2 varchar(10), @Bm2 varchar(20), @Kh2 varchar(10);
                SELECT TOP 1 @MaPc2 = pc.MaPC, @Gv2 = pc.MaGV, @Bm2 = mh.MaBM, @Kh2 = bm.MaKhoa
                FROM dbo.PHANCONGGIANGDAY AS pc
                JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
                JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
                JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
                WHERE pc.MaLHP = @Lhp2 AND pc.TrangThai = N'Đã duyệt';

                IF EXISTS (
                    SELECT 1 FROM dbo.LICHGIANGDAY AS l
                    JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                    WHERE pc.MaGV = @Gv2 AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                      AND l.NgayHoc BETWEEN DATEADD(DAY, @PickedDay, @cBD) AND DATEADD(WEEK, @W2 - 1, DATEADD(DAY, @PickedDay, @cBD))
                      AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                      AND l.TietBatDau <= @Tiet2KT AND @Tiet2BD <= l.TietKetThuc
                )
                BEGIN
                    SET @Gv2 = NULL;
                    SELECT TOP (1) @Gv2 = gv.MaGV
                    FROM dbo.GIAOVIEN AS gv
                    JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                    WHERE gv.TrangThai = N'Đang giảng dạy' AND (gv.MaBM = @Bm2 OR bm.MaKhoa = @Kh2)
                      AND NOT EXISTS (
                          SELECT 1 FROM dbo.LICHGIANGDAY AS l
                          JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                          JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                          WHERE pc.MaGV = gv.MaGV AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                            AND l.NgayHoc BETWEEN DATEADD(DAY, @PickedDay, @cBD) AND DATEADD(WEEK, @W2 - 1, DATEADD(DAY, @PickedDay, @cBD))
                            AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                            AND l.TietBatDau <= @Tiet2KT AND @Tiet2BD <= l.TietKetThuc
                      )
                    ORDER BY CASE WHEN gv.MaBM = @Bm2 THEN 0 ELSE 1 END, ABS(CHECKSUM(gv.MaGV + @Lhp2));
                    IF @Gv2 IS NULL THROW 51097, N'Không tìm được giảng viên rảnh cho môn kíp chính 2.', 1;
                    UPDATE dbo.PHANCONGGIANGDAY SET MaGV = @Gv2 WHERE MaPC = @MaPc2;
                END;

                ;WITH L2Ord AS (
                    SELECT MaLich, ROW_NUMBER() OVER (ORDER BY NgayHoc, MaLich) - 1 AS w
                    FROM dbo.LICHGIANGDAY WHERE MaLHP = @Lhp2 AND TrangThai <> N'Nghỉ'
                )
                UPDATE l
                SET l.NgayHoc = DATEADD(WEEK, o.w, DATEADD(DAY, @PickedDay, @cBD)),
                    l.TietBatDau = @Tiet2BD,
                    l.TietKetThuc = @Tiet2KT,
                    l.MaPhong = @PickedRoom,
                    l.TrangThai = CASE WHEN DATEADD(WEEK, o.w, DATEADD(DAY, @PickedDay, @cBD)) < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END
                FROM dbo.LICHGIANGDAY AS l
                JOIN L2Ord AS o ON o.MaLich = l.MaLich
                WHERE o.w < @W2;

                /* Nếu có môn phụ tuần 10..14 trên Block 2 của ngày 3 (20 buổi total: 5 buổi nằm ở cuối) */
                IF @LhpEx IS NOT NULL
                BEGIN
                    DECLARE @MaPcEx int, @GvEx varchar(10), @BmEx varchar(20), @KhEx varchar(10);
                    SELECT TOP 1 @MaPcEx = pc.MaPC, @GvEx = pc.MaGV, @BmEx = mh.MaBM, @KhEx = bm.MaKhoa
                    FROM dbo.PHANCONGGIANGDAY AS pc
                    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
                    JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
                    JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
                    WHERE pc.MaLHP = @LhpEx AND pc.TrangThai = N'Đã duyệt';

                    IF EXISTS (
                        SELECT 1 FROM dbo.LICHGIANGDAY AS l
                        JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                        JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                        WHERE pc.MaGV = @GvEx AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                          AND l.NgayHoc BETWEEN DATEADD(WEEK, 10, DATEADD(DAY, @PickedDay, @cBD))
                                            AND DATEADD(WEEK, 14, DATEADD(DAY, @PickedDay, @cBD))
                          AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                          AND l.TietBatDau <= @Tiet2KT AND @Tiet2BD <= l.TietKetThuc
                    )
                    BEGIN
                        SET @GvEx = NULL;
                        SELECT TOP (1) @GvEx = gv.MaGV
                        FROM dbo.GIAOVIEN AS gv
                        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
                        WHERE gv.TrangThai = N'Đang giảng dạy' AND (gv.MaBM = @BmEx OR bm.MaKhoa = @KhEx)
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS l
                              JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                              JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                              WHERE pc.MaGV = gv.MaGV AND hp.MaHK = @cHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                                AND l.NgayHoc BETWEEN DATEADD(WEEK, 10, DATEADD(DAY, @PickedDay, @cBD))
                                                  AND DATEADD(WEEK, 14, DATEADD(DAY, @PickedDay, @cBD))
                                AND ((DATEDIFF(DAY, @cBD, l.NgayHoc) % 7)) = @PickedDay
                                AND l.TietBatDau <= @Tiet2KT AND @Tiet2BD <= l.TietKetThuc
                          )
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.LICHGIANGDAY AS lOwn
                              JOIN dbo.LICHGIANGDAY AS lOther ON lOther.MaLich <> lOwn.MaLich
                               AND lOther.TrangThai <> N'Nghỉ'
                               AND lOther.NgayHoc = lOwn.NgayHoc
                               AND lOther.TietBatDau <= lOwn.TietKetThuc AND lOwn.TietBatDau <= lOther.TietKetThuc
                              JOIN dbo.PHANCONGGIANGDAY AS pcOther ON pcOther.MaPC = lOther.MaPC
                              WHERE lOwn.MaLHP = @LhpEx AND lOwn.TrangThai <> N'Nghỉ'
                                AND lOwn.NgayHoc < DATEADD(DAY, 105, @cBD)
                                AND pcOther.MaGV = gv.MaGV
                          )
                        ORDER BY CASE WHEN gv.MaBM = @BmEx THEN 0 ELSE 1 END, ABS(CHECKSUM(gv.MaGV + @LhpEx));
                        IF @GvEx IS NULL THROW 51097, N'Không tìm được giảng viên rảnh cho tiết phụ.', 1;
                        UPDATE dbo.PHANCONGGIANGDAY SET MaGV = @GvEx WHERE MaPC = @MaPcEx;
                    END;

                    ;WITH LExOrd AS (
                        SELECT MaLich, ROW_NUMBER() OVER (ORDER BY NgayHoc DESC, MaLich DESC) - 1 AS k
                        FROM dbo.LICHGIANGDAY
                        WHERE MaLHP = @LhpEx AND TrangThai <> N'Nghỉ'
                          AND NgayHoc >= DATEADD(DAY, 105, @cBD)
                    )
                    UPDATE l
                    SET l.NgayHoc = DATEADD(WEEK, 10 + o.k, DATEADD(DAY, @PickedDay, @cBD)),
                        l.TietBatDau = @Tiet2BD,
                        l.TietKetThuc = @Tiet2KT,
                        l.MaPhong = @PickedRoom,
                        l.TrangThai = CASE WHEN DATEADD(WEEK, 10 + o.k, DATEADD(DAY, @PickedDay, @cBD)) < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END
                    FROM dbo.LICHGIANGDAY AS l
                    JOIN LExOrd AS o ON o.MaLich = l.MaLich
                    WHERE o.k < 5;
                END;

                SET @nIdx += 1;
            END;

            SET @c += 1;
        END;

        PRINT N'Da ghep full 6 tiet/ngay kip chinh cho ' + CAST(@TongCum AS nvarchar(20)) + N' cum lop-ky.';
        COMMIT;
    END;

    /* 6. Xử lý idempotent mọi trùng lịch giảng viên còn sót (nếu có) */
    WHILE EXISTS (
        SELECT 1
        FROM dbo.LICHGIANGDAY a
        JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc
        JOIN dbo.PHANCONGGIANGDAY pa ON pa.MaPC = a.MaPC
        JOIN dbo.PHANCONGGIANGDAY pb ON pb.MaPC = b.MaPC AND pb.MaGV = pa.MaGV
        WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
          AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc
    )
    BEGIN
        DECLARE @FixPc int = NULL, @FixLhp varchar(15) = NULL, @FixBm varchar(20) = NULL, @FixKh varchar(10) = NULL, @FreeGv varchar(10) = NULL;
        SELECT TOP 1 @FixPc = pa.MaPC, @FixLhp = a.MaLHP, @FixBm = mh.MaBM, @FixKh = bm.MaKhoa
        FROM dbo.LICHGIANGDAY a
        JOIN dbo.LICHGIANGDAY b ON a.MaLich < b.MaLich AND a.NgayHoc = b.NgayHoc
        JOIN dbo.PHANCONGGIANGDAY pa ON pa.MaPC = a.MaPC
        JOIN dbo.PHANCONGGIANGDAY pb ON pb.MaPC = b.MaPC AND pb.MaGV = pa.MaGV
        JOIN dbo.LOPHOCPHAN hp ON hp.MaLHP = a.MaLHP
        JOIN dbo.MONHOC mh ON mh.MaMH = hp.MaMH
        JOIN dbo.BOMON bm ON bm.MaBM = mh.MaBM
        WHERE a.TrangThai <> N'Nghỉ' AND b.TrangThai <> N'Nghỉ'
          AND a.TietBatDau <= b.TietKetThuc AND b.TietBatDau <= a.TietKetThuc
        ORDER BY a.MaLHP;

        SELECT TOP 1 @FreeGv = gv.MaGV
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE gv.TrangThai = N'Đang giảng dạy'
          AND (gv.MaBM = @FixBm OR bm.MaKhoa = @FixKh)
          AND NOT EXISTS (
              SELECT 1 FROM dbo.LICHGIANGDAY AS lOwn
              JOIN dbo.LICHGIANGDAY AS lOther ON lOther.MaLich <> lOwn.MaLich
               AND lOther.TrangThai <> N'Nghỉ'
               AND lOther.NgayHoc = lOwn.NgayHoc
               AND lOther.TietBatDau <= lOwn.TietKetThuc AND lOwn.TietBatDau <= lOther.TietKetThuc
              JOIN dbo.PHANCONGGIANGDAY AS pcOther ON pcOther.MaPC = lOther.MaPC
              WHERE lOwn.MaLHP = @FixLhp AND lOwn.TrangThai <> N'Nghỉ'
                AND pcOther.MaGV = gv.MaGV
          )
        ORDER BY CASE WHEN gv.MaBM = @FixBm THEN 0 ELSE 1 END, gv.MaGV;

        IF @FreeGv IS NULL
            THROW 51097, N'Không tìm được giảng viên thay thế để khử trùng lịch.', 1;

        UPDATE dbo.PHANCONGGIANGDAY SET MaGV = @FreeGv WHERE MaPC = @FixPc;
    END;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

/* ============================================================================
   Kiểm chứng bắt buộc:
     1) SoNgayKipChinhThieu6Tiet = 0 (không có ngày học nửa buổi ở kíp chính)
     2) Số lớp & MinTC/MaxTC từng khóa
     3) BuoiTraiKipNgoaiNgoaiNguVaThucTap = 0
     4) TrungPhong = 0, TrungGV = 0, TrungLCN = 0
   ============================================================================ */
SELECT COUNT(*) AS SoNgayKipChinhThieu6Tiet
FROM (
    SELECT hp.MaHK, gl.MaLCN, l.NgayHoc, SUM(l.TietKetThuc - l.TietBatDau + 1) AS TongTietNgay
    FROM dbo.LICHGIANGDAY AS l
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = hp.MaLHP
    JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = gl.MaLCN
    WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
      AND hp.TrangThai <> N'Đã hủy'
      AND l.TrangThai <> N'Nghỉ'
      AND (CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) =
          (CASE WHEN TRY_CAST(REPLACE(lcn.KhoaHoc, 'K', '') AS int) % 2 = 0
                THEN CASE WHEN hp.MaHK = 'HK2627_2' THEN 1 ELSE 0 END
                ELSE CASE WHEN hp.MaHK = 'HK2627_2' THEN 0 ELSE 1 END END)
    GROUP BY hp.MaHK, gl.MaLCN, l.NgayHoc
    HAVING SUM(l.TietKetThuc - l.TietBatDau + 1) <> 6
) AS x;

SELECT hp.MaHK, lcn.KhoaHoc, COUNT(DISTINCT lcn.MaLCN) AS SoLop,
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
