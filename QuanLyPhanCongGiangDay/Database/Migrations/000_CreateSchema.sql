SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.KHOA', 'U') IS NULL
CREATE TABLE dbo.KHOA (
    MaKhoa    varchar(10)   NOT NULL CONSTRAINT PK_KHOA PRIMARY KEY,
    TenKhoa   nvarchar(100) NOT NULL CONSTRAINT UQ_KHOA_TenKhoa UNIQUE,
    DienThoai varchar(15)   NULL,
    Email     varchar(100)  NULL CONSTRAINT CK_KHOA_Email CHECK (Email IS NULL OR Email LIKE '%@%')
);
GO

IF OBJECT_ID('dbo.BOMON', 'U') IS NULL
CREATE TABLE dbo.BOMON (
    MaBM      varchar(20)   NOT NULL CONSTRAINT PK_BOMON PRIMARY KEY,
    TenBM     nvarchar(100) NOT NULL,
    DienThoai varchar(15)   NULL,
    Email     varchar(100)  NULL,
    MaKhoa    varchar(10)   NOT NULL CONSTRAINT FK_BOMON_KHOA FOREIGN KEY REFERENCES dbo.KHOA(MaKhoa)
);
GO

IF OBJECT_ID('dbo.GIAOVIEN', 'U') IS NULL
CREATE TABLE dbo.GIAOVIEN (
    MaGV        varchar(10)   NOT NULL CONSTRAINT PK_GIAOVIEN PRIMARY KEY,
    HoTen       nvarchar(100) NOT NULL,
    NgaySinh    date          NOT NULL CONSTRAINT CK_GIAOVIEN_NgaySinh CHECK (NgaySinh < CONVERT(date, GETDATE())),
    GioiTinh    nvarchar(3)   NULL     CONSTRAINT CK_GIAOVIEN_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    HocVi       nvarchar(30)  NULL,
    Email       varchar(100)  NOT NULL CONSTRAINT UQ_GIAOVIEN_Email UNIQUE CONSTRAINT CK_GIAOVIEN_Email CHECK (Email LIKE '%@%'),
    SDT         varchar(15)   NULL,
    TrangThai   nvarchar(20)  NOT NULL CONSTRAINT DF_GIAOVIEN_TrangThai DEFAULT (N'Đang giảng dạy')
                                       CONSTRAINT CK_GIAOVIEN_TrangThai CHECK (TrangThai IN (N'Đang giảng dạy', N'Tạm nghỉ', N'Đã nghỉ việc')),
    DinhMucTiet int           NOT NULL CONSTRAINT DF_GIAOVIEN_DinhMucTiet DEFAULT (0)
                                       CONSTRAINT CK_GIAOVIEN_DinhMucTiet CHECK (DinhMucTiet >= 0),
    MaBM        varchar(20)   NOT NULL CONSTRAINT FK_GIAOVIEN_BOMON FOREIGN KEY REFERENCES dbo.BOMON(MaBM)
);
GO

IF OBJECT_ID('dbo.MONHOC', 'U') IS NULL
CREATE TABLE dbo.MONHOC (
    MaMH       varchar(10)   NOT NULL CONSTRAINT PK_MONHOC PRIMARY KEY,
    TenMH      nvarchar(150) NOT NULL,
    SoTinChi   tinyint       NOT NULL CONSTRAINT CK_MONHOC_SoTinChi CHECK (SoTinChi > 0),
    SoTietLT   int           NOT NULL CONSTRAINT DF_MONHOC_SoTietLT DEFAULT (0) CONSTRAINT CK_MONHOC_SoTietLT CHECK (SoTietLT >= 0),
    SoTietTH   int           NOT NULL CONSTRAINT DF_MONHOC_SoTietTH DEFAULT (0) CONSTRAINT CK_MONHOC_SoTietTH CHECK (SoTietTH >= 0),
    TongSoTiet AS (SoTietLT + SoTietTH),
    MaBM       varchar(20)   NOT NULL CONSTRAINT FK_MONHOC_BOMON FOREIGN KEY REFERENCES dbo.BOMON(MaBM)
);
GO

IF OBJECT_ID('dbo.HOCKY', 'U') IS NULL
CREATE TABLE dbo.HOCKY (
    MaHK        varchar(10)  NOT NULL CONSTRAINT PK_HOCKY PRIMARY KEY,
    TenHK       nvarchar(30) NOT NULL,
    NamHoc      varchar(9)   NOT NULL,
    NgayBatDau  date         NOT NULL,
    NgayKetThuc date         NOT NULL,
    CONSTRAINT UQ_HOCKY_TenHK_NamHoc UNIQUE (TenHK, NamHoc),
    CONSTRAINT CK_HOCKY_Ngay CHECK (NgayKetThuc > NgayBatDau)
);
GO

IF OBJECT_ID('dbo.PHONGHOC', 'U') IS NULL
CREATE TABLE dbo.PHONGHOC (
    MaPhong   varchar(10)  NOT NULL CONSTRAINT PK_PHONGHOC PRIMARY KEY,
    TenPhong  nvarchar(50) NOT NULL,
    SucChua   int          NOT NULL CONSTRAINT CK_PHONGHOC_SucChua CHECK (SucChua > 0),
    Toa       nvarchar(30) NULL,
    LoaiPhong nvarchar(30) NULL
);
GO

IF OBJECT_ID('dbo.LOPCHUYENNGANH', 'U') IS NULL
CREATE TABLE dbo.LOPCHUYENNGANH (
    MaLCN   varchar(15)   NOT NULL CONSTRAINT PK_LOPCHUYENNGANH PRIMARY KEY,
    TenLCN  nvarchar(100) NOT NULL CONSTRAINT UQ_LCN_TenLCN UNIQUE,
    KhoaHoc varchar(10)   NOT NULL,
    SiSo    int           NOT NULL CONSTRAINT CK_LCN_SiSo CHECK (SiSo > 0),
    MaBM    varchar(20)   NOT NULL CONSTRAINT FK_LCN_BOMON FOREIGN KEY REFERENCES dbo.BOMON(MaBM)
);
GO

IF OBJECT_ID('dbo.LOPHOCPHAN', 'U') IS NULL
CREATE TABLE dbo.LOPHOCPHAN (
    MaLHP     varchar(15)   NOT NULL CONSTRAINT PK_LOPHOCPHAN PRIMARY KEY,
    TenLop    nvarchar(100) NOT NULL,
    SiSoToiDa int           NOT NULL CONSTRAINT CK_LOPHOCPHAN_SiSo CHECK (SiSoToiDa > 0),
    TrangThai nvarchar(20)  NOT NULL CONSTRAINT DF_LOPHOCPHAN_TrangThai DEFAULT (N'Đang mở')
                                     CONSTRAINT CK_LOPHOCPHAN_TrangThai CHECK (TrangThai IN (N'Đang mở', N'Đã đóng', N'Đã hủy')),
    MaMH      varchar(10)   NOT NULL CONSTRAINT FK_LOPHOCPHAN_MONHOC FOREIGN KEY REFERENCES dbo.MONHOC(MaMH),
    MaHK      varchar(10)   NOT NULL CONSTRAINT FK_LOPHOCPHAN_HOCKY FOREIGN KEY REFERENCES dbo.HOCKY(MaHK)
);
GO

IF OBJECT_ID('dbo.LHP_LCN', 'U') IS NULL
CREATE TABLE dbo.LHP_LCN (
    MaLHP varchar(15) NOT NULL CONSTRAINT FK_LHPLCN_LHP FOREIGN KEY REFERENCES dbo.LOPHOCPHAN(MaLHP) ON DELETE CASCADE,
    MaLCN varchar(15) NOT NULL CONSTRAINT FK_LHPLCN_LCN FOREIGN KEY REFERENCES dbo.LOPCHUYENNGANH(MaLCN),
    CONSTRAINT PK_LHP_LCN PRIMARY KEY (MaLHP, MaLCN)
);
GO

IF OBJECT_ID('dbo.NGUOIDUNG', 'U') IS NULL
CREATE TABLE dbo.NGUOIDUNG (
    MaND        varchar(10)  NOT NULL CONSTRAINT PK_NGUOIDUNG PRIMARY KEY,
    TenDangNhap varchar(50)  NOT NULL CONSTRAINT UQ_NGUOIDUNG_TenDangNhap UNIQUE,
    MatKhau     varchar(255) NOT NULL,
    VaiTro      nvarchar(30) NOT NULL CONSTRAINT CK_NGUOIDUNG_VaiTro CHECK (VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên')),
    TrangThai   nvarchar(20) NOT NULL CONSTRAINT DF_NGUOIDUNG_TrangThai DEFAULT (N'Hoạt động')
                                      CONSTRAINT CK_NGUOIDUNG_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Bị khóa')),
    NgayTao     datetime     NOT NULL CONSTRAINT DF_NGUOIDUNG_NgayTao DEFAULT (GETDATE()),
    MaGV        varchar(10)  NULL     CONSTRAINT FK_NGUOIDUNG_GIAOVIEN FOREIGN KEY REFERENCES dbo.GIAOVIEN(MaGV)
);
GO

IF OBJECT_ID('dbo.PHANCONGGIANGDAY', 'U') IS NULL
CREATE TABLE dbo.PHANCONGGIANGDAY (
    MaPC           int           IDENTITY(1,1) NOT NULL CONSTRAINT PK_PHANCONGGIANGDAY PRIMARY KEY,
    VaiTro         nvarchar(20)  NOT NULL CONSTRAINT CK_PCGD_VaiTro CHECK (VaiTro IN (N'Giảng chính', N'Trợ giảng')),
    SoTietPhanCong int           NOT NULL CONSTRAINT CK_PCGD_SoTiet CHECK (SoTietPhanCong > 0),
    NgayPhanCong   date          NOT NULL CONSTRAINT DF_PCGD_Ngay DEFAULT (CONVERT(date, GETDATE())),
    TrangThai      nvarchar(20)  NOT NULL CONSTRAINT DF_PCGD_TrangThai DEFAULT (N'Đã duyệt')
                                          CONSTRAINT CK_PCGD_TrangThai CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối', N'Đã hủy')),
    MaGV           varchar(10)   NOT NULL CONSTRAINT FK_PCGD_GIAOVIEN FOREIGN KEY REFERENCES dbo.GIAOVIEN(MaGV),
    MaLHP          varchar(15)   NOT NULL CONSTRAINT FK_PCGD_LOPHOCPHAN FOREIGN KEY REFERENCES dbo.LOPHOCPHAN(MaLHP),
    NguoiDeXuat    varchar(10)   NULL     CONSTRAINT FK_PCGD_NguoiDeXuat FOREIGN KEY REFERENCES dbo.NGUOIDUNG(MaND),
    NguoiDuyet     varchar(10)   NULL     CONSTRAINT FK_PCGD_NguoiDuyet FOREIGN KEY REFERENCES dbo.NGUOIDUNG(MaND),
    NgayDuyet      datetime2(0)  NULL,
    LyDoTuChoi     nvarchar(300) NULL
);
GO

IF OBJECT_ID('dbo.LICHGIANGDAY', 'U') IS NULL
CREATE TABLE dbo.LICHGIANGDAY (
    MaLich      int          IDENTITY(1,1) NOT NULL CONSTRAINT PK_LICHGIANGDAY PRIMARY KEY,
    NgayHoc     date         NOT NULL,
    TietBatDau  tinyint      NOT NULL CONSTRAINT CK_LICH_TietBatDau CHECK (TietBatDau BETWEEN 1 AND 12),
    TietKetThuc tinyint      NOT NULL,
    SoTiet      AS (TietKetThuc - TietBatDau + 1),
    Thu         AS (CASE DATEPART(weekday, NgayHoc) WHEN 1 THEN 8 ELSE DATEPART(weekday, NgayHoc) END),
    Ngay        AS (DATEPART(day, NgayHoc)),
    Thang       AS (DATEPART(month, NgayHoc)),
    Nam         AS (DATEPART(year, NgayHoc)),
    TrangThai   nvarchar(50) NOT NULL CONSTRAINT DF_LICH_TrangThai DEFAULT (N'Bình thường')
                                      CONSTRAINT CK_LICH_TrangThai CHECK (TrangThai IN (N'Bình thường', N'Đã học', N'Nghỉ', N'Thi')),
    MaLHP       varchar(15)  NOT NULL CONSTRAINT FK_LICH_LOPHOCPHAN FOREIGN KEY REFERENCES dbo.LOPHOCPHAN(MaLHP),
    MaPhong     varchar(10)  NOT NULL CONSTRAINT FK_LICH_PHONGHOC FOREIGN KEY REFERENCES dbo.PHONGHOC(MaPhong),
    MaPC        int          NULL     CONSTRAINT FK_LICH_PHANCONG FOREIGN KEY REFERENCES dbo.PHANCONGGIANGDAY(MaPC),
    CONSTRAINT CK_LICH_TietKetThuc CHECK (TietKetThuc BETWEEN 1 AND 12 AND TietKetThuc >= TietBatDau),
    CONSTRAINT UQ_LICH_Phong_Ngay_Tiet UNIQUE (MaPhong, NgayHoc, TietBatDau)
);
GO

IF OBJECT_ID('dbo.NHATKY_HETHONG', 'U') IS NULL
CREATE TABLE dbo.NHATKY_HETHONG (
    MaNK        bigint        IDENTITY(1,1) NOT NULL CONSTRAINT PK_NHATKY_HETHONG PRIMARY KEY,
    ThoiGian    datetime2(0)  NOT NULL CONSTRAINT DF_NHATKY_ThoiGian DEFAULT (SYSDATETIME()),
    MaND        varchar(10)   NULL,
    TenDangNhap varchar(50)   NULL,
    HanhDong    nvarchar(60)  NOT NULL,
    DoiTuong    nvarchar(60)  NOT NULL,
    MaDoiTuong  nvarchar(40)  NULL,
    ChiTiet     nvarchar(400) NULL
);
GO
