SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   002_SeedMoRongKhoaBoMonGiaoVien.sql
   Mục tiêu: Mở rộng quy mô Khoa (+13 -> 25), Bộ môn (+64 -> 100),
             Giảng viên (+400 -> 580: GV182..GV581) và Người dùng (+80 -> 200).
   Đặc tính: Idempotent hoàn toàn, KHÔNG xóa hay ghi đè dữ liệu hiện có.
   Mật khẩu mặc định cho 80 tài khoản mới (ND122..ND201): 123456
   ============================================================================ */

DECLARE @HashMacDinh varchar(255) = '$2a$11$mtCgmhx4AyL3zHyi4r2YK.LUTbC76Q6IITvw.qfPpZ06nEfH9Rsh6';

BEGIN TRY
    BEGIN TRANSACTION;

    /* ========================================================================
       1. KHOA (+13 -> 25 khoa)
       ======================================================================== */
    DECLARE @KhoaMoi TABLE (
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenKhoa nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @KhoaMoi (MaKhoa, TenKhoa, DienThoai, Email)
    VALUES
        ('HKVT', N'Hàng không - Vũ trụ',                        '0243111013', 'hkvt@mta.edu.vn'),
        ('VTQS', N'Vô tuyến điện tử',                            '0243111014', 'vtqs@mta.edu.vn'),
        ('VTHL', N'Vận tải - Hậu cần kỹ thuật',                  '0243111015', 'vthl@mta.edu.vn'),
        ('NLDN', N'Năng lượng & Điện lực',                       '0243111016', 'nldn@mta.edu.vn'),
        ('YSH',  N'Kỹ thuật Y sinh',                             '0243111017', 'ysh@mta.edu.vn'),
        ('KHDL', N'Khoa học Dữ liệu & Trí tuệ nhân tạo',         '0243111018', 'khdl@mta.edu.vn'),
        ('ATTT', N'An ninh mạng & Tác chiến không gian mạng',    '0243111019', 'attt@mta.edu.vn'),
        ('CHCB', N'Chỉ huy - Tham mưu kỹ thuật',                 '0243111020', 'chcb@mta.edu.vn'),
        ('DTVK', N'Động cơ & Nhiệt kỹ thuật',                    '0243111021', 'dtvk@mta.edu.vn'),
        ('TBQS', N'Trang bị kỹ thuật tàu thủy',                  '0243111022', 'tbqs@mta.edu.vn'),
        ('CNSH', N'Công nghệ Sinh học & Thực phẩm',              '0243111023', 'cnsh@mta.edu.vn'),
        ('LUAT', N'Pháp luật & Quản lý nhà nước',                '0243111024', 'luat@mta.edu.vn'),
        ('GDTC', N'Giáo dục Thể chất & Quốc phòng',              '0243111025', 'gdtc@mta.edu.vn');

    INSERT INTO dbo.KHOA (MaKhoa, TenKhoa, DienThoai, Email)
    SELECT s.MaKhoa, s.TenKhoa, s.DienThoai, s.Email
    FROM @KhoaMoi AS s
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.KHOA AS k
        WHERE k.MaKhoa = s.MaKhoa OR k.TenKhoa = s.TenKhoa
    );

    /* ========================================================================
       2. BOMON (+64 -> 100 bộ môn: 52 bộ môn cho 13 khoa mới + 12 cho 12 khoa cũ)
       ======================================================================== */
    DECLARE @BoMonMoi TABLE (
        Stt int IDENTITY(1,1) NOT NULL,
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        TenBM nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL,
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @BoMonMoi (MaBM, TenBM, DienThoai, Email, MaKhoa)
    VALUES
        -- 52 bộ môn cho 13 khoa mới (4 bộ môn / khoa)
        ('KDH',   N'Khí động lực học',                             '0243222041', 'kdh@mta.edu.vn',   'HKVT'),
        ('DCHK',  N'Động cơ hàng không',                           '0243222042', 'dchk@mta.edu.vn',  'HKVT'),
        ('TBHK',  N'Thiết bị hàng không',                          '0243222043', 'tbhk@mta.edu.vn',  'HKVT'),
        ('DKB',   N'Điều khiển bay',                               '0243222044', 'dkb@mta.edu.vn',   'HKVT'),

        ('ANTEN', N'Kỹ thuật Anten & Truyền sóng',                 '0243222045', 'anten@mta.edu.vn', 'VTQS'),
        ('VTS',   N'Vô tuyến số & Vi ba',                          '0243222046', 'vts@mta.edu.vn',   'VTQS'),
        ('TACCH', N'Tác chiến điện tử',                            '0243222047', 'tacch@mta.edu.vn', 'VTQS'),
        ('THVT',  N'Thông tin vệ tinh',                            '0243222048', 'thvt@mta.edu.vn',  'VTQS'),

        ('VTBD',  N'Vận tải bộ & Đường sắt',                       '0243222049', 'vtbd@mta.edu.vn',  'VTHL'),
        ('QTHL',  N'Quản trị hậu cần kỹ thuật',                    '0243222050', 'qthl@mta.edu.vn',  'VTHL'),
        ('KTXD',  N'Kỹ thuật xăng dầu quân đội',                   '0243222051', 'ktxd@mta.edu.vn',  'VTHL'),
        ('QLKH',  N'Quản lý kho & Tiếp vận',                       '0243222052', 'qlkh@mta.edu.vn',  'VTHL'),

        ('HTDL',  N'Hệ thống điện lực',                            '0243222053', 'htdl@mta.edu.vn',  'NLDN'),
        ('NLTT',  N'Năng lượng tái tạo',                           '0243222054', 'nltt@mta.edu.vn',  'NLDN'),
        ('TBD',   N'Thiết bị điện & Tự động lưới',                 '0243222055', 'tbd@mta.edu.vn',   'NLDN'),
        ('CNLH',  N'Công nghệ nhiệt - điện',                       '0243222056', 'cnlh@mta.edu.vn',  'NLDN'),

        ('TBYS',  N'Thiết bị y sinh & Chẩn đoán hình ảnh',         '0243222057', 'tbys@mta.edu.vn',  'YSH'),
        ('XLTY',  N'Xử lý tín hiệu y sinh',                        '0243222058', 'xlty@mta.edu.vn',  'YSH'),
        ('VSYS',  N'Vật liệu sinh học y tế',                       '0243222059', 'vsys@mta.edu.vn',  'YSH'),
        ('HTYT',  N'Hệ thống thông tin y tế',                      '0243222060', 'htyt@mta.edu.vn',  'YSH'),

        ('HMAY',  N'Học máy & Khai phá dữ liệu',                   '0243222061', 'hmay@mta.edu.vn',  'KHDL'),
        ('DULON', N'Dữ liệu lớn & Điện toán đám mây',              '0243222062', 'dulon@mta.edu.vn', 'KHDL'),
        ('XLYNN', N'Xử lý ngôn ngữ tự nhiên',                      '0243222063', 'xlynn@mta.edu.vn', 'KHDL'),
        ('TUDAT', N'Toán ứng dụng cho Trí tuệ nhân tạo',           '0243222064', 'tudat@mta.edu.vn', 'KHDL'),

        ('BMMH',  N'Bảo mật mạng & Mã hóa',                        '0243222065', 'bmmh@mta.edu.vn',  'ATTT'),
        ('ATHT',  N'An toàn hệ điều hành & Phần mềm',              '0243222066', 'atht@mta.edu.vn',  'ATTT'),
        ('PTMD',  N'Phân tích mã độc & Điều tra số',               '0243222067', 'ptmd@mta.edu.vn',  'ATTT'),
        ('TCKM',  N'Phòng thủ không gian mạng',                    '0243222068', 'tckm@mta.edu.vn',  'ATTT'),

        ('CHCH',  N'Chỉ huy tham mưu kỹ thuật',                    '0243222069', 'chch@mta.edu.vn',  'CHCB'),
        ('QLDA',  N'Quản lý dự án công nghệ quốc phòng',           '0243222070', 'qlda@mta.edu.vn',  'CHCB'),
        ('BDKT',  N'Bảo đảm kỹ thuật tác chiến',                   '0243222071', 'bdkt@mta.edu.vn',  'CHCB'),
        ('KTQT',  N'Kỹ thuật quản trị hệ thống',                   '0243222072', 'ktqt@mta.edu.vn',  'CHCB'),

        ('DCDT',  N'Động cơ đốt trong',                            '0243222073', 'dcdt@mta.edu.vn',  'DTVK'),
        ('NDT',   N'Nhiệt động kỹ thuật & Truyền nhiệt',           '0243222074', 'ndt@mta.edu.vn',   'DTVK'),
        ('TTQL',  N'Truyền động thủy lực & Khí nén',               '0243222075', 'ttql@mta.edu.vn',  'DTVK'),
        ('NLDC',  N'Nhiên liệu & Bôi trơn động cơ',                '0243222076', 'nldc@mta.edu.vn',  'DTVK'),

        ('TKTT',  N'Thiết kế thân tàu thủy',                       '0243222077', 'tktt@mta.edu.vn',  'TBQS'),
        ('MTBD',  N'Máy tàu & Động lực biển',                      '0243222078', 'mtbd@mta.edu.vn',  'TBQS'),
        ('TDTT',  N'Tự động hóa & Điều khiển tàu thủy',            '0243222079', 'tdtt@mta.edu.vn',  'TBQS'),
        ('KTBD',  N'Kỹ thuật biển & Công trình nổi',               '0243222080', 'ktbd@mta.edu.vn',  'TBQS'),

        ('SHPT',  N'Sinh học phân tử & Di truyền',                 '0243222081', 'shpt@mta.edu.vn',  'CNSH'),
        ('CNSV',  N'Công nghệ vi sinh ứng dụng',                   '0243222082', 'cnsv@mta.edu.vn',  'CNSH'),
        ('CNTP',  N'Công nghệ bảo quản & Chế biến thực phẩm',      '0243222083', 'cntp@mta.edu.vn',  'CNSH'),
        ('ATTP',  N'An toàn thực phẩm & Kiểm định',                '0243222084', 'attp@mta.edu.vn',  'CNSH'),

        ('LHC',   N'Luật Hành chính & Hiến pháp',                  '0243222085', 'lhc@mta.edu.vn',   'LUAT'),
        ('LKT',   N'Luật Kinh tế & Hợp đồng',                      '0243222086', 'lkt@mta.edu.vn',   'LUAT'),
        ('QLNN',  N'Quản lý nhà nước & Chính sách công',           '0243222087', 'qlnn@mta.edu.vn',  'LUAT'),
        ('LQS',   N'Pháp luật quân sự & Kỷ luật',                  '0243222088', 'lqs@mta.edu.vn',   'LUAT'),

        ('TCQD',  N'Thể dục thể thao quân sự',                     '0243222089', 'tcqd@mta.edu.vn',  'GDTC'),
        ('VTT',   N'Võ chiến đấu & Thể lực',                       '0243222090', 'vtt@mta.edu.vn',   'GDTC'),
        ('QPSD',  N'Chiến thuật quân sự & Bắn súng',               '0243222091', 'qpsd@mta.edu.vn',  'GDTC'),
        ('CTDN',  N'Công tác đội ngũ & Điều lệnh',                 '0243222092', 'ctdn@mta.edu.vn',  'GDTC'),

        -- 12 bộ môn chuyên sâu bổ sung cho 12 khoa cũ
        ('DLCL',  N'Dữ liệu & Chất lượng phần mềm',                '0243222093', 'dlcl@mta.edu.vn',  'CNTT'),
        ('IOT',   N'Internet vạn vật & Nhúng',                     '0243222094', 'iot@mta.edu.vn',   'DTVT'),
        ('TKUD',  N'Thống kê ứng dụng & Tối ưu hóa',               '0243222095', 'tkud@mta.edu.vn',  'KHCB'),
        ('LOGI',  N'Logistics & Chuỗi cung ứng',                   '0243222096', 'logi@mta.edu.vn',  'KT'),
        ('TNHAT', N'Tiếng Nhật kỹ thuật',                          '0243222097', 'tnhat@mta.edu.vn', 'NN'),
        ('CNC',   N'Gia công CNC & Tự động hóa cơ khí',            '0243222098', 'cnc@mta.edu.vn',   'CK'),
        ('BIM',   N'Mô hình thông tin công trình (BIM)',           '0243222099', 'bim@mta.edu.vn',   'CT'),
        ('UAV',   N'Điều khiển phương tiện bay không người lái',   '0243222100', 'uav@mta.edu.vn',   'DK'),
        ('NANO',  N'Công nghệ Nano & Vật liệu mới',                '0243222101', 'nano@mta.edu.vn',  'HH'),
        ('PKK',   N'Vũ khí phòng không & Tên lửa tầm thấp',        '0243222102', 'pkk@mta.edu.vn',   'VK'),
        ('HTDT',  N'Hạ tầng đô thị & Công trình bảo vệ',           '0243222103', 'htdt@mta.edu.vn',  'XD'),
        ('KHQS',  N'Khoa học xã hội & Nhân văn quân sự',           '0243222104', 'khqs@mta.edu.vn',  'CTQS');

    INSERT INTO dbo.BOMON (MaBM, TenBM, DienThoai, Email, MaKhoa)
    SELECT s.MaBM, s.TenBM, s.DienThoai, s.Email, s.MaKhoa
    FROM @BoMonMoi AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BOMON AS b WHERE b.MaBM = s.MaBM);

    IF OBJECT_ID('tempdb..#AllBM100') IS NOT NULL DROP TABLE #AllBM100;
    SELECT ROW_NUMBER() OVER (ORDER BY MaKhoa, MaBM) AS BmIdx,
           MaBM, MaKhoa
    INTO #AllBM100
    FROM dbo.BOMON;
    DECLARE @TongBM int = (SELECT COUNT(*) FROM #AllBM100);

    /* ========================================================================
       3. GIAOVIEN (+400 -> 580 giảng viên: GV182..GV581)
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

    ;WITH NumsGV AS (
        SELECT TOP (400) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects
    ),
    GvSeed AS (
        SELECT n,
               CAST('GV' + RIGHT('000' + CAST(181 + n AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT AS MaGV,
               CAST(CASE WHEN n % 4 = 0 THEN N'Nữ' ELSE N'Nam' END AS nvarchar(3)) COLLATE DATABASE_DEFAULT AS GioiTinh,
               CASE
                   WHEN n <= 320 THEN bmMoi.MaBM
                   ELSE bmAll.MaBM
               END AS MaBM,
               DATEADD(DAY, (n * 211) % 13000, CAST('1964-01-01' AS date)) AS NgaySinh,
               CAST(CASE
                   WHEN n % 25 = 1 THEN N'Giáo sư'
                   WHEN n % 12 = 2 THEN N'Phó giáo sư'
                   WHEN n % 3 = 0  THEN N'Tiến sĩ'
                   WHEN n % 7 = 5  THEN N'Cử nhân'
                   ELSE N'Thạc sĩ'
               END AS nvarchar(30)) COLLATE DATABASE_DEFAULT AS HocVi,
               CAST(CASE
                   -- 1..256: bảo đảm 4 GV đầu mỗi bộ môn mới đều Đang giảng dạy
                   WHEN n <= 256 THEN N'Đang giảng dạy'
                   WHEN n % 17 = 0 THEN N'Đã nghỉ việc'
                   WHEN n % 11 = 0 THEN N'Tạm nghỉ'
                   ELSE N'Đang giảng dạy'
               END AS nvarchar(20)) COLLATE DATABASE_DEFAULT AS TrangThai
        FROM NumsGV
        LEFT JOIN @BoMonMoi AS bmMoi ON n <= 320 AND bmMoi.Stt = ((n - 1) % 64) + 1
        LEFT JOIN #AllBM100 AS bmAll ON n > 320 AND bmAll.BmIdx = ((n - 321) % @TongBM) + 1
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
           '097' + RIGHT('0000000' + CAST(1000000 + g.n * 193 AS varchar(7)), 7) AS SDT,
           g.TrangThai,
           CASE g.HocVi
               WHEN N'Giáo sư' THEN 240
               WHEN N'Phó giáo sư' THEN 255
               WHEN N'Tiến sĩ' THEN 270
               WHEN N'Thạc sĩ' THEN 300
               ELSE 330
           END AS DinhMucTiet,
           g.MaBM
    FROM GvSeed AS g
    JOIN @Ho AS h ON h.Id = ((g.n * 5 - 1) % 16) + 1
    JOIN @DemNam AS dnam ON dnam.Id = ((g.n * 7 - 1) % 12) + 1
    JOIN @DemNu AS dnu ON dnu.Id = ((g.n * 3 - 1) % 8) + 1
    JOIN @TenNam AS tnam ON tnam.Id = ((g.n * 13 - 1) % 24) + 1
    JOIN @TenNu AS tnu ON tnu.Id = ((g.n * 11 - 1) % 20) + 1
    WHERE NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN AS x WHERE x.MaGV = g.MaGV);

    /* ========================================================================
       4. NGUOIDUNG (+80 -> 200 tài khoản: 13 Trưởng khoa + 67 Giảng viên)
       ======================================================================== */
    DECLARE @TruongKhoaMoi TABLE (
        Stt int IDENTITY(1,1) NOT NULL,
        MaND varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenDangNhap varchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @TruongKhoaMoi (MaND, TenDangNhap, MaKhoa)
    VALUES
        ('ND122', 'tk.hkvt', 'HKVT'),
        ('ND123', 'tk.vtqs', 'VTQS'),
        ('ND124', 'tk.vthl', 'VTHL'),
        ('ND125', 'tk.nldn', 'NLDN'),
        ('ND126', 'tk.ysh',  'YSH'),
        ('ND127', 'tk.khdl', 'KHDL'),
        ('ND128', 'tk.attt', 'ATTT'),
        ('ND129', 'tk.chcb', 'CHCB'),
        ('ND130', 'tk.dtvk', 'DTVK'),
        ('ND131', 'tk.tbqs', 'TBQS'),
        ('ND132', 'tk.cnsh', 'CNSH'),
        ('ND133', 'tk.luat', 'LUAT'),
        ('ND134', 'tk.gdtc', 'GDTC');

    INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
    SELECT tk.MaND,
           tk.TenDangNhap,
           @HashMacDinh,
           N'Trưởng khoa',
           N'Hoạt động',
           DATEADD(DAY, -tk.Stt, CAST('2026-12-01' AS datetime)),
           pick.MaGV
    FROM @TruongKhoaMoi AS tk
    CROSS APPLY (
        SELECT TOP (1) gv.MaGV
        FROM dbo.GIAOVIEN AS gv
        JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
        WHERE bm.MaKhoa = tk.MaKhoa
          AND gv.MaGV >= 'GV182'
          AND gv.TrangThai = N'Đang giảng dạy'
          AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
        ORDER BY gv.MaGV
    ) AS pick
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.NGUOIDUNG AS nd
        WHERE nd.MaND = tk.MaND OR nd.TenDangNhap = tk.TenDangNhap
    );

    ;WITH GvMoiChuaTK AS (
        SELECT ROW_NUMBER() OVER (ORDER BY gv.MaGV) AS rn, gv.MaGV
        FROM dbo.GIAOVIEN AS gv
        WHERE gv.MaGV >= 'GV182'
          AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG AS nd WHERE nd.MaGV = gv.MaGV)
    )
    INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
    SELECT CAST('ND' + RIGHT('000' + CAST(134 + g.rn AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT,
           LOWER(g.MaGV) + '.mta',
           @HashMacDinh,
           N'Giảng viên',
           CASE WHEN g.rn IN (16, 32, 48, 64) THEN N'Bị khóa' ELSE N'Hoạt động' END,
           DATEADD(DAY, -g.rn, CAST('2026-12-01' AS datetime)),
           g.MaGV
    FROM GvMoiChuaTK AS g
    WHERE g.rn <= 67
      AND NOT EXISTS (
          SELECT 1 FROM dbo.NGUOIDUNG AS nd
          WHERE nd.MaND = CAST('ND' + RIGHT('000' + CAST(134 + g.rn AS varchar(3)), 3) AS varchar(10)) COLLATE DATABASE_DEFAULT
             OR nd.TenDangNhap = LOWER(g.MaGV) + '.mta'
      );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
