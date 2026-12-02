SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;

/* ============================================================================
   004_ChuanHoaChuongTrinhHocVien.sql (Idempotent, UTF-8)
   Chuẩn hóa chương trình đào tạo Học viện cho HK2627_1 & HK2627_2:
     - Năm nhất (K66): đúng 17 tín chỉ / học kỳ (HK1: Điều lệnh đội ngũ,
       Kỹ thuật chiến đấu bộ binh, Giáo dục chính trị, Đại số, Giải tích 1,
       Tiếng Anh A1, Thực tập QS cơ sở 1; HK2: Chiến thuật chiến đấu tổ/tiểu đội,
       Chiến thuật trung đội, Kinh tế chính trị, Giải tích 2, Vật lý đại cương,
       Tin học đại cương, Tiếng Anh A21, Thực tập QS cơ sở 2).
     - Năm 2 (K65): 19 TC (HK1) / 20 TC (HK2).
     - Năm 3 (K64): 21 TC (HK1) / 20 TC (HK2).
     - Năm 4 (K62): 21 TC (HK1) / 19 TC (HK2).
     - Môn học trái kíp chỉ gồm Thực tập (TT%) và Tiếng Anh (NN%).
     - Không xóa dữ liệu cũ: các LHP seed cũ của HK2627_1/HK2627_2 được chuyển
       trạng thái 'Đã hủy' và lịch tương ứng chuyển 'Nghỉ'.
   ============================================================================ */

BEGIN TRY
    BEGIN TRANSACTION;

    /* 1. Lưu trữ dữ liệu seed cũ của HK2627_1 & HK2627_2 (chỉ làm 1 lần khi chưa có MTA261) */
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP LIKE 'MTA26%')
    BEGIN
        /* Dời các buổi hủy vào Chủ nhật cuối kỳ với slot duy nhất để không chiếm dụng phòng Thứ 2..Thứ 7 qua UQ_LICH_Phong_Ngay_Tiet */
        ;WITH ArchivedSlots AS (
            SELECT l.MaLich,
                   hk.NgayBatDau,
                   hk.NgayKetThuc,
                   ROW_NUMBER() OVER (PARTITION BY hp.MaHK ORDER BY l.MaLich) - 1 AS ArIdx
            FROM dbo.LICHGIANGDAY AS l
            JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
            JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
            WHERE hp.MaHK IN ('HK2627_1', 'HK2627_2')
              AND hp.MaLHP NOT LIKE 'MTA%'
        ),
        RoomsOrdered AS (
            SELECT MaPhong, ROW_NUMBER() OVER (ORDER BY MaPhong) - 1 AS RmIdx,
                   COUNT(*) OVER () AS RmCount
            FROM dbo.PHONGHOC
        )
        UPDATE l
        SET l.TrangThai = N'Nghỉ',
            l.MaPhong = r.MaPhong,
            l.NgayHoc = DATEADD(WEEK, (a.ArIdx / (r.RmCount * 12)) % 16, DATEADD(DAY, 6, a.NgayBatDau)),
            l.TietBatDau = CAST((a.ArIdx / r.RmCount) % 12 + 1 AS tinyint),
            l.TietKetThuc = CAST((a.ArIdx / r.RmCount) % 12 + 1 AS tinyint)
        FROM dbo.LICHGIANGDAY AS l
        JOIN ArchivedSlots AS a ON a.MaLich = l.MaLich
        JOIN RoomsOrdered AS r ON r.RmIdx = a.ArIdx % r.RmCount;

        UPDATE dbo.PHANCONGGIANGDAY
        SET TrangThai = N'Đã hủy'
        WHERE MaLHP IN (
            SELECT MaLHP FROM dbo.LOPHOCPHAN
            WHERE MaHK IN ('HK2627_1', 'HK2627_2') AND MaLHP NOT LIKE 'MTA%'
        )
          AND TrangThai <> N'Đã hủy';

        UPDATE dbo.LOPHOCPHAN
        SET TrangThai = N'Đã hủy'
        WHERE MaHK IN ('HK2627_1', 'HK2627_2')
          AND MaLHP NOT LIKE 'MTA%'
          AND TrangThai <> N'Đã hủy';
    END;

    /* 2. Bổ sung danh mục môn học chuẩn cấp Học viện */
    DECLARE @MonChuan TABLE (
        MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        TenMH nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
        SoTinChi tinyint NOT NULL,
        SoTietLT int NOT NULL,
        SoTietTH int NOT NULL,
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @MonChuan (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM) VALUES
        -- Năm 1 (K66) - HK1 (17 TC)
        ('QS101', N'Điều lệnh đội ngũ & Điều lệnh quản lý bộ đội', 2, 15, 30, 'CTDN'),
        ('QS102', N'Kỹ thuật chiến đấu bộ binh',                    3, 15, 30, 'QPSD'),
        ('CT101', N'Giáo dục chính trị & Triết học Mác - Lênin',   3, 45,  0, 'LLCT'),
        ('TH101', N'Đại số tuyến tính',                            3, 45,  0, 'TOAN'),
        ('TH102', N'Giải tích 1',                                  3, 45,  0, 'TOAN'),
        ('NN101', N'Tiếng Anh A1',                                 2, 30, 15, 'TA'),
        ('TT101', N'Thực tập công tác quân sự cơ sở',              1,  0, 30, 'GDQP'),
        -- Năm 1 (K66) - HK2 (17 TC)
        ('QS103', N'Chiến thuật chiến đấu tổ, tiểu đội bộ binh',   2, 15, 30, 'QPSD'),
        ('QS104', N'Chiến thuật trung đội bộ binh',                2, 15, 30, 'CHCH'),
        ('CT102', N'Kinh tế chính trị Mác - Lênin',                2, 30,  0, 'LLCT'),
        ('TH103', N'Giải tích 2',                                  3, 45,  0, 'TOAN'),
        ('VL101', N'Vật lý đại cương',                             3, 30, 15, 'VLDC'),
        ('TH104', N'Tin học đại cương & Lập trình C',              2, 15, 30, 'TOAN'),
        ('NN102', N'Tiếng Anh A21',                                2, 30, 15, 'TA'),
        ('TT102', N'Thực tập kỹ thuật quân sự cơ sở',              1,  0, 30, 'GDQP'),
        -- Năm 2 (K65) - HK1 (19 TC) & HK2 (20 TC)
        ('CT201', N'Chủ nghĩa xã hội khoa học',                    2, 30,  0, 'LLCT'),
        ('QS201', N'Công tác tham mưu tác chiến cơ sở',            2, 15, 30, 'CHCH'),
        ('TH201', N'Xác suất thống kê',                            3, 45,  0, 'TKUD'),
        ('CS201', N'Cấu trúc dữ liệu và giải thuật',               3, 30, 15, 'KHMT'),
        ('CS202', N'Kiến trúc máy tính',                           3, 30, 15, 'DT'),
        ('CS203', N'Cơ sở dữ liệu',                                3, 30, 15, 'HTTT'),
        ('NN201', N'Tiếng Anh A22',                                2, 30, 15, 'TA'),
        ('TT201', N'Thực tập cơ sở ngành',                         1,  0, 30, 'HTTT'),
        ('CT202', N'Lịch sử Đảng Cộng sản Việt Nam',               2, 30,  0, 'LLCT'),
        ('QS202', N'Bảo đảm kỹ thuật quân sự cơ sở',               2, 15, 30, 'BDKT'),
        ('CS204', N'Mạng máy tính',                                3, 30, 15, 'MMT'),
        ('CS205', N'Hệ điều hành',                                 3, 30, 15, 'KHMT'),
        ('CS206', N'Lập trình hướng đối tượng',                    3, 30, 15, 'KTPM'),
        ('CS207', N'Công nghệ phần mềm',                           3, 30, 15, 'KTPM'),
        ('NN202', N'Tiếng Anh B11',                                2, 30, 15, 'TA'),
        ('TT202', N'Thực tập cơ sở dữ liệu',                       2,  0, 45, 'HTTT'),
        -- Năm 3 (K64) & Năm 4 (K62)
        ('CT301', N'Tư tưởng Hồ Chí Minh',                         3, 45,  0, 'LLCT'),
        ('QS301', N'Đạo đức học quân sự',                          2, 30,  0, 'KHQS'),
        ('CS301', N'Đảm bảo và an toàn thông tin',                 3, 30, 15, 'MMT'),
        ('CS302', N'Phân tích và thiết kế giải thuật',             3, 30, 15, 'KHMT'),
        ('CS303', N'Hệ thống máy tính điều khiển quân sự',         3, 30, 15, 'TDH'),
        ('CS304', N'Trí tuệ nhân tạo',                             3, 30, 15, 'TGMT'),
        ('NN301', N'Tiếng Anh B12',                                2, 30, 15, 'TA'),
        ('TT301', N'Thực tập an toàn & hệ thống thông tin',        2,  0, 45, 'MMT'),
        ('CT302', N'Phương pháp nghiên cứu khoa học',              2, 30,  0, 'KHQS'),
        ('CS305', N'Phân tích thiết kế hệ thống thông tin',        3, 30, 15, 'HTTT'),
        ('CS306', N'Công nghệ Web và dịch vụ mạng',                3, 30, 15, 'KTPM'),
        ('CS307', N'Mã hóa và bảo mật dữ liệu',                    3, 30, 15, 'MMT'),
        ('CS308', N'Lập trình hệ thống nhúng',                     3, 30, 15, 'IOT'),
        ('CS309', N'Học máy ứng dụng',                             3, 30, 15, 'TGMT'),
        ('NN302', N'Tiếng Anh chuyên ngành kỹ thuật',              2, 30, 15, 'TA'),
        ('TT302', N'Thực tập kỹ thuật chuyên ngành 1',             1,  0, 30, 'KTPM'),
        ('KT401', N'Sức bền vật liệu & Bài tập lớn',               4, 45, 15, 'CHKT'),
        ('KT402', N'Nguyên lý máy & Bài tập lớn',                  3, 30, 15, 'CSTM'),
        ('KT403', N'Vật liệu học kỹ thuật',                        3, 30, 15, 'CNCT'),
        ('KT404', N'Kỹ thuật điều khiển tự động',                  3, 30, 15, 'TDH'),
        ('TT401', N'Thực tập cơ khí - điện tử',                    1,  0, 30, 'CNCT'),
        ('KT405', N'Công nghệ chế tạo thiết bị quân sự',           3, 30, 15, 'CNCT'),
        ('KT406', N'Đo lường và điều khiển bằng máy tính',         3, 30, 15, 'DLDK'),
        ('KT407', N'Xử lý số tín hiệu',                            3, 30, 15, 'XLTH'),
        ('KT408', N'Hệ thống tự động hóa chỉ huy',                 3, 30, 15, 'TDH'),
        ('KT409', N'Đồ án thiết kế kỹ thuật chuyên ngành',         2,  0, 30, 'CSTM'),
        ('TT402', N'Thực tập tại đơn vị quân đội',                 1,  0, 30, 'BDKT');

    INSERT INTO dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM)
    SELECT m.MaMH, m.TenMH, m.SoTinChi, m.SoTietLT, m.SoTietTH, m.MaBM
    FROM @MonChuan AS m
    WHERE NOT EXISTS (SELECT 1 FROM dbo.MONHOC AS x WHERE x.MaMH = m.MaMH);

    /* 3. Khung chương trình theo (KhoaHoc, MaHK) */
    DECLARE @KhungCT TABLE (
        KhoaHoc varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        Stt int NOT NULL,
        MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        LaTraiKip bit NOT NULL
    );
    INSERT INTO @KhungCT VALUES
        -- K66 HK1 (17 TC)
        ('K66','HK2627_1',1,'QS101',0),('K66','HK2627_1',2,'QS102',0),('K66','HK2627_1',3,'CT101',0),
        ('K66','HK2627_1',4,'TH101',0),('K66','HK2627_1',5,'TH102',0),('K66','HK2627_1',6,'NN101',1),('K66','HK2627_1',7,'TT101',1),
        -- K66 HK2 (17 TC)
        ('K66','HK2627_2',1,'QS103',0),('K66','HK2627_2',2,'QS104',0),('K66','HK2627_2',3,'CT102',0),
        ('K66','HK2627_2',4,'TH103',0),('K66','HK2627_2',5,'VL101',0),('K66','HK2627_2',6,'TH104',0),
        ('K66','HK2627_2',7,'NN102',1),('K66','HK2627_2',8,'TT102',1),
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
        ('K64','HK2627_2',7,'NN302',1),('K64','HK2627_2',8,'TT302',1),
        -- K62 HK1 (21 TC) & HK2 (19 TC)
        ('K62','HK2627_1',1,'CT301',0),('K62','HK2627_1',2,'QS301',0),('K62','HK2627_1',3,'KT401',0),
        ('K62','HK2627_1',4,'KT402',0),('K62','HK2627_1',5,'KT403',0),('K62','HK2627_1',6,'KT404',0),
        ('K62','HK2627_1',7,'NN301',1),('K62','HK2627_1',8,'TT401',1),
        ('K62','HK2627_2',1,'CT302',0),('K62','HK2627_2',2,'KT405',0),('K62','HK2627_2',3,'KT406',0),
        ('K62','HK2627_2',4,'KT407',0),('K62','HK2627_2',5,'KT408',0),('K62','HK2627_2',6,'KT409',0),
        ('K62','HK2627_2',7,'NN302',1),('K62','HK2627_2',8,'TT402',1);

    /* 4. Gom cặp 2 LCN (nhỏ nhất + lớn nhất trong từng khóa để tổng sĩ số luôn cân đối <= 75) */
    IF OBJECT_ID('tempdb..#LcnSorted') IS NOT NULL DROP TABLE #LcnSorted;
    SELECT KhoaHoc,
           MaLCN,
           SiSo,
           ROW_NUMBER() OVER (PARTITION BY KhoaHoc ORDER BY SiSo ASC, MaLCN ASC) AS RnAsc,
           COUNT(*) OVER (PARTITION BY KhoaHoc) AS TongKhoa
    INTO #LcnSorted
    FROM dbo.LOPCHUYENNGANH
    WHERE KhoaHoc IN ('K62', 'K64', 'K65', 'K66');

    IF OBJECT_ID('tempdb..#CumLop') IS NOT NULL DROP TABLE #CumLop;
    SELECT a.KhoaHoc,
           ROW_NUMBER() OVER (PARTITION BY a.KhoaHoc ORDER BY a.RnAsc) AS CumIdx,
           a.MaLCN AS MaLCN1,
           b.MaLCN AS MaLCN2,
           a.SiSo + ISNULL(b.SiSo, 0) AS TongSiSo
    INTO #CumLop
    FROM #LcnSorted AS a
    LEFT JOIN #LcnSorted AS b
      ON b.KhoaHoc = a.KhoaHoc
     AND b.RnAsc = a.TongKhoa - a.RnAsc + 1
     AND a.RnAsc < b.RnAsc
    WHERE a.RnAsc <= (a.TongKhoa + 1) / 2;

    /* 5. Sinh danh sách lớp học phần cần tạo */
    IF OBJECT_ID('tempdb..#KeHoachLhp') IS NOT NULL DROP TABLE #KeHoachLhp;
    SELECT ROW_NUMBER() OVER (PARTITION BY k.MaHK ORDER BY k.KhoaHoc, c.CumIdx, k.Stt) AS KySeq,
           CAST((CASE WHEN k.MaHK = 'HK2627_1' THEN 'MTA261.' ELSE 'MTA262.' END)
                + RIGHT('000' + CAST(ROW_NUMBER() OVER (PARTITION BY k.MaHK ORDER BY k.KhoaHoc, c.CumIdx, k.Stt) AS varchar(4)), 3)
                AS varchar(15)) COLLATE DATABASE_DEFAULT AS MaLHP,
           CAST(m.MaMH + N' - ' + c.MaLCN1 + ISNULL(N'+' + c.MaLCN2, N'') AS nvarchar(100)) COLLATE DATABASE_DEFAULT AS TenLop,
           k.MaHK,
           k.KhoaHoc,
           k.Stt,
           c.MaLCN1,
           c.MaLCN2,
           c.TongSiSo,
           m.MaMH,
           m.MaBM,
           bm.MaKhoa,
           ISNULL(m.TongSoTiet, m.SoTietLT + m.SoTietTH) AS TongSoTiet,
           m.SoTietTH,
           k.LaTraiKip,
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
           hk.NgayBatDau,
           hk.NgayKetThuc
    INTO #KeHoachLhp
    FROM #CumLop AS c
    JOIN @KhungCT AS k ON k.KhoaHoc = c.KhoaHoc
    JOIN dbo.MONHOC AS m ON m.MaMH = k.MaMH
    JOIN dbo.BOMON AS bm ON bm.MaBM = m.MaBM
    JOIN dbo.HOCKY AS hk ON hk.MaHK = k.MaHK;

    /* Chỉ thực thi phần chèn & xếp lịch nếu chưa tồn tại MTA261.001 */
    IF NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN WHERE MaLHP = 'MTA261.001')
    BEGIN
        INSERT INTO dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
        SELECT MaLHP, TenLop, TongSiSo, N'Đang mở', MaMH, MaHK
        FROM #KeHoachLhp;

        INSERT INTO dbo.LHP_LCN (MaLHP, MaLCN)
        SELECT MaLHP, MaLCN1 FROM #KeHoachLhp
        UNION ALL
        SELECT MaLHP, MaLCN2 FROM #KeHoachLhp WHERE MaLCN2 IS NOT NULL;

        DECLARE @TongKH int = (SELECT COUNT(*) FROM #KeHoachLhp);
        DECLARE @i int = 1;
        DECLARE @Unscheduled int = 0;

        ;WITH OrderedKH AS (
            SELECT ROW_NUMBER() OVER (ORDER BY MaHK, LaTraiKip DESC, TongSoTiet DESC, KhoaHoc, MaLHP) AS RowId, *
            FROM #KeHoachLhp
        )
        SELECT * INTO #LoopKH FROM OrderedKH;

        WHILE @i <= @TongKH
        BEGIN
            DECLARE @MaLHP varchar(15), @MaHK varchar(10), @MaMH varchar(10), @MaBM varchar(20), @MaKhoa varchar(10);
            DECLARE @TongTiet int, @SoTietTH int, @SiSoCan int, @LaTraiKip bit, @LaBuoiSang bit, @NgayBD date;
            DECLARE @MaLCN1 varchar(15), @MaLCN2 varchar(15);

            SELECT @MaLHP = MaLHP, @MaHK = MaHK, @MaMH = MaMH, @MaBM = MaBM, @MaKhoa = MaKhoa,
                   @TongTiet = TongSoTiet, @SoTietTH = SoTietTH, @SiSoCan = TongSiSo,
                   @LaTraiKip = LaTraiKip, @LaBuoiSang = LaBuoiSang, @NgayBD = NgayBatDau,
                   @MaLCN1 = MaLCN1, @MaLCN2 = MaLCN2
            FROM #LoopKH WHERE RowId = @i;

            /* Số tuần chạy chính = 10 tuần (30 tiết) hoặc 15 tuần (45/60 tiết) */
            DECLARE @StartW int = CASE WHEN @MaMH LIKE 'TT%' AND @TongTiet = 30 THEN 5 ELSE 0 END;
            DECLARE @PrimaryWeeks int = CASE WHEN @TongTiet = 30 THEN 10 ELSE 15 END;
            DECLARE @NeedExtra bit = CASE WHEN @TongTiet >= 60 THEN 1 ELSE 0 END;
            DECLARE @UuTienTH bit = CASE WHEN @MaMH LIKE 'TT%' OR @SoTietTH >= @TongTiet THEN 1 ELSE 0 END;

            DECLARE @SlotFound bit = 0;
            DECLARE @PickedDay int = 0;   -- 0=Thu2..4=Thu6
            DECLARE @PickedCa int = 0;    -- 0=Block dau, 1=Block sau
            DECLARE @PickedGV varchar(10) = NULL;
            DECLARE @PickedPhong varchar(10) = NULL;

            DECLARE @TrySlot int = 0;
            WHILE @TrySlot < 12 AND @SlotFound = 0
            BEGIN
                DECLARE @D int = CASE WHEN @TrySlot < 10 THEN ((@i + @TrySlot) % 5) ELSE 5 END;        -- T2..T6 ưu tiên, T7 dự phòng
                DECLARE @B int = CASE WHEN @TrySlot < 10 THEN (((@i / 5) + @TrySlot) % 2) ELSE (@TrySlot % 2) END;  -- Block 0 / 1 trong ca
                DECLARE @TietBD tinyint = CASE WHEN @LaBuoiSang = 1 THEN CASE WHEN @B = 0 THEN 1 ELSE 4 END
                                               ELSE CASE WHEN @B = 0 THEN 7 ELSE 10 END END;
                DECLARE @TietKT tinyint = @TietBD + 2;

                /* Kiểm tra cặp lớp (LCN1, LCN2) không trùng lịch vào (Thứ D, Tiết BD..KT) trong suốt các tuần chính */
                IF NOT EXISTS (
                    SELECT 1
                    FROM dbo.LICHGIANGDAY AS l
                    JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = l.MaLHP
                    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                    WHERE hp.MaHK = @MaHK
                      AND hp.TrangThai <> N'Đã hủy'
                      AND l.TrangThai <> N'Nghỉ'
                      AND gl.MaLCN IN (@MaLCN1, @MaLCN2)
                      AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                        AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                      AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                      AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                )
                BEGIN
                    /* Chọn giảng viên (ưu tiên đúng bộ môn, dự phòng cùng khoa) rảnh toàn bộ khung tuần */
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
                          WHERE pc.MaGV = gv.MaGV
                            AND hp.MaHK = @MaHK
                            AND hp.TrangThai <> N'Đã hủy'
                            AND l.TrangThai <> N'Nghỉ'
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
                          WHERE pc.MaGV = gv.MaGV
                            AND pc.TrangThai = N'Đã duyệt'
                            AND hp.MaHK = @MaHK
                            AND hp.TrangThai <> N'Đã hủy'
                            AND l.TrangThai <> N'Nghỉ'
                            AND l.NgayHoc BETWEEN DATEADD(WEEK, @StartW, DATEADD(DAY, @D, @NgayBD))
                                              AND DATEADD(WEEK, @StartW + @PrimaryWeeks - 1, DATEADD(DAY, @D, @NgayBD))
                            AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @D
                            AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                      )
                    ORDER BY CASE WHEN gv.MaBM = @MaBM THEN 0 ELSE 1 END, ABS(CHECKSUM(gv.MaGV + @MaLHP));

                    IF @PickedGV IS NOT NULL
                    BEGIN
                        /* Chọn phòng đủ sĩ số, rảnh toàn bộ khung tuần */
                        SET @PickedPhong = NULL;
                        SELECT TOP (1) @PickedPhong = p.MaPhong
                        FROM dbo.PHONGHOC AS p
                        WHERE p.SucChua >= @SiSoCan
                          AND NOT EXISTS (
                              SELECT 1
                              FROM dbo.LICHGIANGDAY AS l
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
                            p.SucChua ASC,
                            ABS(CHECKSUM(p.MaPhong + @MaLHP));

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
                        @NgayBuoi,
                        @PrimaryBD,
                        @PrimaryKT,
                        CASE WHEN @NgayBuoi < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END,
                        @MaLHP,
                        @PickedPhong,
                        @MaPC
                    );
                    SET @w += 1;
                END

                /* Nếu môn 60 tiết (4 TC): xếp thêm 5 tuần cuối (tuần 11..15) trên slot khác còn trống */
                IF @NeedExtra = 1
                BEGIN
                    DECLARE @ExSlot int = 0, @ExFound bit = 0;
                    WHILE @ExSlot < 12 AND @ExFound = 0
                    BEGIN
                        DECLARE @ExD int = CASE WHEN @ExSlot < 10 THEN ((@i + @ExSlot + 2) % 5) ELSE 5 END;
                        DECLARE @ExB int = CASE WHEN @ExSlot < 10 THEN (((@i / 5) + @ExSlot + 1) % 2) ELSE (@ExSlot % 2) END;
                        DECLARE @ExBD tinyint = CASE WHEN @LaBuoiSang = 1 THEN CASE WHEN @ExB = 0 THEN 1 ELSE 4 END
                                                     ELSE CASE WHEN @ExB = 0 THEN 7 ELSE 10 END END;
                        DECLARE @ExKT tinyint = @ExBD + 2;

                        IF NOT (@ExD = @PickedDay AND @ExB = @PickedCa)
                           AND NOT EXISTS (
                               SELECT 1 FROM dbo.LICHGIANGDAY AS l
                               JOIN dbo.LHP_LCN AS gl ON gl.MaLHP = l.MaLHP
                               JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                               WHERE hp.MaHK = @MaHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                                 AND gl.MaLCN IN (@MaLCN1, @MaLCN2)
                                 AND l.NgayHoc BETWEEN DATEADD(WEEK, 10, DATEADD(DAY, @ExD, @NgayBD))
                                                   AND DATEADD(WEEK, 14, DATEADD(DAY, @ExD, @NgayBD))
                                 AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @ExD
                                 AND l.TietBatDau <= @ExKT AND @ExBD <= l.TietKetThuc
                           )
                           AND NOT EXISTS (
                               SELECT 1 FROM dbo.LICHGIANGDAY AS l
                               JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
                               JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = l.MaLHP
                               WHERE pc.MaGV = @PickedGV AND hp.MaHK = @MaHK AND hp.TrangThai <> N'Đã hủy' AND l.TrangThai <> N'Nghỉ'
                                 AND l.NgayHoc BETWEEN DATEADD(WEEK, 10, DATEADD(DAY, @ExD, @NgayBD))
                                                   AND DATEADD(WEEK, 14, DATEADD(DAY, @ExD, @NgayBD))
                                 AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @ExD
                                 AND l.TietBatDau <= @ExKT AND @ExBD <= l.TietKetThuc
                           )
                        BEGIN
                            DECLARE @ExPhong varchar(10) = NULL;
                            SELECT TOP (1) @ExPhong = p.MaPhong
                            FROM dbo.PHONGHOC AS p
                            WHERE p.SucChua >= @SiSoCan
                              AND NOT EXISTS (
                                  SELECT 1 FROM dbo.LICHGIANGDAY AS l
                                  WHERE l.MaPhong = p.MaPhong
                                    AND l.NgayHoc BETWEEN DATEADD(WEEK, 10, DATEADD(DAY, @ExD, @NgayBD))
                                                      AND DATEADD(WEEK, 14, DATEADD(DAY, @ExD, @NgayBD))
                                    AND ((DATEDIFF(DAY, @NgayBD, l.NgayHoc) % 7)) = @ExD
                                    AND l.TietBatDau <= @ExKT AND @ExBD <= l.TietKetThuc
                              )
                            ORDER BY CASE WHEN p.MaPhong = @PickedPhong THEN 0 ELSE 1 END, p.SucChua ASC;

                            IF @ExPhong IS NOT NULL
                            BEGIN
                                SET @ExFound = 1;
                                DECLARE @ew int = 10;
                                WHILE @ew < 15
                                BEGIN
                                    DECLARE @ExNgay date = DATEADD(WEEK, @ew, DATEADD(DAY, @ExD, @NgayBD));
                                    INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
                                    VALUES (@ExNgay, @ExBD, @ExKT,
                                            CASE WHEN @ExNgay < CAST('2026-12-01' AS date) THEN N'Đã học' ELSE N'Bình thường' END,
                                            @MaLHP, @ExPhong, @MaPC);
                                    SET @ew += 1;
                                END
                            END
                        END
                        SET @ExSlot += 1;
                    END
                    IF @ExFound = 0 SET @Unscheduled += 1;
                END
            END
            ELSE
                SET @Unscheduled += 1;

            SET @i += 1;
        END

        PRINT N'Hoan thanh chuan hoa chuong trinh Hoc vien: ' + CAST(@TongKH AS nvarchar(20))
              + N' lop HP, chua xep duoc: ' + CAST(@Unscheduled AS nvarchar(20));
        IF @Unscheduled > 0
            THROW 51099, N'Có lớp học phần chưa xếp được lịch không xung đột.', 1;
    END
    ELSE
        PRINT N'Du lieu chuan MTA26* da ton tai, bo qua buoc tao moi (idempotent).';

    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO

/* ============================================================================
   Kiểm chứng toàn bộ chuẩn chương trình, kíp học & 0 xung đột
   ============================================================================ */
SELECT hp.MaHK,
       lcn.KhoaHoc,
       COUNT(DISTINCT lcn.MaLCN) AS SoLop,
       MIN(tc.TongTC) AS MinTC,
       MAX(tc.TongTC) AS MaxTC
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

/* Kiểm tra 100% buổi Trái kíp chỉ thuộc NN% hoặc TT% */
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

/* Kiểm tra 0 xung đột phòng / GV / LCN */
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
