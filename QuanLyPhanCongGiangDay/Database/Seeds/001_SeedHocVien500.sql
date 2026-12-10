SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   001_SeedHocVien500.sql
   Mục tiêu: Đổ dữ liệu quy mô cấp Học viện (500 lớp học phần mới mã tiền tố HV,
             ~1.545 buổi học mới, tổng > 3.600 bản ghi trên 13 bảng nghiệp vụ).
   Đặc tính: Idempotent hoàn toàn, KHÔNG xóa hay ghi đè dữ liệu sẵn có.
   Mật khẩu mặc định cho 100 tài khoản mới (ND022..ND121): 123456
   ============================================================================ */

DECLARE @HashMacDinh varchar(255) = '$2a$11$mtCgmhx4AyL3zHyi4r2YK.LUTbC76Q6IITvw.qfPpZ06nEfH9Rsh6';

BEGIN TRY
    BEGIN TRANSACTION;

    /* ========================================================================
       1. KHOA (+7 -> 12 khoa)
       ======================================================================== */
    DECLARE @KhoaSeed TABLE (
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenKhoa nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @KhoaSeed (MaKhoa, TenKhoa, DienThoai, Email)
    VALUES
        ('CK',   N'Cơ khí',                                N'0243111006', 'cokhi@mta.edu.vn'),
        ('CT',   N'Công trình',                            N'0243111007', 'congtrinh@mta.edu.vn'),
        ('DK',   N'Điều khiển tự động',                    N'0243111008', 'dieukhien@mta.edu.vn'),
        ('HH',   N'Hóa - Lý kỹ thuật',                     N'0243111009', 'hoaly@mta.edu.vn'),
        ('VK',   N'Vũ khí',                                N'0243111010', 'vukhi@mta.edu.vn'),
        ('XD',   N'Xây dựng công trình đặc biệt',          N'0243111011', 'xaydungdb@mta.edu.vn'),
        ('CTQS', N'Công tác Đảng - Công tác Chính trị',    N'0243111012', 'ctct@mta.edu.vn');

    INSERT INTO dbo.KHOA (MaKhoa, TenKhoa, DienThoai, Email)
    SELECT s.MaKhoa, s.TenKhoa, s.DienThoai, s.Email
    FROM @KhoaSeed AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.KHOA AS k WHERE k.MaKhoa = s.MaKhoa);

    /* ========================================================================
       2. BOMON (+29 -> 36 bộ môn)
       ======================================================================== */
    DECLARE @BoMonSeed TABLE (
        Stt int IDENTITY(1,1) NOT NULL,
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        TenBM nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL,
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @BoMonSeed (MaBM, TenBM, DienThoai, Email, MaKhoa)
    VALUES
        ('KHMT',   N'Khoa học máy tính',                     '0243222011', 'khmt@mta.edu.vn',   'CNTT'),
        ('TGMT',   N'Thị giác máy tính & AI',                '0243222012', 'tgmt@mta.edu.vn',   'CNTT'),
        ('VT',     N'Kỹ thuật Viễn thông',                   '0243222013', 'vt@mta.edu.vn',     'DTVT'),
        ('XLTH',   N'Xử lý tín hiệu & Radar',                '0243222014', 'xlth@mta.edu.vn',   'DTVT'),
        ('VLDC',   N'Vật lý đại cương',                      '0243222015', 'vldc@mta.edu.vn',   'KHCB'),
        ('CHKT',   N'Cơ học kỹ thuật',                       '0243222016', 'chkt@mta.edu.vn',   'KHCB'),
        ('KTCN',   N'Kinh tế công nghiệp',                   '0243222017', 'ktcn@mta.edu.vn',   'KT'),
        ('TCKT',   N'Tài chính - Kế toán',                   '0243222018', 'tckt@mta.edu.vn',   'KT'),
        ('TNGA',   N'Tiếng Nga',                             '0243222019', 'tnga@mta.edu.vn',   'NN'),
        ('TTRUNG', N'Tiếng Trung',                           '0243222020', 'ttrung@mta.edu.vn', 'NN'),
        ('CNCT',   N'Công nghệ chế tạo máy',                 '0243222021', 'cnct@mta.edu.vn',   'CK'),
        ('OTO',    N'Xe máy công binh & Ô tô quân sự',       '0243222022', 'oto@mta.edu.vn',    'CK'),
        ('CSTM',   N'Cơ sở thiết kế máy',                    '0243222023', 'cstm@mta.edu.vn',   'CK'),
        ('XDDD',   N'Xây dựng dân dụng & công nghiệp',       '0243222024', 'xddd@mta.edu.vn',   'CT'),
        ('CDG',    N'Cầu đường & Giao thông quân sự',        '0243222025', 'cdg@mta.edu.vn',    'CT'),
        ('KTC',    N'Kết cấu công trình',                    '0243222026', 'ktc@mta.edu.vn',    'CT'),
        ('TDH',    N'Tự động hóa điều khiển',                '0243222027', 'tdh@mta.edu.vn',    'DK'),
        ('RBT',    N'Robot & Cơ điện tử',                    '0243222028', 'rbt@mta.edu.vn',    'DK'),
        ('DLDK',   N'Đo lường & Điều khiển hỏa lực',         '0243222029', 'dldk@mta.edu.vn',   'DK'),
        ('HHDC',   N'Hóa học đại cương & Vật liệu nổ',       '0243222030', 'hhdc@mta.edu.vn',   'HH'),
        ('VLKT',   N'Vật liệu kỹ thuật quân sự',             '0243222031', 'vlkt@mta.edu.vn',   'HH'),
        ('KTMT',   N'Kỹ thuật môi trường & Phòng hóa',       '0243222032', 'ktmt@mta.edu.vn',   'HH'),
        ('VKBB',   N'Vũ khí bộ binh & Pháo binh',            '0243222033', 'vkbb@mta.edu.vn',   'VK'),
        ('KTDN',   N'Kỹ thuật đạn dược & Tên lửa',           '0243222034', 'ktdn@mta.edu.vn',   'VK'),
        ('QTQS',   N'Quản trị chất lượng vũ khí',            '0243222035', 'qtqs@mta.edu.vn',   'VK'),
        ('CTN',    N'Công trình ngầm & Hầm',                 '0243222036', 'ctn@mta.edu.vn',    'XD'),
        ('DCCT',   N'Địa chất công trình & Nền móng',        '0243222037', 'dcct@mta.edu.vn',   'XD'),
        ('LLCT',   N'Lý luận chính trị',                     '0243222038', 'llct@mta.edu.vn',   'CTQS'),
        ('GDQP',   N'Giáo dục quốc phòng & Điều lệnh',       '0243222039', 'gdqp@mta.edu.vn',   'CTQS');

    INSERT INTO dbo.BOMON (MaBM, TenBM, DienThoai, Email, MaKhoa)
    SELECT s.MaBM, s.TenBM, s.DienThoai, s.Email, s.MaKhoa
    FROM @BoMonSeed AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BOMON AS b WHERE b.MaBM = s.MaBM);

    /* Danh sách đầy đủ 36 bộ môn theo thứ tự ổn định */
    IF OBJECT_ID('tempdb..#AllBM') IS NOT NULL DROP TABLE #AllBM;
    SELECT ROW_NUMBER() OVER (ORDER BY MaKhoa, MaBM) AS BmIdx,
           MaBM, TenBM, MaKhoa
    INTO #AllBM
    FROM dbo.BOMON;

    DECLARE @TongBM int = (SELECT COUNT(*) FROM #AllBM);

    /* ========================================================================
       3. HOCKY (+4 -> 9 học kỳ)
       ======================================================================== */
    DECLARE @HocKySeed TABLE (
        MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenHK nvarchar(30) COLLATE DATABASE_DEFAULT NOT NULL,
        NamHoc varchar(9) COLLATE DATABASE_DEFAULT NOT NULL,
        NgayBatDau date NOT NULL,
        NgayKetThuc date NOT NULL
    );
    INSERT INTO @HocKySeed (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc)
    VALUES
        ('HK2324_1', N'Học kỳ 1', '2023-2024', '2023-09-04', '2024-01-14'),
        ('HK2324_2', N'Học kỳ 2', '2023-2024', '2024-02-19', '2024-06-23'),
        ('HK2425_1', N'Học kỳ 1', '2024-2025', '2024-09-02', '2025-01-12'),
        ('HK2425_2', N'Học kỳ 2', '2024-2025', '2025-02-17', '2025-06-22');

    INSERT INTO dbo.HOCKY (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc)
    SELECT s.MaHK, s.TenHK, s.NamHoc, s.NgayBatDau, s.NgayKetThuc
    FROM @HocKySeed AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY AS h WHERE h.MaHK = s.MaHK);

    /* ========================================================================
       4. PHONGHOC (+50 -> 60 phòng)
       ======================================================================== */
    DECLARE @PhongSeed TABLE (
        MaPhong varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenPhong nvarchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
        SucChua int NOT NULL,
        Toa nvarchar(30) COLLATE DATABASE_DEFAULT NULL,
        LoaiPhong nvarchar(30) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @PhongSeed (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
    VALUES
        -- Tòa A (18 phòng Lý thuyết)
        ('A103', N'Phòng A103',  60, N'Tòa A', N'Lý thuyết'),
        ('A104', N'Phòng A104',  60, N'Tòa A', N'Lý thuyết'),
        ('A105', N'Phòng A105',  80, N'Tòa A', N'Lý thuyết'),
        ('A106', N'Phòng A106',  80, N'Tòa A', N'Lý thuyết'),
        ('A203', N'Phòng A203',  80, N'Tòa A', N'Lý thuyết'),
        ('A204', N'Phòng A204',  80, N'Tòa A', N'Lý thuyết'),
        ('A205', N'Phòng A205', 100, N'Tòa A', N'Lý thuyết'),
        ('A206', N'Phòng A206', 100, N'Tòa A', N'Lý thuyết'),
        ('A301', N'Phòng A301',  60, N'Tòa A', N'Lý thuyết'),
        ('A302', N'Phòng A302',  60, N'Tòa A', N'Lý thuyết'),
        ('A303', N'Phòng A303',  80, N'Tòa A', N'Lý thuyết'),
        ('A304', N'Phòng A304', 100, N'Tòa A', N'Lý thuyết'),
        ('A305', N'Phòng A305', 120, N'Tòa A', N'Lý thuyết'),
        ('A401', N'Phòng A401',  60, N'Tòa A', N'Lý thuyết'),
        ('A402', N'Phòng A402',  80, N'Tòa A', N'Lý thuyết'),
        ('A403', N'Phòng A403',  80, N'Tòa A', N'Lý thuyết'),
        ('A404', N'Phòng A404', 100, N'Tòa A', N'Lý thuyết'),
        ('A405', N'Phòng A405', 120, N'Tòa A', N'Lý thuyết'),
        -- Tòa B (14 phòng Thực hành)
        ('B104', N'Phòng máy B104', 45, N'Tòa B', N'Thực hành'),
        ('B105', N'Phòng máy B105', 50, N'Tòa B', N'Thực hành'),
        ('B106', N'Phòng máy B106', 50, N'Tòa B', N'Thực hành'),
        ('B201', N'Phòng máy B201', 45, N'Tòa B', N'Thực hành'),
        ('B202', N'Phòng máy B202', 50, N'Tòa B', N'Thực hành'),
        ('B203', N'Phòng máy B203', 50, N'Tòa B', N'Thực hành'),
        ('B204', N'Phòng máy B204', 60, N'Tòa B', N'Thực hành'),
        ('B205', N'Phòng máy B205', 60, N'Tòa B', N'Thực hành'),
        ('B206', N'Phòng máy B206', 60, N'Tòa B', N'Thực hành'),
        ('B301', N'Phòng mô phỏng B301', 45, N'Tòa B', N'Thực hành'),
        ('B302', N'Phòng mô phỏng B302', 50, N'Tòa B', N'Thực hành'),
        ('B303', N'Phòng mô phỏng B303', 50, N'Tòa B', N'Thực hành'),
        ('B304', N'Phòng mô phỏng B304', 60, N'Tòa B', N'Thực hành'),
        ('B305', N'Phòng mô phỏng B305', 60, N'Tòa B', N'Thực hành'),
        -- Tòa C (11 phòng Lab thực hành)
        ('C101', N'Phòng Lab C101', 45, N'Tòa C', N'Thực hành'),
        ('C102', N'Phòng Lab C102', 50, N'Tòa C', N'Thực hành'),
        ('C103', N'Phòng Lab C103', 50, N'Tòa C', N'Thực hành'),
        ('C104', N'Phòng Lab C104', 60, N'Tòa C', N'Thực hành'),
        ('C202', N'Phòng Lab C202', 50, N'Tòa C', N'Thực hành'),
        ('C203', N'Phòng Lab C203', 50, N'Tòa C', N'Thực hành'),
        ('C204', N'Phòng Lab C204', 60, N'Tòa C', N'Thực hành'),
        ('C205', N'Phòng Lab C205', 70, N'Tòa C', N'Thực hành'),
        ('C302', N'Phòng Lab C302', 60, N'Tòa C', N'Thực hành'),
        ('C303', N'Phòng Lab C303', 70, N'Tòa C', N'Thực hành'),
        ('C304', N'Phòng Lab C304', 70, N'Tòa C', N'Thực hành'),
        -- Tòa D (3 Hội trường)
        ('HT2',  N'Hội trường D2', 200, N'Tòa D', N'Hội trường'),
        ('HT3',  N'Hội trường D3', 180, N'Tòa D', N'Hội trường'),
        ('HT4',  N'Hội trường D4', 350, N'Tòa D', N'Hội trường'),
        -- Tòa H (4 Giảng đường lớn)
        ('H101', N'Giảng đường H101', 100, N'Tòa H', N'Lý thuyết'),
        ('H102', N'Giảng đường H102', 120, N'Tòa H', N'Lý thuyết'),
        ('H103', N'Giảng đường H103', 120, N'Tòa H', N'Lý thuyết'),
        ('H104', N'Giảng đường H104', 150, N'Tòa H', N'Lý thuyết');

    INSERT INTO dbo.PHONGHOC (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
    SELECT s.MaPhong, s.TenPhong, s.SucChua, s.Toa, s.LoaiPhong
    FROM @PhongSeed AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PHONGHOC AS p WHERE p.MaPhong = s.MaPhong);

    /* ========================================================================
       5. GIAOVIEN (+166 -> 180 giảng viên: GV016..GV181)
       ======================================================================== */
    DECLARE @Ho TABLE (Id int, Ten nvarchar(20) COLLATE DATABASE_DEFAULT);
    INSERT INTO @Ho VALUES
        (1,N'Nguyễn'),(2,N'Trần'),(3,N'Lê'),(4,N'Phạm'),(5,N'Hoàng'),(6,N'Huỳnh'),
        (7,N'Phan'),(8,N'Vũ'),(9,N'Võ'),(10,N'Đặng'),(11,N'Bùi'),(12,N'Đỗ'),
        (13,N'Hồ'),(14,N'Ngô'),(15,N'Dương'),(16,N'Lý');

    DECLARE @DemNam TABLE (Id int, Ten nvarchar(20) COLLATE DATABASE_DEFAULT);
    INSERT INTO @DemNam VALUES
        (1,N'Văn'),(2,N'Minh'),(3,N'Quốc'),(4,N'Đức'),(5,N'Hữu'),(6,N'Công'),
        (7,N'Quang'),(8,N'Tuấn'),(9,N'Xuân'),(10,N'Tiến'),(11,N'Thanh'),(12,N'Anh');

    DECLARE @DemNu TABLE (Id int, Ten nvarchar(20) COLLATE DATABASE_DEFAULT);
    INSERT INTO @DemNu VALUES
        (1,N'Thị'),(2,N'Thu'),(3,N'Ngọc'),(4,N'Thanh'),(5,N'Minh'),(6,N'Phương'),
        (7,N'Hồng'),(8,N'Kim');

    DECLARE @TenNam TABLE (Id int, Ten nvarchar(20) COLLATE DATABASE_DEFAULT);
    INSERT INTO @TenNam VALUES
        (1,N'An'),(2,N'Bình'),(3,N'Cường'),(4,N'Dũng'),(5,N'Đạt'),(6,N'Hải'),
        (7,N'Hùng'),(8,N'Huy'),(9,N'Khánh'),(10,N'Khoa'),(11,N'Long'),(12,N'Mạnh'),
        (13,N'Nam'),(14,N'Nghĩa'),(15,N'Phong'),(16,N'Phúc'),(17,N'Quân'),(18,N'Sơn'),
        (19,N'Thắng'),(20,N'Thành'),(21,N'Trung'),(22,N'Tú'),(23,N'Tuấn'),(24,N'Vinh');

    DECLARE @TenNu TABLE (Id int, Ten nvarchar(20) COLLATE DATABASE_DEFAULT);
    INSERT INTO @TenNu VALUES
        (1,N'Anh'),(2,N'Chi'),(3,N'Dung'),(4,N'Giang'),(5,N'Hà'),(6,N'Hạnh'),
        (7,N'Hoa'),(8,N'Hương'),(9,N'Lan'),(10,N'Linh'),(11,N'Mai'),(12,N'Nga'),
        (13,N'Ngọc'),(14,N'Nhung'),(15,N'Phương'),(16,N'Quỳnh'),(17,N'Thảo'),(18,N'Trang'),
        (19,N'Uyên'),(20,N'Vân');

    ;WITH Nums AS (
        SELECT TOP (166) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects
    ),
    GvRows AS (
        SELECT n,
               CAST('GV' + RIGHT('000' + CAST(n + 15 AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT AS MaGV,
               CAST(CASE WHEN n % 4 = 0 THEN N'Nữ' ELSE N'Nam' END AS nvarchar(3)) COLLATE DATABASE_DEFAULT AS GioiTinh,
               bm.MaBM,
               DATEADD(DAY, (n * 197) % 12000, CAST('1965-01-01' AS date)) AS NgaySinh,
               CAST(CASE
                   WHEN n % 20 = 1 THEN N'Giáo sư'
                   WHEN n % 10 = 2 THEN N'Phó giáo sư'
                   WHEN n % 3 = 0  THEN N'Tiến sĩ'
                   WHEN n % 5 = 4  THEN N'Cử nhân'
                   ELSE N'Thạc sĩ'
               END AS nvarchar(30)) COLLATE DATABASE_DEFAULT AS HocVi,
               CAST(CASE
                   -- 1..144: bảo đảm đúng 4 GV 'Đang giảng dạy' trên mỗi trong 36 bộ môn
                   WHEN n <= 144 THEN N'Đang giảng dạy'
                   WHEN n IN (146, 148, 150, 152, 154, 156, 158, 160, 162) THEN N'Tạm nghỉ'
                   WHEN n IN (147, 151, 155, 159, 163, 166) THEN N'Đã nghỉ việc'
                   ELSE N'Đang giảng dạy'
               END AS nvarchar(20)) COLLATE DATABASE_DEFAULT AS TrangThai
        FROM Nums
        JOIN #AllBM AS bm ON bm.BmIdx = ((n - 1) % @TongBM) + 1
    )
    INSERT INTO dbo.GIAOVIEN (MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM)
    SELECT g.MaGV,
           h.Ten + N' ' +
           CASE WHEN g.GioiTinh = N'Nữ' THEN dnu.Ten ELSE dnam.Ten END + N' ' +
           CASE WHEN g.GioiTinh = N'Nữ' THEN tnu.Ten ELSE tnam.Ten END AS HoTen,
           g.NgaySinh,
           g.GioiTinh,
           g.HocVi,
           LOWER(g.MaGV) + '@mta.edu.vn' AS Email,
           '098' + RIGHT('0000000' + CAST(1000000 + g.n * 137 AS varchar(7)), 7) AS SDT,
           g.TrangThai,
           CASE g.HocVi
               WHEN N'Giáo sư' THEN 240
               WHEN N'Phó giáo sư' THEN 255
               WHEN N'Tiến sĩ' THEN 270
               WHEN N'Thạc sĩ' THEN 300
               ELSE 330
           END AS DinhMucTiet,
           g.MaBM
    FROM GvRows AS g
    JOIN @Ho AS h ON h.Id = ((g.n * 3 - 1) % 16) + 1
    JOIN @DemNam AS dnam ON dnam.Id = ((g.n * 5 - 1) % 12) + 1
    JOIN @DemNu AS dnu ON dnu.Id = ((g.n * 7 - 1) % 8) + 1
    JOIN @TenNam AS tnam ON tnam.Id = ((g.n * 11 - 1) % 24) + 1
    JOIN @TenNu AS tnu ON tnu.Id = ((g.n * 13 - 1) % 20) + 1
    WHERE NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN AS x WHERE x.MaGV = g.MaGV);

    /* ========================================================================
       6. NGUOIDUNG (+100 -> 120 tài khoản: ND022..ND121)
       ======================================================================== */
    DECLARE @TruongKhoaSeed TABLE (
        Stt int IDENTITY(1,1) NOT NULL,
        MaND varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenDangNhap varchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @TruongKhoaSeed (MaND, TenDangNhap, MaKhoa)
    VALUES
        ('ND022', 'tk.ck',   'CK'),
        ('ND023', 'tk.ct',   'CT'),
        ('ND024', 'tk.dk',   'DK'),
        ('ND025', 'tk.hh',   'HH'),
        ('ND026', 'tk.vk',   'VK'),
        ('ND027', 'tk.xd',   'XD'),
        ('ND028', 'tk.ctqs', 'CTQS'),
        ('ND029', 'tk.dtvt', 'DTVT'),
        ('ND030', 'tk.khcb', 'KHCB'),
        ('ND031', 'tk.nn',   'NN');

    INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
    SELECT tk.MaND,
           tk.TenDangNhap,
           @HashMacDinh,
           N'Trưởng khoa',
           N'Hoạt động',
           DATEADD(DAY, -tk.Stt, CAST('2026-11-30' AS datetime)),
           pick.MaGV
    FROM @TruongKhoaSeed AS tk
    CROSS APPLY (
        SELECT TOP (1) gv.MaGV
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE bm.MaKhoa = tk.MaKhoa
          AND gv.MaGV >= 'GV016'
          AND gv.TrangThai = N'Đang giảng dạy'
          AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
        ORDER BY gv.MaGV
    ) AS pick
    WHERE NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaND = tk.MaND);

    ;WITH GvChuaCoTK AS (
        SELECT ROW_NUMBER() OVER (ORDER BY gv.MaGV) AS rn, gv.MaGV
        FROM dbo.GIAOVIEN AS gv
        WHERE gv.MaGV >= 'GV016'
          AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
    )
    INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
    SELECT 'ND' + RIGHT('000' + CAST(31 + g.rn AS varchar(3)), 3) AS MaND,
           LOWER(g.MaGV) + '.mta' AS TenDangNhap,
           @HashMacDinh,
           N'Giảng viên',
           CASE WHEN g.rn IN (15, 30, 45, 60, 75, 90) THEN N'Bị khóa' ELSE N'Hoạt động' END,
           DATEADD(DAY, -g.rn, CAST('2026-11-30' AS datetime)),
           g.MaGV
    FROM GvChuaCoTK AS g
    WHERE g.rn <= 90
      AND NOT EXISTS (
          SELECT 1 FROM dbo.NGUOIDUNG AS nd
          WHERE nd.MaND = CAST('ND' + RIGHT('000' + CAST(31 + g.rn AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT
      );

    /* ========================================================================
       7. MONHOC (+136 -> 150 môn học: MH017..MH152)
       ======================================================================== */
    DECLARE @ChuDeMon TABLE (
        Id int NOT NULL,
        TienTo nvarchar(60) COLLATE DATABASE_DEFAULT NOT NULL,
        TinChi tinyint NOT NULL,
        TietLT int NOT NULL,
        TietTH int NOT NULL
    );
    INSERT INTO @ChuDeMon VALUES
        (1, N'Cơ sở',                 3, 30, 15),
        (2, N'Kỹ thuật nâng cao',     3, 30, 30),
        (3, N'Thiết kế và ứng dụng',  4, 45, 15),
        (4, N'Chuyên đề thực hành',   2, 30, 0);

    ;WITH NumsMH AS (
        SELECT TOP (136) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects
    )
    INSERT INTO dbo.MONHOC (MaMH, TenMH, SoTinChi, SoTietLT, SoTietTH, MaBM)
    SELECT CAST('MH' + RIGHT('000' + CAST(n + 16 AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT AS MaMH,
           cd.TienTo + N' ' + bm.TenBM + N' ' + CAST(((n - 1) / @TongBM) + 1 AS nvarchar(10)) AS TenMH,
           cd.TinChi,
           cd.TietLT,
           cd.TietTH,
           bm.MaBM
    FROM NumsMH
    JOIN #AllBM AS bm ON bm.BmIdx = ((n - 1) % @TongBM) + 1
    JOIN @ChuDeMon AS cd ON cd.Id = (((n - 1) / @TongBM) % 4) + 1
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.MONHOC AS m
        WHERE m.MaMH = CAST('MH' + RIGHT('000' + CAST(n + 16 AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT
    );

    /* ========================================================================
       8. LOPCHUYENNGANH (+72 -> 80 lớp: 2 lớp/bộ môn)
       ======================================================================== */
    DECLARE @KhoaHocLop TABLE (
        KhoaHoc varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        Nhan nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        OffsetSiSo int NOT NULL
    );
    INSERT INTO @KhoaHocLop VALUES
        ('K62', N'Khóa 62', 0),
        ('K66', N'Khóa 66', 5);

    IF NOT EXISTS (SELECT 1 FROM dbo.LOPCHUYENNGANH WHERE MaLCN LIKE '%-K66')
    INSERT INTO dbo.LOPCHUYENNGANH (MaLCN, TenLCN, KhoaHoc, SiSo, MaBM)
    SELECT bm.MaBM + '-' + kh.KhoaHoc AS MaLCN,
           bm.TenBM + N' - ' + kh.Nhan AS TenLCN,
           kh.KhoaHoc,
           25 + ((bm.BmIdx * 3 + kh.OffsetSiSo) % 21) AS SiSo,
           bm.MaBM
    FROM #AllBM AS bm
    CROSS JOIN @KhoaHocLop AS kh
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.LOPCHUYENNGANH AS l
        WHERE l.MaLCN = bm.MaBM + '-' + kh.KhoaHoc
           OR l.TenLCN = bm.TenBM + N' - ' + kh.Nhan
    );

    /* ========================================================================
       9 & 10. LOPHOCPHAN (+500 -> 519) & LHP_LCN (~680 liên kết mới)
       ======================================================================== */
    IF OBJECT_ID('tempdb..#AllMH') IS NOT NULL DROP TABLE #AllMH;
    SELECT ROW_NUMBER() OVER (ORDER BY MaMH) AS MhIdx,
           MaMH, TenMH, SoTietLT, SoTietTH, ISNULL(TongSoTiet, SoTietLT + SoTietTH) AS TongSoTiet, MaBM
    INTO #AllMH
    FROM dbo.MONHOC;
    DECLARE @TongMH int = (SELECT COUNT(*) FROM #AllMH);

    IF OBJECT_ID('tempdb..#SeedLhp') IS NOT NULL DROP TABLE #SeedLhp;
    CREATE TABLE #SeedLhp (
        Seq int NOT NULL PRIMARY KEY,
        MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL UNIQUE,
        TenLop nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        SttTrongKy int NOT NULL,
        TrangThai nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        TongSoTiet int NOT NULL,
        SoTietTH int NOT NULL,
        MaLCN1 varchar(15) COLLATE DATABASE_DEFAULT NOT NULL,
        MaLCN2 varchar(15) COLLATE DATABASE_DEFAULT NULL,
        SiSoToiDa int NOT NULL,
        CoPhanCong bit NOT NULL,
        LoaiPhanCong tinyint NOT NULL -- 0=DuTiet, 1=ThieuTiet, 2=VuotTiet
    );

    DECLARE @KySpec TABLE (
        MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        Prefix varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        SoLuong int NOT NULL,
        SoMoHoacDong int NOT NULL,
        KyOrder int NOT NULL
    );
    INSERT INTO @KySpec VALUES
        ('HK2627_1', 'HV261.', 190, 180, 1),
        ('HK2627_2', 'HV262.',  90,  90, 2),
        ('HK2526_2', 'HV252.',  80,  78, 3),
        ('HK2526_1', 'HV251.',  60,  58, 4),
        ('HK2526_H', 'HV25H.',  20,  20, 5),
        ('HK2425_2', 'HV242.',  30,  29, 6),
        ('HK2425_1', 'HV241.',  30,  30, 7);

    ;WITH SoThuTu AS (
        SELECT TOP (200) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS k
        FROM sys.all_objects
    ),
    RawLhp AS (
        SELECT ROW_NUMBER() OVER (ORDER BY ks.KyOrder, s.k) AS Seq,
               CAST(ks.Prefix + RIGHT('000' + CAST(s.k AS varchar(3)), 3) AS varchar(15)) COLLATE DATABASE_DEFAULT AS MaLHP,
               ks.MaHK,
               s.k AS SttTrongKy,
               CAST(CASE
                   WHEN s.k > ks.SoMoHoacDong THEN N'Đã hủy'
                   WHEN ks.MaHK IN ('HK2627_1', 'HK2627_2') THEN N'Đang mở'
                   ELSE N'Đã đóng'
               END AS nvarchar(20)) COLLATE DATABASE_DEFAULT AS TrangThai
        FROM @KySpec AS ks
        JOIN SoThuTu AS s ON s.k <= ks.SoLuong
    )
    INSERT INTO #SeedLhp (Seq, MaLHP, TenLop, MaHK, SttTrongKy, TrangThai, MaMH, MaBM, TongSoTiet, SoTietTH, MaLCN1, MaLCN2, SiSoToiDa, CoPhanCong, LoaiPhanCong)
    SELECT r.Seq,
           r.MaLHP,
           LEFT(mh.TenMH, 68) + N' - Nhóm ' + RIGHT('000' + CAST(r.SttTrongKy AS varchar(3)), 3) + N' (' + RIGHT(r.MaHK, 4) + N')',
           r.MaHK,
           r.SttTrongKy,
           r.TrangThai,
           mh.MaMH,
           mh.MaBM,
           mh.TongSoTiet,
           mh.SoTietTH,
           lcn1.MaLCN,
           CASE WHEN r.Seq % 11 IN (1, 3, 5, 7) AND lcn2.MaLCN IS NOT NULL AND lcn2.MaLCN <> lcn1.MaLCN THEN lcn2.MaLCN ELSE NULL END AS MaLCN2,
           CASE
               WHEN (lcn1.SiSo + CASE WHEN r.Seq % 11 IN (1, 3, 5, 7) AND lcn2.MaLCN IS NOT NULL AND lcn2.MaLCN <> lcn1.MaLCN THEN lcn2.SiSo ELSE 0 END) <= 45 THEN 45
               WHEN (lcn1.SiSo + CASE WHEN r.Seq % 11 IN (1, 3, 5, 7) AND lcn2.MaLCN IS NOT NULL AND lcn2.MaLCN <> lcn1.MaLCN THEN lcn2.SiSo ELSE 0 END) <= 60 THEN 60
               WHEN (lcn1.SiSo + CASE WHEN r.Seq % 11 IN (1, 3, 5, 7) AND lcn2.MaLCN IS NOT NULL AND lcn2.MaLCN <> lcn1.MaLCN THEN lcn2.SiSo ELSE 0 END) <= 80 THEN 80
               ELSE 100
           END AS SiSoToiDa,
           CASE
               WHEN r.TrangThai = N'Đã hủy' THEN 0
               WHEN r.MaHK = 'HK2627_1' AND r.SttTrongKy BETWEEN 151 AND 180 THEN 0
               WHEN r.MaHK = 'HK2627_2' AND r.SttTrongKy BETWEEN 76 AND 90 THEN 0
               ELSE 1
           END AS CoPhanCong,
           CASE
               WHEN r.Seq % 25 IN (1, 7, 13) THEN 1 -- Thiếu tiết (~12%)
               WHEN r.Seq % 25 = 19 THEN 2          -- Vượt tiết (~4%)
               ELSE 0                               -- Đủ tiết (~84%)
           END AS LoaiPhanCong
    FROM RawLhp AS r
    JOIN #AllMH AS mh ON mh.MhIdx = ((r.Seq - 1) % @TongMH) + 1
    CROSS APPLY (
        SELECT TOP (1) l.MaLCN, l.SiSo, l.KhoaHoc
        FROM dbo.LOPCHUYENNGANH AS l
        WHERE l.MaBM = mh.MaBM
        ORDER BY CASE WHEN r.Seq % 2 = 0 THEN l.MaLCN END ASC,
                 CASE WHEN r.Seq % 2 = 1 THEN l.MaLCN END DESC
    ) AS lcn1
    OUTER APPLY (
        SELECT TOP (1) l2.MaLCN, l2.SiSo
        FROM dbo.LOPCHUYENNGANH AS l2
        WHERE l2.MaBM = mh.MaBM AND l2.KhoaHoc = lcn1.KhoaHoc AND l2.MaLCN <> lcn1.MaLCN
        ORDER BY l2.MaLCN
    ) AS lcn2;

    INSERT INTO dbo.LOPHOCPHAN (MaLHP, TenLop, SiSoToiDa, TrangThai, MaMH, MaHK)
    SELECT s.MaLHP, s.TenLop, s.SiSoToiDa, s.TrangThai, s.MaMH, s.MaHK
    FROM #SeedLhp AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN AS hp WHERE hp.MaLHP = s.MaLHP);

    INSERT INTO dbo.LHP_LCN (MaLHP, MaLCN)
    SELECT s.MaLHP, s.MaLCN1
    FROM #SeedLhp AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.LHP_LCN AS x WHERE x.MaLHP = s.MaLHP AND x.MaLCN = s.MaLCN1);

    INSERT INTO dbo.LHP_LCN (MaLHP, MaLCN)
    SELECT s.MaLHP, s.MaLCN2
    FROM #SeedLhp AS s
    WHERE s.MaLCN2 IS NOT NULL
      AND NOT EXISTS (SELECT 1 FROM dbo.LHP_LCN AS x WHERE x.MaLHP = s.MaLHP AND x.MaLCN = s.MaLCN2);

    /* ========================================================================
       11. PHANCONGGIANGDAY (~580 dòng phân công mới, idempotent)
       ======================================================================== */
    IF OBJECT_ID('tempdb..#GvActiveBM') IS NOT NULL DROP TABLE #GvActiveBM;
    SELECT MaBM,
           MaGV,
           ROW_NUMBER() OVER (PARTITION BY MaBM ORDER BY MaGV) AS GvIdx,
           COUNT(*) OVER (PARTITION BY MaBM) AS GvCount
    INTO #GvActiveBM
    FROM dbo.GIAOVIEN
    WHERE TrangThai = N'Đang giảng dạy';

    IF NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc WHERE pc.MaLHP LIKE 'HV%')
    BEGIN
        -- Giảng chính (440 dòng cho 440 LHP có CoPhanCong = 1)
        INSERT INTO dbo.PHANCONGGIANGDAY (VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, MaGV, MaLHP)
        SELECT N'Giảng chính',
               CASE
                   WHEN s.LoaiPhanCong = 1 THEN CASE WHEN s.TongSoTiet > 15 THEN s.TongSoTiet - 15 ELSE 15 END
                   WHEN s.LoaiPhanCong = 2 THEN s.TongSoTiet + 15
                   ELSE s.TongSoTiet
               END AS SoTietPhanCong,
               DATEADD(DAY, -10, hk.NgayBatDau) AS NgayPhanCong,
               N'Đã duyệt',
               gv.MaGV,
               s.MaLHP
        FROM #SeedLhp AS s
        JOIN dbo.HOCKY AS hk ON hk.MaHK = s.MaHK
        JOIN #GvActiveBM AS gv
          ON gv.MaBM = s.MaBM
         AND gv.GvIdx = ((s.Seq - 1) % gv.GvCount) + 1
        WHERE s.CoPhanCong = 1
          AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc WHERE pc.MaLHP = s.MaLHP);

        -- Trợ giảng (~110 dòng cho các lớp có SoTietTH >= 15, dùng GV khác cùng bộ môn)
        INSERT INTO dbo.PHANCONGGIANGDAY (VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, MaGV, MaLHP)
        SELECT TOP (110)
               N'Trợ giảng',
               s.SoTietTH,
               DATEADD(DAY, -9, hk.NgayBatDau),
               N'Đã duyệt',
               gvTg.MaGV,
               s.MaLHP
        FROM #SeedLhp AS s
        JOIN dbo.HOCKY AS hk ON hk.MaHK = s.MaHK
        JOIN #GvActiveBM AS gvTg
          ON gvTg.MaBM = s.MaBM
         AND gvTg.GvIdx = (s.Seq % gvTg.GvCount) + 1
        WHERE s.CoPhanCong = 1
          AND s.SoTietTH >= 15
          AND gvTg.GvCount >= 2
          AND NOT EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
              WHERE pc.MaLHP = s.MaLHP AND pc.VaiTro = N'Trợ giảng'
          )
          AND NOT EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2
              WHERE pc2.MaLHP = s.MaLHP AND pc2.MaGV = gvTg.MaGV AND pc2.TrangThai = N'Đã duyệt'
          )
        ORDER BY s.Seq;

        -- Lịch sử phân công Đã hủy (~30 dòng)
        INSERT INTO dbo.PHANCONGGIANGDAY (VaiTro, SoTietPhanCong, NgayPhanCong, TrangThai, MaGV, MaLHP)
        SELECT TOP (30)
               N'Giảng chính',
               s.TongSoTiet,
               DATEADD(DAY, -14, hk.NgayBatDau),
               N'Đã hủy',
               gvHuy.MaGV,
               s.MaLHP
        FROM #SeedLhp AS s
        JOIN dbo.HOCKY AS hk ON hk.MaHK = s.MaHK
        JOIN #GvActiveBM AS gvHuy
          ON gvHuy.MaBM = s.MaBM
         AND gvHuy.GvIdx = ((s.Seq + 1) % gvHuy.GvCount) + 1
        WHERE s.CoPhanCong = 1
          AND gvHuy.GvCount >= 3
          AND NOT EXISTS (
              SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
              WHERE pc.MaLHP = s.MaLHP AND pc.TrangThai = N'Đã hủy'
          )
        ORDER BY s.Seq;
    END

    /* ========================================================================
       12. LICHGIANGDAY (~1.545 buổi mới không trùng phòng / GV / LCN)
       ======================================================================== */
    IF OBJECT_ID('tempdb..#CaHoc') IS NOT NULL DROP TABLE #CaHoc;
    CREATE TABLE #CaHoc (CaIdx tinyint NOT NULL PRIMARY KEY, TietBD tinyint NOT NULL, TietKT tinyint NOT NULL);
    INSERT INTO #CaHoc VALUES (0, 1, 3), (1, 4, 6), (2, 7, 9), (3, 10, 12);

    IF OBJECT_ID('tempdb..#PhongCap') IS NOT NULL DROP TABLE #PhongCap;
    SELECT ROW_NUMBER() OVER (ORDER BY CASE WHEN LoaiPhong = N'Thực hành' THEN 0 ELSE 1 END, SucChua, MaPhong) AS RmIdx,
           MaPhong, SucChua, LoaiPhong
    INTO #PhongCap
    FROM dbo.PHONGHOC;

    IF OBJECT_ID('tempdb..#LhpCanXep') IS NOT NULL DROP TABLE #LhpCanXep;
    SELECT ROW_NUMBER() OVER (ORDER BY s.Seq) AS JobId,
           s.Seq,
           s.MaLHP,
           s.MaHK,
           s.SiSoToiDa,
           s.SoTietTH,
           hk.NgayBatDau,
           hk.NgayKetThuc,
           CASE WHEN s.MaHK IN ('HK2627_1', 'HK2627_2') THEN 4 ELSE 3 END AS SoBuoi,
           pcGc.MaPC AS MaPcGc,
           pcGc.MaGV AS MaGvGc,
           pcTg.MaPC AS MaPcTg,
           pcTg.MaGV AS MaGvTg
    INTO #LhpCanXep
    FROM #SeedLhp AS s
    JOIN dbo.HOCKY AS hk ON hk.MaHK = s.MaHK
    JOIN dbo.PHANCONGGIANGDAY AS pcGc
      ON pcGc.MaLHP = s.MaLHP AND pcGc.VaiTro = N'Giảng chính' AND pcGc.TrangThai = N'Đã duyệt'
    OUTER APPLY (
        SELECT TOP (1) p.MaPC, p.MaGV
        FROM dbo.PHANCONGGIANGDAY AS p
        WHERE p.MaLHP = s.MaLHP AND p.VaiTro = N'Trợ giảng' AND p.TrangThai = N'Đã duyệt'
        ORDER BY p.MaPC
    ) AS pcTg
    WHERE s.CoPhanCong = 1
      AND NOT EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY AS l WHERE l.MaLHP = s.MaLHP);

    DECLARE @MaxJob int = ISNULL((SELECT MAX(JobId) FROM #LhpCanXep), 0);
    DECLARE @Job int = 1;

    WHILE @Job <= @MaxJob
    BEGIN
        DECLARE @jSeq int, @jMaLHP varchar(15), @jMaHK varchar(10), @jSiSo int, @jTietTH int,
                @jNgayBD date, @jNgayKT date, @jSoBuoi int,
                @jMaPcGc int, @jMaGvGc varchar(10), @jMaPcTg int, @jMaGvTg varchar(10);

        SELECT @jSeq = Seq, @jMaLHP = MaLHP, @jMaHK = MaHK, @jSiSo = SiSoToiDa, @jTietTH = SoTietTH,
               @jNgayBD = NgayBatDau, @jNgayKT = NgayKetThuc, @jSoBuoi = SoBuoi,
               @jMaPcGc = MaPcGc, @jMaGvGc = MaGvGc, @jMaPcTg = MaPcTg, @jMaGvTg = MaGvTg
        FROM #LhpCanXep WHERE JobId = @Job;

        DECLARE @b int = 1;
        WHILE @b <= @jSoBuoi
        BEGIN
            -- Quyết định MaPC, MaGV và ưu tiên phòng thực hành
            DECLARE @BuoiMaPC int = @jMaPcGc;
            DECLARE @BuoiMaGV varchar(10) = @jMaGvGc;
            DECLARE @UuTienThucHanh bit = 0;

            IF @jMaPcTg IS NOT NULL AND @b = @jSoBuoi
            BEGIN
                IF @jSeq % 15 = 0
                BEGIN
                    -- Khoảng 10 buổi đồng giảng giữ MaPC = NULL (áp dụng chung cả lớp)
                    SET @BuoiMaPC = NULL;
                    SET @BuoiMaGV = NULL;
                END
                ELSE
                BEGIN
                    SET @BuoiMaPC = @jMaPcTg;
                    SET @BuoiMaGV = @jMaGvTg;
                    IF @jSiSo <= 70 SET @UuTienThucHanh = 1;
                END
            END

            -- Khung ngày mục tiêu cho từng học kỳ
            DECLARE @WinStart date = @jNgayBD;
            DECLARE @WinSpan int = DATEDIFF(DAY, @jNgayBD, @jNgayKT);
            IF @jMaHK = 'HK2627_1'
            BEGIN
                IF @b <= 2
                BEGIN
                    -- Phủ dày tuần hiện tại 2026-11-30..2026-12-12
                    SET @WinStart = CAST('2026-11-30' AS date);
                    SET @WinSpan = 14;
                END
                ELSE
                BEGIN
                    SET @WinStart = CAST('2026-11-16' AS date);
                    SET @WinSpan = DATEDIFF(DAY, @WinStart, @jNgayKT);
                END
            END
            ELSE IF @WinSpan > 90
            BEGIN
                SET @WinStart = DATEADD(DAY, 14, @jNgayBD);
                SET @WinSpan = DATEDIFF(DAY, @WinStart, @jNgayKT) - 7;
            END
            IF @WinSpan < 7 SET @WinSpan = DATEDIFF(DAY, @jNgayBD, @jNgayKT);

            DECLARE @BaseOffset int = ((@jSeq * 7 + @b * 3) % (@WinSpan + 1));
            DECLARE @Found bit = 0;
            DECLARE @TryDay int = 0;

            WHILE @TryDay <= @WinSpan AND @Found = 0
            BEGIN
                DECLARE @CandDate date = DATEADD(DAY, (@BaseOffset + @TryDay) % (@WinSpan + 1), @WinStart);
                -- Tránh Chủ nhật bất kể @@DATEFIRST
                IF @CandDate BETWEEN @jNgayBD AND @jNgayKT
                   AND ((DATEDIFF(DAY, '1900-01-01', @CandDate) % 7) + 7) % 7 <> 6
                BEGIN
                    DECLARE @TrangThaiBuoi nvarchar(50) =
                        CASE
                            WHEN (@jSeq + @b) % 33 = 0 THEN N'Nghỉ'
                            WHEN @CandDate < CAST('2026-11-30' AS date) THEN N'Đã học'
                            ELSE N'Bình thường'
                        END;

                    DECLARE @TryCa int = 0;
                    WHILE @TryCa < 4 AND @Found = 0
                    BEGIN
                        DECLARE @CaId tinyint = (@jSeq + @b + @TryCa) % 4;
                        DECLARE @TietBD tinyint, @TietKT tinyint;
                        SELECT @TietBD = TietBD, @TietKT = TietKT FROM #CaHoc WHERE CaIdx = @CaId;

                        -- Kiểm tra giảng viên & lớp chuyên ngành trước (không phụ thuộc phòng)
                        DECLARE @ConflictGvLcn bit = 0;
                        IF @TrangThaiBuoi <> N'Nghỉ'
                        BEGIN
                            IF EXISTS (
                                SELECT 1
                                FROM dbo.LICHGIANGDAY AS l
                                JOIN dbo.PHANCONGGIANGDAY AS pcL
                                  ON (l.MaPC IS NOT NULL AND pcL.MaPC = l.MaPC)
                                  OR (l.MaPC IS NULL AND pcL.MaLHP = l.MaLHP AND pcL.TrangThai = N'Đã duyệt')
                                WHERE l.NgayHoc = @CandDate
                                  AND l.TrangThai <> N'Nghỉ'
                                  AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                                  AND (
                                      (@BuoiMaPC IS NOT NULL AND pcL.MaGV = @BuoiMaGV)
                                      OR (@BuoiMaPC IS NULL AND pcL.MaGV IN (
                                          SELECT pThis.MaGV FROM dbo.PHANCONGGIANGDAY AS pThis
                                          WHERE pThis.MaLHP = @jMaLHP AND pThis.TrangThai = N'Đã duyệt'
                                      ))
                                  )
                            )
                                SET @ConflictGvLcn = 1;

                            IF @ConflictGvLcn = 0 AND EXISTS (
                                SELECT 1
                                FROM dbo.LICHGIANGDAY AS l
                                JOIN dbo.LHP_LCN AS ll1 ON ll1.MaLHP = l.MaLHP
                                JOIN dbo.LHP_LCN AS ll2 ON ll2.MaLCN = ll1.MaLCN
                                WHERE ll2.MaLHP = @jMaLHP
                                  AND l.NgayHoc = @CandDate
                                  AND l.TrangThai <> N'Nghỉ'
                                  AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc
                            )
                                SET @ConflictGvLcn = 1;
                        END

                        IF @ConflictGvLcn = 0
                        BEGIN
                            DECLARE @CandPhong varchar(10) = NULL;
                            SELECT TOP (1) @CandPhong = r.MaPhong
                            FROM #PhongCap AS r
                            WHERE r.SucChua >= @jSiSo
                              AND NOT EXISTS (
                                  SELECT 1
                                  FROM dbo.LICHGIANGDAY AS l
                                  WHERE l.MaPhong = r.MaPhong
                                    AND l.NgayHoc = @CandDate
                                    AND (
                                        l.TietBatDau = @TietBD
                                        OR (@TrangThaiBuoi <> N'Nghỉ' AND l.TrangThai <> N'Nghỉ'
                                            AND l.TietBatDau <= @TietKT AND @TietBD <= l.TietKetThuc)
                                    )
                              )
                            ORDER BY
                                CASE
                                    WHEN @UuTienThucHanh = 1 AND r.LoaiPhong = N'Thực hành' THEN 0
                                    WHEN @UuTienThucHanh = 0 AND r.LoaiPhong <> N'Thực hành' THEN 0
                                    ELSE 1
                                END,
                                r.SucChua ASC,
                                (r.RmIdx + @jSeq) % 60 ASC;

                            IF @CandPhong IS NOT NULL
                            BEGIN
                                INSERT INTO dbo.LICHGIANGDAY (NgayHoc, TietBatDau, TietKetThuc, TrangThai, MaLHP, MaPhong, MaPC)
                                VALUES (@CandDate, @TietBD, @TietKT, @TrangThaiBuoi, @jMaLHP, @CandPhong, @BuoiMaPC);
                                SET @Found = 1;
                            END
                        END

                        SET @TryCa += 1;
                    END
                END
                SET @TryDay += 1;
            END

            SET @b += 1;
        END

        SET @Job += 1;
    END

    /* ========================================================================
       13. NHATKY_HETHONG (+120 bản ghi nhật ký 30 ngày gần nhất)
       ======================================================================== */
    IF NOT EXISTS (SELECT 1 FROM dbo.NHATKY_HETHONG WHERE MaDoiTuong LIKE N'HV%')
    BEGIN
        ;WITH NkNums AS (
            SELECT TOP (120) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
            FROM sys.all_objects
        )
        INSERT INTO dbo.NHATKY_HETHONG (ThoiGian, MaND, TenDangNhap, HanhDong, DoiTuong, MaDoiTuong, ChiTiet)
        SELECT DATEADD(MINUTE, -(n * 340), CAST('2026-11-30 17:30:00' AS datetime2(0))),
               nd.MaND,
               nd.TenDangNhap,
               CASE n % 7
                   WHEN 0 THEN N'Đăng nhập'
                   WHEN 1 THEN N'Thêm phân công'
                   WHEN 2 THEN N'Cập nhật phân công'
                   WHEN 3 THEN N'Thêm lịch giảng dạy'
                   WHEN 4 THEN N'Import danh mục'
                   WHEN 5 THEN N'Đổi mật khẩu'
                   ELSE N'Cập nhật trạng thái'
               END,
               CASE n % 5
                   WHEN 0 THEN N'Tài khoản'
                   WHEN 1 THEN N'Phân công'
                   WHEN 2 THEN N'Lịch giảng dạy'
                   WHEN 3 THEN N'Danh mục'
                   ELSE N'Lớp học phần'
               END,
               CASE WHEN n % 5 = 0 THEN nd.MaND
                    ELSE 'HV261.' + RIGHT('000' + CAST(((n - 1) % 150) + 1 AS varchar(3)), 3)
               END,
               N'Ghi nhận thao tác nghiệp vụ quy mô Học viện #' + CAST(n AS nvarchar(10))
        FROM NkNums
        CROSS APPLY (
            SELECT TOP (1) u.MaND, u.TenDangNhap
            FROM dbo.NGUOIDUNG AS u
            WHERE u.TrangThai = N'Hoạt động'
            ORDER BY CASE WHEN n % 3 = 0 AND u.MaND = 'ND001' THEN 0 ELSE 1 END,
                     (ABS(CHECKSUM(u.MaND)) + n) % 120
        ) AS nd;
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
