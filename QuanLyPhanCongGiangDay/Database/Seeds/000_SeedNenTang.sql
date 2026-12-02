SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   000_SeedNenTang.sql
   Mục tiêu: Khởi tạo dữ liệu nền tảng tối thiểu (5 khoa gốc, 7 bộ môn gốc,
             5 học kỳ gốc, 10 phòng học gốc, 14 giảng viên gốc và tài khoản
             admin + tài khoản mẫu ban đầu) để có thể dựng mới hoàn toàn DB
             trắng bằng bộ script Seeds/000..010 mà không phụ thuộc bản sao lưu.
   Đặc tính: Idempotent hoàn toàn (chỉ chèn khi chưa tồn tại).
   Tài khoản mặc định:
     - admin / admin (Admin, mật khẩu đã băm BCrypt)
     - Các tài khoản mẫu khác: mật khẩu mặc định 123456 (BCrypt)
   ============================================================================ */

DECLARE @HashAdmin varchar(255) = '$2a$11$U6kR2aa3kPYv3b/qzRZjke/WlDukRydAy66f0l4WodmycbNtMiZJi';
DECLARE @HashMacDinh varchar(255) = '$2a$11$mtCgmhx4AyL3zHyi4r2YK.LUTbC76Q6IITvw.qfPpZ06nEfH9Rsh6';

BEGIN TRY
    BEGIN TRANSACTION;

    /* 1. KHOA gốc (5 khoa) */
    DECLARE @KhoaGoc TABLE (
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenKhoa nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @KhoaGoc (MaKhoa, TenKhoa, DienThoai, Email)
    VALUES
        ('CNTT', N'Công nghệ thông tin',  '0243111001', 'cntt@qlgd.edu.vn'),
        ('KT',   N'Kinh tế',              '0243111002', 'kinhte@qlgd.edu.vn'),
        ('NN',   N'Ngoại ngữ',            '0243111003', 'ngoaingu@qlgd.edu.vn'),
        ('DTVT', N'Điện tử - Viễn thông', '0243111004', 'dtvt@qlgd.edu.vn'),
        ('KHCB', N'Khoa học cơ bản',      '0243111005', 'khcb@qlgd.edu.vn');

    INSERT INTO dbo.KHOA (MaKhoa, TenKhoa, DienThoai, Email)
    SELECT s.MaKhoa, s.TenKhoa, s.DienThoai, s.Email
    FROM @KhoaGoc AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.KHOA AS k WHERE k.MaKhoa = s.MaKhoa);

    /* 2. BOMON gốc (7 bộ môn) */
    DECLARE @BoMonGoc TABLE (
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        TenBM nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        DienThoai varchar(15) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NULL,
        MaKhoa varchar(10) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @BoMonGoc (MaBM, TenBM, DienThoai, Email, MaKhoa)
    VALUES
        ('HTTT', N'Hệ thống thông tin',          '0243222001', 'httt@qlgd.edu.vn',     'CNTT'),
        ('KTPM', N'Kỹ thuật phần mềm',           '0243222002', 'ktpm@qlgd.edu.vn',     'CNTT'),
        ('MMT',  N'Mạng máy tính và An toàn TT', '0243222003', 'mmt@qlgd.edu.vn',      'CNTT'),
        ('QTKD', N'Quản trị kinh doanh',         '0243222005', 'qtkd@qlgd.edu.vn',     'KT'),
        ('TA',   N'Tiếng Anh',                   '0243222006', 'tienganh@qlgd.edu.vn', 'NN'),
        ('DT',   N'Điện tử',                     '0243222007', 'dientu@qlgd.edu.vn',   'DTVT'),
        ('TOAN', N'Toán - Tin cơ sở',            '0243222008', 'toan@qlgd.edu.vn',     'KHCB');

    INSERT INTO dbo.BOMON (MaBM, TenBM, DienThoai, Email, MaKhoa)
    SELECT s.MaBM, s.TenBM, s.DienThoai, s.Email, s.MaKhoa
    FROM @BoMonGoc AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.BOMON AS b WHERE b.MaBM = s.MaBM);

    /* 3. HOCKY gốc (5 học kỳ) */
    DECLARE @HocKyGoc TABLE (
        MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenHK nvarchar(30) COLLATE DATABASE_DEFAULT NOT NULL,
        NamHoc varchar(9) COLLATE DATABASE_DEFAULT NOT NULL,
        NgayBatDau date NOT NULL,
        NgayKetThuc date NOT NULL
    );
    INSERT INTO @HocKyGoc (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc)
    VALUES
        ('HK2526_1', N'Học kỳ 1',  '2025-2026', '2025-09-01', '2026-01-11'),
        ('HK2526_2', N'Học kỳ 2',  '2025-2026', '2026-02-09', '2026-06-14'),
        ('HK2526_H', N'Học kỳ hè', '2025-2026', '2026-06-22', '2026-08-09'),
        ('HK2627_1', N'Học kỳ 1',  '2026-2027', '2026-09-07', '2027-01-17'),
        ('HK2627_2', N'Học kỳ 2',  '2026-2027', '2027-02-08', '2027-06-13');

    INSERT INTO dbo.HOCKY (MaHK, TenHK, NamHoc, NgayBatDau, NgayKetThuc)
    SELECT s.MaHK, s.TenHK, s.NamHoc, s.NgayBatDau, s.NgayKetThuc
    FROM @HocKyGoc AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY AS h WHERE h.MaHK = s.MaHK);

    /* 4. PHONGHOC gốc & cụm giảng đường Học viện (40 phòng, kết hợp 50 phòng ở 001 = 90 phòng) */
    DECLARE @PhongGoc TABLE (
        MaPhong varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenPhong nvarchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
        SucChua int NOT NULL,
        Toa nvarchar(30) COLLATE DATABASE_DEFAULT NULL,
        LoaiPhong nvarchar(30) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @PhongGoc (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
    VALUES
        ('A101',    N'Phòng A101',             60,  N'Tòa A',      N'Lý thuyết'),
        ('A102',    N'Phòng A102',             60,  N'Tòa A',      N'Lý thuyết'),
        ('A201',    N'Phòng A201',             100, N'Tòa A',      N'Lý thuyết'),
        ('A202',    N'Phòng A202',             80,  N'Tòa A',      N'Lý thuyết'),
        ('B101',    N'Phòng máy B101',         40,  N'Tòa B',      N'Thực hành'),
        ('B102',    N'Phòng máy B102',         40,  N'Tòa B',      N'Thực hành'),
        ('B103',    N'Phòng máy B103',         45,  N'Tòa B',      N'Thực hành'),
        ('C201',    N'Phòng Lab điện tử C201', 40,  N'Tòa C',      N'Thực hành'),
        ('C301',    N'Phòng C301',             70,  N'Tòa C',      N'Lý thuyết'),
        ('HT1',     N'Hội trường lớn',         300, N'Tòa D',      N'Hội trường'),
        ('H3-212',  N'Giảng đường H3-212',     90,  N'Khu H3',     N'Lý thuyết'),
        ('H3-404',  N'Giảng đường H3-404',     90,  N'Khu H3',     N'Lý thuyết'),
        ('H3-405',  N'Giảng đường H3-405',     90,  N'Khu H3',     N'Lý thuyết'),
        ('H3-408',  N'Giảng đường H3-408',     100, N'Khu H3',     N'Lý thuyết'),
        ('H3-501',  N'Giảng đường H3-501',     90,  N'Khu H3',     N'Lý thuyết'),
        ('H3-504',  N'Giảng đường H3-504',     100, N'Khu H3',     N'Lý thuyết'),
        ('H3-505',  N'Giảng đường H3-505',     100, N'Khu H3',     N'Lý thuyết'),
        ('H3-512',  N'Giảng đường H3-512',     120, N'Khu H3',     N'Lý thuyết'),
        ('H5-407',  N'Giảng đường H5-407',     100, N'Khu H5',     N'Lý thuyết'),
        ('H5-408',  N'Giảng đường H5-408',     100, N'Khu H5',     N'Lý thuyết'),
        ('H5-413',  N'Giảng đường H5-413',     100, N'Khu H5',     N'Lý thuyết'),
        ('H5-504',  N'Giảng đường H5-504',     120, N'Khu H5',     N'Lý thuyết'),
        ('H5-508',  N'Giảng đường H5-508',     100, N'Khu H5',     N'Lý thuyết'),
        ('H5-511',  N'Giảng đường H5-511',     120, N'Khu H5',     N'Lý thuyết'),
        ('H7-102',  N'Giảng đường H7-102',     80,  N'Khu H7',     N'Lý thuyết'),
        ('H7-104',  N'Giảng đường H7-104',     80,  N'Khu H7',     N'Lý thuyết'),
        ('H7-106',  N'Giảng đường H7-106',     80,  N'Khu H7',     N'Lý thuyết'),
        ('H9-204',  N'Giảng đường H9-204',     150, N'Khu H9',     N'Lý thuyết'),
        ('H9-206',  N'Giảng đường H9-206',     100, N'Khu H9',     N'Lý thuyết'),
        ('H9-303',  N'Giảng đường H9-303',     100, N'Khu H9',     N'Lý thuyết'),
        ('S11-223', N'Giảng đường S11-223',    100, N'Nhà S11',    N'Lý thuyết'),
        ('S11-318', N'Phòng TH S11-318',       80,  N'Nhà S11',    N'Thực hành'),
        ('S11-518', N'Phòng TH S11-518',       80,  N'Nhà S11',    N'Thực hành'),
        ('S11-523', N'Giảng đường S11-523',    90,  N'Nhà S11',    N'Lý thuyết'),
        ('S6-206',  N'Giảng đường S6-206',     80,  N'Nhà S6',     N'Lý thuyết'),
        ('S6-401',  N'Giảng đường S6-401',     90,  N'Nhà S6',     N'Lý thuyết'),
        ('S6-412',  N'Phòng máy S6-412',       80,  N'Nhà S6',     N'Thực hành'),
        ('S6-414',  N'Phòng máy S6-414',       80,  N'Nhà S6',     N'Thực hành'),
        ('S6-523',  N'Phòng máy S6-523',       80,  N'Nhà S6',     N'Thực hành'),
        ('T125-TH', N'Xưởng thực tập T125',    80,  N'Xưởng T125', N'Thực hành');

    INSERT INTO dbo.PHONGHOC (MaPhong, TenPhong, SucChua, Toa, LoaiPhong)
    SELECT s.MaPhong, s.TenPhong, s.SucChua, s.Toa, s.LoaiPhong
    FROM @PhongGoc AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PHONGHOC AS p WHERE p.MaPhong = s.MaPhong);

    /* 5. GIAOVIEN gốc (14 giáo viên GV001..GV015) */
    DECLARE @GiaoVienGoc TABLE (
        MaGV varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        HoTen nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        NgaySinh date NOT NULL,
        GioiTinh nvarchar(3) COLLATE DATABASE_DEFAULT NULL,
        HocVi nvarchar(30) COLLATE DATABASE_DEFAULT NULL,
        Email varchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
        SDT varchar(15) COLLATE DATABASE_DEFAULT NULL,
        TrangThai nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        DinhMucTiet int NOT NULL,
        MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL
    );
    INSERT INTO @GiaoVienGoc (MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM)
    VALUES
        ('GV001', N'Nguyễn Văn An',    '1980-03-15', N'Nam', N'Tiến sĩ',  'an.nv@qlgd.edu.vn',    '0901000001', N'Đang giảng dạy', 270, 'HTTT'),
        ('GV002', N'Trần Thị Bình',    '1985-07-22', N'Nữ',  N'Thạc sĩ',  'binh.tt@qlgd.edu.vn',  '0901000002', N'Đang giảng dạy', 300, 'HTTT'),
        ('GV003', N'Lê Minh Châu',     '1982-11-05', N'Nam', N'Tiến sĩ',  'chau.lm@qlgd.edu.vn',  '0901000003', N'Đang giảng dạy', 270, 'KTPM'),
        ('GV004', N'Phạm Thu Dung',    '1990-01-30', N'Nữ',  N'Thạc sĩ',  'dung.pt@qlgd.edu.vn',  '0901000004', N'Đang giảng dạy', 300, 'KTPM'),
        ('GV005', N'Hoàng Đức Em',     '1978-09-12', N'Nam', N'Tiến sĩ',  'em.hd@qlgd.edu.vn',    '0901000005', N'Đang giảng dạy', 270, 'MMT'),
        ('GV006', N'Vũ Thị Giang',     '1988-04-18', N'Nữ',  N'Thạc sĩ',  'giang.vt@qlgd.edu.vn', '0901000006', N'Đang giảng dạy', 300, 'MMT'),
        ('GV007', N'Đặng Quốc Hùng',   '1975-12-02', N'Nam', N'Tiến sĩ',  'hung.dq@qlgd.edu.vn',  '0901000007', N'Đang giảng dạy', 270, 'DT'),
        ('GV009', N'Ngô Văn Kiên',     '1979-02-14', N'Nam', N'Tiến sĩ',  'kien.nv@qlgd.edu.vn',  '0901000009', N'Đang giảng dạy', 270, 'QTKD'),
        ('GV010', N'Đỗ Thị Mai',       '1991-08-09', N'Nữ',  N'Thạc sĩ',  'mai.dt@qlgd.edu.vn',   '0901000010', N'Đang giảng dạy', 330, 'TA'),
        ('GV011', N'Phan Văn Nam',     '1983-10-27', N'Nam', N'Tiến sĩ',  'nam.pv@qlgd.edu.vn',   '0901000011', N'Tạm nghỉ',       270, 'DT'),
        ('GV012', N'Lý Thị Oanh',      '1987-05-03', N'Nữ',  N'Thạc sĩ',  'oanh.lt@qlgd.edu.vn',  '0901000012', N'Đang giảng dạy', 300, 'TOAN'),
        ('GV013', N'Trịnh Quang Phúc', '1981-12-19', N'Nam', N'Tiến sĩ',  'phuc.tq@qlgd.edu.vn',  '0901000013', N'Đang giảng dạy', 270, 'TOAN'),
        ('GV014', N'Nguyễn Thị Quỳnh', '1993-03-08', N'Nữ',  N'Cử nhân',  'quynh.nt@qlgd.edu.vn', '0901000014', N'Đã nghỉ việc',   330, 'TA'),
        ('GV015', N'Mai Văn Sơn',      '1984-09-30', N'Nam', N'Thạc sĩ',  'son.mv@qlgd.edu.vn',   '0901000015', N'Đang giảng dạy', 300, 'QTKD');

    INSERT INTO dbo.GIAOVIEN (MaGV, HoTen, NgaySinh, GioiTinh, HocVi, Email, SDT, TrangThai, DinhMucTiet, MaBM)
    SELECT s.MaGV, s.HoTen, s.NgaySinh, s.GioiTinh, s.HocVi, s.Email, s.SDT, s.TrangThai, s.DinhMucTiet, s.MaBM
    FROM @GiaoVienGoc AS s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.GIAOVIEN AS g WHERE g.MaGV = s.MaGV);

    /* 6. NGUOIDUNG gốc (Admin + tài khoản mẫu cơ sở) */
    DECLARE @NguoiDungGoc TABLE (
        MaND varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
        TenDangNhap varchar(50) COLLATE DATABASE_DEFAULT NOT NULL,
        MatKhau varchar(255) COLLATE DATABASE_DEFAULT NOT NULL,
        VaiTro nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        TrangThai nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
        MaGV varchar(10) COLLATE DATABASE_DEFAULT NULL
    );
    INSERT INTO @NguoiDungGoc (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, MaGV)
    VALUES
        ('ND001', 'admin',    @HashAdmin,   N'Admin',            N'Hoạt động', NULL),
        ('ND003', 'an.nv',    @HashMacDinh, N'Trưởng khoa',      N'Hoạt động', 'GV001'),
        ('ND004', 'binh.tt',  @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV002'),
        ('ND005', 'chau.lm',  @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV003'),
        ('ND006', 'dung.pt',  @HashMacDinh, N'Giảng viên',       N'Hoạt động', 'GV004'),
        ('ND007', 'em.hq',    @HashMacDinh, N'Trưởng khoa',      N'Hoạt động', 'GV005'),
        ('ND013', 'giang.vt', @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV006'),
        ('ND014', 'hung.dq',  @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV007'),
        ('ND015', 'kien.nv',  @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV009'),
        ('ND016', 'mai.dt',   @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV010'),
        ('ND017', 'nam.pv',   @HashMacDinh, N'Giảng viên',       N'Hoạt động', 'GV011'),
        ('ND018', 'oanh.lt',  @HashMacDinh, N'Chủ nhiệm bộ môn', N'Hoạt động', 'GV012'),
        ('ND019', 'phuc.tq',  @HashMacDinh, N'Giảng viên',       N'Hoạt động', 'GV013'),
        ('ND020', 'quynh.nt', @HashMacDinh, N'Giảng viên',       N'Hoạt động', 'GV014'),
        ('ND021', 'son.mv',   @HashMacDinh, N'Giảng viên',       N'Hoạt động', 'GV015');

    INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
    SELECT s.MaND, s.TenDangNhap, s.MatKhau, s.VaiTro, s.TrangThai, '2026-09-01', s.MaGV
    FROM @NguoiDungGoc AS s
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.NGUOIDUNG AS nd
        WHERE nd.MaND = s.MaND OR nd.TenDangNhap = s.TenDangNhap
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
