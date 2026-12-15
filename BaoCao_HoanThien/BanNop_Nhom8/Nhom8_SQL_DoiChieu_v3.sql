-- Nhóm 8 | PhanCongGiangDay | Chạy từng khối truy vấn đọc.
-- Cấu trúc và đối tượng lập trình chỉ dùng để đối chiếu.
-- CREATE TABLE dbo.KHOA (
--     MaKhoa VARCHAR(10) NOT NULL,
--     TenKhoa NVARCHAR(100) NOT NULL,
--     DienThoai VARCHAR(15) NULL,
--     Email VARCHAR(100) NULL,
--     PRIMARY KEY (MaKhoa),
--     UNIQUE (TenKhoa),
--     CHECK ([Email] IS NULL OR [Email] like '%@%')
-- );
-- CREATE TABLE dbo.BOMON (
--     MaBM VARCHAR(20) NOT NULL,
--     TenBM NVARCHAR(100) NOT NULL,
--     DienThoai VARCHAR(15) NULL,
--     Email VARCHAR(100) NULL,
--     MaKhoa VARCHAR(10) NOT NULL,
--     PRIMARY KEY (MaBM),
--     FOREIGN KEY (MaKhoa) REFERENCES dbo.KHOA(MaKhoa) ON UPDATE CASCADE,
--     CHECK ([Email] IS NULL OR [Email] like '%@%'),
--     CHECK ([DienThoai] IS NULL OR len([DienThoai])>=(10)
--         AND len([DienThoai])<=(11) AND NOT [DienThoai] like '%[^0-9]%')
-- );
-- CREATE TABLE dbo.GIAOVIEN (
--     MaGV VARCHAR(10) NOT NULL,
--     HoTen NVARCHAR(100) NOT NULL,
--     NgaySinh DATE NOT NULL,
--     GioiTinh NVARCHAR(3) NULL,
--     HocVi NVARCHAR(30) NULL,
--     Email VARCHAR(100) NOT NULL,
--     SDT VARCHAR(15) NULL,
--     TrangThai NVARCHAR(20) NOT NULL DEFAULT (N'Đang giảng dạy'),
--     DinhMucTiet INT NOT NULL,
--     MaBM VARCHAR(20) NOT NULL,
--     PRIMARY KEY (MaGV),
--     UNIQUE (Email),
--     FOREIGN KEY (MaBM) REFERENCES dbo.BOMON(MaBM) ON UPDATE CASCADE,
--     CHECK ([NgaySinh]<CONVERT([date],getdate())),
--     CHECK ([GioiTinh]=N'Nữ' OR [GioiTinh]=N'Nam'),
--     CHECK ([Email] like '%@%'),
--     CHECK ([TrangThai]=N'Đã nghỉ việc' OR [TrangThai]=N'Tạm nghỉ'
--         OR [TrangThai]=N'Đang giảng dạy'),
--     CHECK ([DinhMucTiet]>=(0)),
--     CHECK ([SDT] IS NULL OR len([SDT])>=(10) AND len([SDT])<=(11)
--         AND NOT [SDT] like '%[^0-9]%')
-- );
-- CREATE TABLE dbo.NGUOIDUNG (
--     MaND VARCHAR(10) NOT NULL,
--     TenDangNhap VARCHAR(50) NOT NULL,
--     MatKhau VARCHAR(255) NOT NULL,
--     VaiTro NVARCHAR(30) NOT NULL,
--     TrangThai NVARCHAR(20) NOT NULL,
--     NgayTao DATETIME NOT NULL DEFAULT (getdate()),
--     MaGV VARCHAR(10) NULL,
--     PRIMARY KEY (MaND),
--     UNIQUE (TenDangNhap),
--     FOREIGN KEY (MaGV) REFERENCES dbo.GIAOVIEN(MaGV),
--     CHECK ([VaiTro]=N'Giảng viên' OR [VaiTro]=N'Chủ nhiệm bộ môn'
--         OR [VaiTro]=N'Trưởng khoa' OR [VaiTro]=N'Admin'),
--     CHECK ([TrangThai]=N'Bị khóa' OR [TrangThai]=N'Hoạt động')
-- );
-- CREATE UNIQUE INDEX UX_NGUOIDUNG_MaGV
-- ON dbo.NGUOIDUNG (MaGV) WHERE ([MaGV] IS NOT NULL);
-- CREATE TABLE dbo.MONHOC (
--     MaMH VARCHAR(10) NOT NULL,
--     TenMH NVARCHAR(150) NOT NULL,
--     SoTinChi TINYINT NOT NULL,
--     SoTietLT INT NOT NULL DEFAULT ((0)),
--     SoTietTH INT NOT NULL DEFAULT ((0)),
--     TongSoTiet AS ([SoTietLT]+[SoTietTH]) PERSISTED,
--     MaBM VARCHAR(20) NOT NULL,
--     PRIMARY KEY (MaMH),
--     FOREIGN KEY (MaBM) REFERENCES dbo.BOMON(MaBM) ON UPDATE CASCADE,
--     CHECK (([SoTietLT]+[SoTietTH])>(0)),
--     CHECK ([SoTinChi]>(0)),
--     CHECK ([SoTietLT]>=(0)),
--     CHECK ([SoTietTH]>=(0))
-- );
-- CREATE TABLE dbo.HOCKY (
--     MaHK VARCHAR(10) NOT NULL,
--     TenHK NVARCHAR(30) NOT NULL,
--     NamHoc VARCHAR(9) NOT NULL,
--     NgayBatDau DATE NOT NULL,
--     NgayKetThuc DATE NOT NULL,
--     PRIMARY KEY (MaHK),
--     UNIQUE (TenHK, NamHoc),
--     CHECK ([NamHoc] like '[0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]'
--  AND CONVERT([int],right([NamHoc],(4)))=(CONVERT([int],left([NamHoc],(4)))+(1))),
--     CHECK ([NgayKetThuc]>[NgayBatDau])
-- );
-- CREATE TABLE dbo.PHONGHOC (
--     MaPhong VARCHAR(10) NOT NULL,
--     TenPhong NVARCHAR(50) NOT NULL,
--     SucChua INT NOT NULL,
--     Toa NVARCHAR(30) NULL,
--     LoaiPhong NVARCHAR(30) NULL,
--     PRIMARY KEY (MaPhong),
--     CHECK ([SucChua]>(0))
-- );
-- CREATE TABLE dbo.LOPCHUYENNGANH (
--     MaLCN VARCHAR(15) NOT NULL,
--     TenLCN NVARCHAR(100) NOT NULL,
--     KhoaHoc VARCHAR(10) NOT NULL,
--     SiSo INT NOT NULL,
--     MaBM VARCHAR(20) NOT NULL,
--     PRIMARY KEY (MaLCN),
--     UNIQUE (TenLCN),
--     FOREIGN KEY (MaBM) REFERENCES dbo.BOMON(MaBM) ON UPDATE CASCADE,
--     CHECK ([SiSo]>(0))
-- );
-- CREATE TABLE dbo.LOPHOCPHAN (
--     MaLHP VARCHAR(15) NOT NULL,
--     TenLop NVARCHAR(100) NOT NULL,
--     SiSoToiDa INT NOT NULL,
--     TrangThai NVARCHAR(20) NOT NULL DEFAULT (N'Đang mở'),
--     MaMH VARCHAR(10) NOT NULL,
--     MaHK VARCHAR(10) NOT NULL,
--     PRIMARY KEY (MaLHP),
--     FOREIGN KEY (MaMH) REFERENCES dbo.MONHOC(MaMH),
--     FOREIGN KEY (MaHK) REFERENCES dbo.HOCKY(MaHK),
--     CHECK ([SiSoToiDa]>(0)),
--     CHECK ([TrangThai]=N'Đã hủy' OR [TrangThai]=N'Đã đóng'
--         OR [TrangThai]=N'Đang mở')
-- );
-- CREATE TABLE dbo.LHP_LCN (
--     MaLHP VARCHAR(15) NOT NULL,
--     MaLCN VARCHAR(15) NOT NULL,
--     PRIMARY KEY (MaLHP, MaLCN),
--     FOREIGN KEY (MaLHP) REFERENCES dbo.LOPHOCPHAN(MaLHP) ON DELETE CASCADE,
--     FOREIGN KEY (MaLCN) REFERENCES dbo.LOPCHUYENNGANH(MaLCN)
-- );
-- CREATE TABLE dbo.PHANCONGGIANGDAY (
--     MaPC INT IDENTITY(1,1) NOT NULL,
--     VaiTro NVARCHAR(20) NOT NULL,
--     SoTietPhanCong INT NOT NULL,
--     NgayPhanCong DATE NOT NULL DEFAULT (CONVERT([date],getdate())),
--     TrangThai NVARCHAR(20) NOT NULL DEFAULT (N'Đã duyệt'),
--     MaGV VARCHAR(10) NOT NULL,
--     MaLHP VARCHAR(15) NOT NULL,
--     NguoiDeXuat VARCHAR(10) NULL,
--     NguoiDuyet VARCHAR(10) NULL,
--     NgayDuyet DATETIME2(0) NULL,
--     LyDoTuChoi NVARCHAR(300) NULL,
--     PRIMARY KEY (MaPC),
--     FOREIGN KEY (NguoiDeXuat) REFERENCES dbo.NGUOIDUNG(MaND),
--     FOREIGN KEY (NguoiDuyet) REFERENCES dbo.NGUOIDUNG(MaND),
--     FOREIGN KEY (MaGV) REFERENCES dbo.GIAOVIEN(MaGV),
--     FOREIGN KEY (MaLHP) REFERENCES dbo.LOPHOCPHAN(MaLHP),
--     CHECK ([TrangThai]=N'Đã hủy' OR [TrangThai]=N'Từ chối'
--         OR [TrangThai]=N'Đã duyệt' OR [TrangThai]=N'Chờ duyệt'),
--     CHECK ([VaiTro]=N'Trợ giảng' OR [VaiTro]=N'Giảng chính'),
--     CHECK ([SoTietPhanCong]>(0))
-- );
-- CREATE UNIQUE INDEX UQ_PCGD_GV_LHP_Active
-- ON dbo.PHANCONGGIANGDAY (MaGV, MaLHP) WHERE ([TrangThai]=N'Đã duyệt');
-- CREATE TABLE dbo.LICHGIANGDAY (
--     MaLich INT IDENTITY(1,1) NOT NULL,
--     NgayHoc DATE NOT NULL,
--     TietBatDau TINYINT NOT NULL,
--     TietKetThuc TINYINT NOT NULL,
--     SoTiet AS (([TietKetThuc]-[TietBatDau])+(1)) PERSISTED,
--     TrangThai NVARCHAR(50) NOT NULL DEFAULT (N'Bình thường'),
--     MaPhong VARCHAR(10) NOT NULL,
--     MaPC INT NOT NULL,
--     Thu AS (case datepart(weekday,[NgayHoc]) when (1) then (8)
--         else datepart(weekday,[NgayHoc]) end),
--     Ngay AS (datepart(day,[NgayHoc])),
--     Thang AS (datepart(month,[NgayHoc])),
--     Nam AS (datepart(year,[NgayHoc])),
--     PRIMARY KEY (MaLich),
--     UNIQUE (MaPhong, NgayHoc, TietBatDau),
--     FOREIGN KEY (MaPhong) REFERENCES dbo.PHONGHOC(MaPhong),
--     FOREIGN KEY (MaPC) REFERENCES dbo.PHANCONGGIANGDAY(MaPC)
--         ON DELETE CASCADE ON UPDATE CASCADE,
--     CHECK ([TrangThai]=N'Thi' OR [TrangThai]=N'Nghỉ'
--         OR [TrangThai]=N'Đã học' OR [TrangThai]=N'Bình thường'),
--     CHECK ([TietBatDau]>=(1) AND [TietBatDau]<=(12)),
--     CHECK ([TietKetThuc]>=(1) AND [TietKetThuc]<=(12)
--         AND [TietKetThuc]>=[TietBatDau])
-- );
-- CREATE TABLE dbo.NHATKY_HETHONG (
--     MaNK BIGINT IDENTITY(1,1) NOT NULL,
--     ThoiGian DATETIME2(0) NOT NULL DEFAULT (sysdatetime()),
--     MaND VARCHAR(10) NULL,
--     TenDangNhap VARCHAR(50) NULL,
--     HanhDong NVARCHAR(60) NOT NULL,
--     DoiTuong NVARCHAR(60) NOT NULL,
--     MaDoiTuong NVARCHAR(40) NULL,
--     ChiTiet NVARCHAR(400) NULL,
--     PRIMARY KEY (MaNK)
-- );
-- CREATE TABLE dbo.PHIEUPHANCONG (
--     MaPhieu INT IDENTITY(1,1) NOT NULL,
--     MaHK VARCHAR(10) NOT NULL,
--     MaBM VARCHAR(20) NOT NULL,
--     TrangThai NVARCHAR(30) NOT NULL DEFAULT (N'Chờ duyệt'),
--     HanNop DATE NULL,
--     GhiChu NVARCHAR(300) NULL,
--     NgayTao DATETIME2(0) NOT NULL DEFAULT (sysdatetime()),
--     PRIMARY KEY (MaPhieu),
--     UNIQUE (MaHK, MaBM),
--     FOREIGN KEY (MaBM) REFERENCES dbo.BOMON(MaBM),
--     FOREIGN KEY (MaHK) REFERENCES dbo.HOCKY(MaHK),
--     CHECK ([TrangThai]=N'Đã duyệt' OR [TrangThai]=N'Cần chỉnh sửa'
--         OR [TrangThai]=N'Chờ duyệt')
-- );
-- CREATE TABLE dbo.CHITIET_PHIEUPHANCONG (
--     MaCT INT IDENTITY(1,1) NOT NULL,
--     MaPhieu INT NOT NULL,
--     MaMH VARCHAR(10) NOT NULL,
--     SoTietMon INT NOT NULL,
--     MaGV VARCHAR(10) NULL,
--     VaiTro NVARCHAR(20) NULL,
--     SoTietPhanCong INT NULL,
--     GhiChu NVARCHAR(200) NULL,
--     PRIMARY KEY (MaCT),
--     FOREIGN KEY (MaGV) REFERENCES dbo.GIAOVIEN(MaGV),
--     FOREIGN KEY (MaMH) REFERENCES dbo.MONHOC(MaMH),
--     FOREIGN KEY (MaPhieu) REFERENCES dbo.PHIEUPHANCONG(MaPhieu)
--         ON DELETE CASCADE,
--     CHECK ([SoTietMon]>(0)),
--     CHECK ([VaiTro] IS NULL OR ([VaiTro]=N'Trợ giảng'
--         OR [VaiTro]=N'Giảng chính')),
--     CHECK ([SoTietPhanCong] IS NULL OR [SoTietPhanCong]>(0))
-- );

-- Chương 2. Bài 1
SELECT DISTINCT g.MaGV,HoTen,HocVi,b.TenBM FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM JOIN dbo.KHOA k ON k.MaKhoa=b.MaKhoa WHERE g.TrangThai=N'Đang giảng dạy' AND k.MaKhoa='CNTT-TT';
GO

-- Chương 2. Bài 2
SELECT h.MaLHP,TenMH,SoTinChi,TongSoTiet,TenHK,NamHoc FROM (SELECT * FROM dbo.LOPHOCPHAN WHERE MaHK='HK1_2627') h JOIN dbo.MONHOC m ON m.MaMH=h.MaMH JOIN dbo.HOCKY y ON y.MaHK=h.MaHK WHERE h.TrangThai=N'Đang mở';
GO

-- Chương 2. Bài 3
SELECT MaPhong,TenPhong,SucChua,Toa,SiSoToiDa FROM dbo.PHONGHOC JOIN dbo.LOPHOCPHAN ON SucChua>=SiSoToiDa WHERE MaLHP='03EG';
GO

-- Chương 2. Bài 4
SELECT MaGV,HoTen,HocVi,TenMH FROM dbo.GIAOVIEN g JOIN dbo.MONHOC m ON m.MaBM=g.MaBM WHERE MaMH='02AB';
GO

-- Chương 2. Bài 5
SELECT MaGV,HoTen,TenBM FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM WHERE b.MaBM IN ('BMKHMT','BMATTT');
GO

-- Chương 2. Bài 6
SELECT MaGV,HoTen,HocVi FROM dbo.GIAOVIEN WHERE MaGV IN (SELECT MaGV FROM (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') pp1 WHERE VaiTro=N'Giảng chính' INTERSECT SELECT MaGV FROM (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') pp1 WHERE VaiTro=N'Trợ giảng');
GO

-- Chương 2. Bài 7
SELECT g.MaGV,HoTen,g.Email,TenBM FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM WHERE g.TrangThai=N'Đang giảng dạy' AND NOT EXISTS(SELECT 1 FROM dbo.NGUOIDUNG u WHERE u.MaGV=g.MaGV);
GO

-- Chương 2. Bài 8
SELECT MaLCN,TenLCN,MaBM FROM dbo.LOPCHUYENNGANH WHERE MaLCN IN (SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH='48AE' EXCEPT SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH='72BN');
GO

-- Chương 2. Bài 9
SELECT a.MaLHP,a.MaGV,a.VaiTro,e.MaGV,e.VaiTro FROM dbo.PHANCONGGIANGDAY a JOIN dbo.PHANCONGGIANGDAY e ON a.MaLHP=e.MaLHP AND a.MaGV<e.MaGV WHERE a.TrangThai=N'Đã duyệt' AND e.TrangThai=N'Đã duyệt';
GO

-- Chương 2. Bài 10
SELECT DISTINCT NgayHoc,TietBatDau,TietKetThuc,MaPhong,h.MaLHP,TenMH FROM dbo.LICHGIANGDAY l JOIN dbo.PHANCONGGIANGDAY p ON p.MaPC=l.MaPC JOIN dbo.LOPHOCPHAN h ON h.MaLHP=p.MaLHP JOIN dbo.MONHOC m ON m.MaMH=h.MaMH JOIN dbo.LHP_LCN x ON x.MaLHP=h.MaLHP WHERE MaLCN='TTNT60' AND p.TrangThai=N'Đã duyệt' AND l.TrangThai<>N'Nghỉ' AND NgayHoc BETWEEN '20260801' AND '20260831';
GO

-- Chương 2. Bài 11
SELECT MaLCN,TenLCN FROM dbo.LOPCHUYENNGANH WHERE MaLCN IN(SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH IN('48AE','45AK','50AC') GROUP BY MaLCN HAVING COUNT(DISTINCT MaMH)=3);
GO

-- Chương 2. Bài 12
SELECT MaGV,HoTen,MaBM FROM dbo.GIAOVIEN g WHERE NOT EXISTS(SELECT VaiTro FROM dbo.PHANCONGGIANGDAY EXCEPT SELECT VaiTro FROM dbo.PHANCONGGIANGDAY p WHERE p.MaGV=g.MaGV AND TrangThai=N'Đã duyệt');
GO

-- Chương 2. Bài 13
SELECT k.MaKhoa,TenKhoa,COUNT(DISTINCT b.MaBM),COUNT(MaGV) FROM dbo.KHOA k LEFT JOIN dbo.BOMON b ON b.MaKhoa=k.MaKhoa LEFT JOIN dbo.GIAOVIEN g ON g.MaBM=b.MaBM GROUP BY k.MaKhoa,TenKhoa;
GO

-- Chương 2. Bài 14
SELECT g.MaGV,HoTen,DinhMucTiet,COUNT(DISTINCT MaLHP),COALESCE(SUM(SoTietPhanCong),0) FROM dbo.GIAOVIEN g LEFT JOIN (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') p ON p.MaGV=g.MaGV GROUP BY g.MaGV,HoTen,DinhMucTiet;
GO

-- Chương 2. Bài 15
SELECT MaND,TenDangNhap,VaiTro,u.MaGV,HoTen FROM dbo.NGUOIDUNG u LEFT JOIN dbo.GIAOVIEN g ON g.MaGV=u.MaGV WHERE u.TrangThai=N'Hoạt động';
GO

-- Chương 2. Bài 16
SELECT f.MaPhong,TenPhong,SucChua,COUNT(MaLich),COALESCE(SUM(SoTiet),0) FROM dbo.PHONGHOC f LEFT JOIN dbo.LICHGIANGDAY l ON l.MaPhong=f.MaPhong AND TrangThai<>N'Nghỉ' GROUP BY f.MaPhong,TenPhong,SucChua;
GO

-- Chương 2. Bài 17
SELECT DISTINCT NgayHoc,TietBatDau,TietKetThuc,MaPhong,MaLHP,TenMH,HoTen FROM (SELECT ll.*,pp.MaLHP,pp.MaGV,hh.MaMH FROM dbo.LICHGIANGDAY ll JOIN dbo.PHANCONGGIANGDAY pp ON pp.MaPC=ll.MaPC JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627') a JOIN dbo.MONHOC m ON m.MaMH=a.MaMH JOIN dbo.GIAOVIEN g ON g.MaGV=a.MaGV WHERE a.TrangThai=N'Thi';
GO

-- Chương 2. Bài 18
SELECT MaPhong,TenPhong,Toa,SucChua FROM dbo.PHONGHOC WHERE MaPhong NOT IN(SELECT MaPhong FROM (SELECT ll.*,pp.MaLHP,pp.MaGV,hh.MaMH FROM dbo.LICHGIANGDAY ll JOIN dbo.PHANCONGGIANGDAY pp ON pp.MaPC=ll.MaPC JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627') tt1 WHERE TrangThai=N'Thi');
GO

-- Chương 2. Bài 19
SELECT h.MaLHP,TenMH,SiSoToiDa,COUNT(c.MaLCN),SUM(SiSo) FROM dbo.LOPHOCPHAN h JOIN dbo.MONHOC m ON m.MaMH=h.MaMH JOIN dbo.LHP_LCN x ON x.MaLHP=h.MaLHP JOIN dbo.LOPCHUYENNGANH c ON c.MaLCN=x.MaLCN GROUP BY h.MaLHP,TenMH,SiSoToiDa HAVING COUNT(c.MaLCN)>=3;
GO

-- Chương 2. Bài 20
SELECT u.TenDangNhap,u.VaiTro,COUNT(MaNK) FROM dbo.NGUOIDUNG u LEFT JOIN dbo.NHATKY_HETHONG n ON n.TenDangNhap=u.TenDangNhap GROUP BY u.TenDangNhap,u.VaiTro;
GO

-- Chương 2. Bài 21
SELECT MaGV,HoTen,DinhMucTiet,TenBM,TenKhoa FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM JOIN dbo.KHOA k ON k.MaKhoa=b.MaKhoa WHERE HocVi=N'Tiến sĩ';
GO

-- Chương 2. Bài 22
SELECT MaMH,TenMH,SoTinChi,SoTietTH,TenBM FROM dbo.MONHOC m JOIN dbo.BOMON b ON b.MaBM=m.MaBM WHERE SoTietTH>0 AND MaKhoa='CNTT-TT';
GO

-- Chương 2. Bài 23
SELECT DISTINCT NgayHoc,TietBatDau,TietKetThuc,f.MaPhong,SucChua,MaLHP,TenMH FROM (SELECT ll.*,pp.MaLHP,pp.MaGV,hh.MaMH FROM dbo.LICHGIANGDAY ll JOIN dbo.PHANCONGGIANGDAY pp ON pp.MaPC=ll.MaPC JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627') a JOIN dbo.PHONGHOC f ON f.MaPhong=a.MaPhong JOIN dbo.MONHOC m ON m.MaMH=a.MaMH WHERE TrangThai<>N'Nghỉ' AND SucChua>=120;
GO

-- Chương 2. Bài 24
SELECT MaLCN,TenLCN,KhoaHoc,TenMH FROM dbo.LOPCHUYENNGANH c JOIN dbo.MONHOC m ON m.MaBM=c.MaBM WHERE MaMH='02CC';
GO

-- Chương 2. Bài 25
SELECT MaLCN,TenLCN,TenKhoa FROM dbo.LOPCHUYENNGANH c JOIN dbo.BOMON b ON b.MaBM=c.MaBM JOIN dbo.KHOA k ON k.MaKhoa=b.MaKhoa WHERE k.MaKhoa IN('CNTT-TT','VTDT');
GO

-- Chương 2. Bài 26
SELECT MaLCN,TenLCN,MaBM FROM dbo.LOPCHUYENNGANH WHERE MaLCN IN(SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH='03EG' INTERSECT SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH='04DU');
GO

-- Chương 2. Bài 27
SELECT MaMH,TenMH,SoTinChi,TenBM FROM dbo.MONHOC m JOIN dbo.BOMON b ON b.MaBM=m.MaBM WHERE MaMH NOT IN(SELECT MaMH FROM dbo.LOPHOCPHAN WHERE MaHK='HK2_2627');
GO

-- Chương 2. Bài 28
SELECT MaGV,HoTen,HocVi,TenBM FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM WHERE TrangThai=N'Đang giảng dạy' AND NOT EXISTS(SELECT 1 FROM dbo.PHANCONGGIANGDAY p JOIN dbo.LOPHOCPHAN h ON h.MaLHP=p.MaLHP WHERE h.MaHK='HK2_2627' AND p.MaGV=g.MaGV AND p.TrangThai IN(N'Chờ duyệt',N'Đã duyệt'));
GO

-- Chương 2. Bài 29
SELECT a.MaBM,a.MaMH,a.TenMH,e.MaMH,e.TenMH,a.SoTinChi FROM dbo.MONHOC a JOIN dbo.MONHOC e ON a.MaBM=e.MaBM AND a.SoTinChi=e.SoTinChi AND a.MaMH<e.MaMH;
GO

-- Chương 2. Bài 30
SELECT DISTINCT NgayHoc,TietBatDau,TietKetThuc,MaPhong,p.MaLHP,TenMH FROM (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') p JOIN dbo.LICHGIANGDAY l ON l.MaPC=p.MaPC JOIN dbo.MONHOC m ON m.MaMH=p.MaMH WHERE p.MaGV='GV001' AND l.TrangThai<>N'Nghỉ';
GO

-- Chương 2. Bài 31
SELECT MaLCN,TenLCN,MaBM FROM dbo.LOPCHUYENNGANH WHERE MaLCN IN(SELECT MaLCN FROM (SELECT DISTINCT xx.MaLCN,hh.MaMH FROM dbo.LHP_LCN xx JOIN dbo.LOPHOCPHAN hh ON hh.MaLHP=xx.MaLHP WHERE hh.MaHK='HK1_2627') xx1 WHERE MaMH IN('03EG','03BJ','03BQ') GROUP BY MaLCN HAVING COUNT(DISTINCT MaMH)=3);
GO

-- Chương 2. Bài 32
SELECT Toa FROM dbo.PHONGHOC WHERE Toa IS NOT NULL AND LoaiPhong IN(N'Lý thuyết',N'Giảng đường lớn') GROUP BY Toa HAVING COUNT(DISTINCT LoaiPhong)=2;
GO

-- Chương 2. Bài 33
SELECT k.MaKhoa,TenKhoa,COUNT(MaMH),COALESCE(SUM(SoTinChi),0),COALESCE(SUM(SoTietLT),0),COALESCE(SUM(SoTietTH),0) FROM dbo.KHOA k LEFT JOIN dbo.BOMON b ON b.MaKhoa=k.MaKhoa LEFT JOIN dbo.MONHOC m ON m.MaBM=b.MaBM GROUP BY k.MaKhoa,TenKhoa;
GO

-- Chương 2. Bài 34
SELECT TenKhoa,b.MaBM,TenBM,COUNT(MaLCN),COALESCE(SUM(SiSo),0) FROM dbo.KHOA k JOIN dbo.BOMON b ON k.MaKhoa=b.MaKhoa LEFT JOIN dbo.LOPCHUYENNGANH c ON c.MaBM=b.MaBM AND KhoaHoc='K60' GROUP BY TenKhoa,b.MaBM,TenBM;
GO

-- Chương 2. Bài 35
SELECT y.MaHK,TenHK,NamHoc,COUNT(MaLHP) FROM dbo.HOCKY y LEFT JOIN dbo.LOPHOCPHAN h ON y.MaHK=h.MaHK GROUP BY y.MaHK,TenHK,NamHoc;
GO

-- Chương 2. Bài 36
SELECT DISTINCT f.MaPhong,TenPhong,SucChua,NgayHoc,MaLHP FROM dbo.PHONGHOC f LEFT JOIN (SELECT ll.*,pp.MaLHP,pp.MaGV,hh.MaMH FROM dbo.LICHGIANGDAY ll JOIN dbo.PHANCONGGIANGDAY pp ON pp.MaPC=ll.MaPC JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627') a ON a.MaPhong=f.MaPhong AND TrangThai=N'Thi' WHERE Toa=N'Tòa H5';
GO

-- Chương 2. Bài 37
SELECT MaND,TenDangNhap,VaiTro,HoTen,TenBM,TenKhoa FROM dbo.NGUOIDUNG u JOIN dbo.GIAOVIEN g ON g.MaGV=u.MaGV JOIN dbo.BOMON b ON b.MaBM=g.MaBM JOIN dbo.KHOA k ON k.MaKhoa=b.MaKhoa WHERE VaiTro IN(N'Trưởng khoa',N'Chủ nhiệm bộ môn');
GO

-- Chương 2. Bài 38
SELECT MaGV,HoTen,HocVi,b.MaBM FROM dbo.GIAOVIEN g JOIN dbo.BOMON b ON b.MaBM=g.MaBM WHERE MaKhoa='CNTT-TT' AND MaGV NOT IN(SELECT MaGV FROM (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') pp1 WHERE MaMH='03EG');
GO

-- Chương 2. Bài 39
SELECT g.MaGV,HoTen,TenBM,DinhMucTiet,SUM(SoTietPhanCong) FROM (SELECT pp.*,hh.MaMH FROM dbo.PHANCONGGIANGDAY pp JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627' AND pp.TrangThai=N'Đã duyệt') p JOIN dbo.GIAOVIEN g ON g.MaGV=p.MaGV JOIN dbo.BOMON b ON b.MaBM=g.MaBM GROUP BY g.MaGV,HoTen,TenBM,DinhMucTiet HAVING SUM(SoTietPhanCong)>=90;
GO

-- Chương 2. Bài 40
SELECT Toa,LoaiPhong,COUNT(MaLich),SUM(SoTiet) FROM (SELECT ll.*,pp.MaLHP,pp.MaGV,hh.MaMH FROM dbo.LICHGIANGDAY ll JOIN dbo.PHANCONGGIANGDAY pp ON pp.MaPC=ll.MaPC JOIN dbo.LOPHOCPHAN hh ON pp.MaLHP=hh.MaLHP WHERE hh.MaHK='HK1_2627') a JOIN dbo.PHONGHOC f ON a.MaPhong=f.MaPhong WHERE TrangThai<>N'Nghỉ' GROUP BY Toa,LoaiPhong;
GO

-- Câu 1. Liệt kê danh sách giáo viên đang giảng dạy kèm tên bộ môn và tên khoa quản lý
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
ORDER BY k.TenKhoa, bm.TenBM, gv.HoTen;
GO

-- Câu 2. Thống kê số lượng bộ môn và số lượng giáo viên trực thuộc từng khoa
SELECT k.MaKhoa, k.TenKhoa,
       COUNT(DISTINCT bm.MaBM) AS SoBoMon,
       COUNT(gv.MaGV)          AS SoGiangVien
FROM dbo.KHOA AS k
LEFT JOIN dbo.BOMON    AS bm ON bm.MaKhoa = k.MaKhoa
LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaBM   = bm.MaBM
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY SoGiangVien DESC, k.MaKhoa;
GO

-- Câu 3. Liệt kê các môn học thuộc Khoa Công nghệ thông tin và Truyền thông (CNTT-TT) có số tiết thực hành lớn hơn 0
SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, mh.SoTietLT, mh.SoTietTH,
    mh.TongSoTiet, bm.TenBM
FROM dbo.MONHOC AS mh
JOIN dbo.BOMON  AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA   AS k  ON k.MaKhoa = bm.MaKhoa
WHERE k.MaKhoa = 'CNTT-TT' AND mh.SoTietTH > 0
ORDER BY mh.TongSoTiet DESC, mh.MaMH;
GO

-- Câu 4. Liệt kê các tài khoản người dùng đang hoạt động kèm họ tên giáo viên và bộ môn công tác (nếu có)
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, gv.MaGV, gv.HoTen, bm.TenBM
FROM dbo.NGUOIDUNG AS nd
LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
LEFT JOIN dbo.BOMON    AS bm ON bm.MaBM = gv.MaBM
WHERE nd.TrangThai = N'Hoạt động'
ORDER BY nd.VaiTro, nd.TenDangNhap;
GO

-- Câu 5. Tìm danh sách giáo viên đang giảng dạy nhưng chưa được cấp tài khoản đăng nhập hệ thống
SELECT gv.MaGV, gv.HoTen, gv.Email, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.NGUOIDUNG AS nd ON nd.MaGV = gv.MaGV
WHERE gv.TrangThai = N'Đang giảng dạy' AND nd.MaND IS NULL
ORDER BY k.TenKhoa, gv.MaGV;
GO

-- Câu 6. Thống kê số lượng lớp chuyên ngành và tổng sĩ số học viên theo từng bộ môn và khoa
SELECT k.TenKhoa, bm.MaBM, bm.TenBM,
       COUNT(lcn.MaLCN)         AS SoLopChuyenNganh,
       ISNULL(SUM(lcn.SiSo), 0) AS TongSiSo
FROM dbo.BOMON AS bm
JOIN dbo.KHOA  AS k ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaBM = bm.MaBM
GROUP BY k.TenKhoa, bm.MaBM, bm.TenBM
ORDER BY TongSiSo DESC;
GO

-- Câu 7. Liệt kê các lớp học phần đang mở trong học kỳ HK1_2627 kèm tên môn học, tín chỉ và tổng số tiết
SELECT hp.MaLHP, hp.TenLop, hp.SiSoToiDa, mh.MaMH, mh.TenMH,
       mh.SoTinChi, mh.TongSoTiet, hk.TenHK, hk.NamHoc
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC     AS mh ON mh.MaMH = hp.MaMH
JOIN dbo.HOCKY      AS hk ON hk.MaHK = hp.MaHK
WHERE hp.MaHK = 'HK1_2627' AND hp.TrangThai = N'Đang mở'
ORDER BY mh.MaMH, hp.MaLHP;
GO

-- Câu 8. Thống kê các lớp học phần có ghép từ 2 lớp chuyên ngành trở lên kèm tổng sĩ số ghép
SELECT hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa,
       COUNT(g.MaLCN) AS SoLopGhep,
       SUM(lcn.SiSo)  AS TongSiSoGhep
FROM dbo.LOPHOCPHAN     AS hp
JOIN dbo.MONHOC         AS mh  ON mh.MaMH   = hp.MaMH
JOIN dbo.LHP_LCN        AS g   ON g.MaLHP   = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = g.MaLCN
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa
HAVING COUNT(g.MaLCN) >= 2
ORDER BY TongSiSoGhep DESC;
GO

-- Câu 9. Liệt kê các môn học mà lớp chuyên ngành TTNT60 theo học trong học kỳ HK1_2627
SELECT lcn.MaLCN, lcn.TenLCN, hp.MaLHP, mh.MaMH, mh.TenMH,
       mh.SoTinChi, mh.TongSoTiet
FROM dbo.LOPCHUYENNGANH AS lcn
JOIN dbo.LHP_LCN        AS g  ON g.MaLCN = lcn.MaLCN
JOIN dbo.LOPHOCPHAN     AS hp ON hp.MaLHP = g.MaLHP
JOIN dbo.MONHOC         AS mh ON mh.MaMH  = hp.MaMH
WHERE lcn.MaLCN = 'TTNT60' AND hp.MaHK = 'HK1_2627'
ORDER BY mh.MaMH;
GO

-- Câu 10. Liệt kê chi tiết các phân công giảng dạy đã duyệt kèm giáo viên, bộ môn, vai trò và lớp học phần
SELECT pc.MaPC, hp.MaLHP, mh.TenMH, gv.MaGV, gv.HoTen,
       bm.TenBM, pc.VaiTro, pc.SoTietPhanCong, pc.NgayPhanCong
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON            AS bm ON bm.MaBM  = gv.MaBM
WHERE pc.TrangThai = N'Đã duyệt'
ORDER BY pc.NgayPhanCong DESC, pc.MaPC;
GO

-- Câu 11. Thống kê số lớp và số tiết của các giáo viên có phân công đã duyệt trong HK1_2627
SELECT gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa,
       COUNT(DISTINCT pc.MaLHP) AS SoLopGiangDay,
       SUM(pc.SoTietPhanCong)   AS TongSoTietDuyet,
       gv.DinhMucTiet
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet
ORDER BY TongSoTietDuyet DESC, gv.MaGV;
GO

-- Câu 12. Liệt kê các lớp học phần có cả Giảng chính và Trợ giảng cùng được duyệt giảng dạy
SELECT hp.MaLHP, hp.TenLop, mh.TenMH,
       COUNT(DISTINCT pc.MaGV) AS SoGiangVien
FROM dbo.LOPHOCPHAN       AS hp
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = hp.MaLHP
WHERE pc.TrangThai = N'Đã duyệt'
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH
HAVING COUNT(DISTINCT pc.VaiTro) = 2
ORDER BY hp.MaLHP;
GO

-- Câu 13. Tra cứu thời khóa biểu chi tiết các buổi học diễn ra trong tháng 09/2026
SELECT l.NgayHoc, DATEPART(WEEKDAY, l.NgayHoc) AS ThuTrongTuan,
       l.TietBatDau, l.TietKetThuc, l.SoTiet,
       ph.MaPhong, ph.Toa, hp.MaLHP, mh.TenMH, gv.HoTen
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE YEAR(l.NgayHoc) = 2026 AND MONTH(l.NgayHoc) = 9
  AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau, ph.MaPhong;
GO

-- Câu 14. Thống kê số buổi sử dụng và tổng số tiết đã xếp của từng phòng học (không tính buổi Nghỉ)
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua,
       COUNT(l.MaLich)          AS SoBuoiSuDung,
       ISNULL(SUM(l.SoTiet), 0) AS TongSoTiet
FROM dbo.PHONGHOC AS ph
LEFT JOIN dbo.LICHGIANGDAY AS l
       ON l.MaPhong = ph.MaPhong AND l.TrangThai <> N'Nghỉ'
GROUP BY ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
ORDER BY TongSoTiet DESC, ph.MaPhong;
GO

-- Câu 15. Liệt kê lịch thi (TrangThai = N'Thi') của các lớp học phần kèm ngày thi, tiết thi, phòng thi và giáo viên
SELECT l.NgayHoc AS NgayThi, l.TietBatDau, l.TietKetThuc,
       ph.MaPhong, ph.TenPhong, hp.MaLHP, mh.TenMH,
       gv.HoTen AS GiangVienPhuTrach
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE l.TrangThai = N'Thi'
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 16. Thống kê số lượng buổi học sáng (tiết 1–6) và buổi học chiều (tiết 7–12) theo từng tòa nhà
SELECT ISNULL(ph.Toa, N'Chưa phân tòa') AS ToaNha,
       SUM(CASE WHEN l.TietBatDau <= 6 THEN 1 ELSE 0 END) AS SoBuoiSang,
       SUM(CASE WHEN l.TietBatDau >= 7 THEN 1 ELSE 0 END) AS SoBuoiChieu,
       COUNT(l.MaLich) AS TongSoBuoi
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY ph.Toa
ORDER BY TongSoBuoi DESC;
GO

-- Câu 17. Liệt kê các buổi giảng dạy diễn ra tại phòng H5-413 kèm tên môn học, lớp học phần và giáo viên
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc,
       hp.MaLHP, mh.TenMH, gv.HoTen, l.TrangThai
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE ph.MaPhong = 'H5-413' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 18. Đối chiếu số tiết đã xếp lịch thực tế (không tính Nghỉ và Thi) so với số tiết phân công của từng bản ghi
SELECT pc.MaPC, pc.MaLHP, mh.TenMH, gv.HoTen, pc.VaiTro,
       pc.SoTietPhanCong,
       ISNULL(SUM(l.SoTiet), 0) AS SoTietDaXepLich,
       pc.SoTietPhanCong - ISNULL(SUM(l.SoTiet), 0) AS ConChuaXep
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV  = pc.MaGV
LEFT JOIN dbo.LICHGIANGDAY AS l
       ON l.MaPC = pc.MaPC AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
WHERE pc.TrangThai = N'Đã duyệt'
GROUP BY pc.MaPC, pc.MaLHP, mh.TenMH, gv.HoTen, pc.VaiTro, pc.SoTietPhanCong
ORDER BY ConChuaXep DESC, pc.MaPC;
GO

-- Câu 19. Thống kê số lượt thao tác trên hệ thống theo từng tài khoản người dùng và vai trò (đối chiếu NHATKY_HETHONG)
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro,
       COUNT(nk.MaNK)   AS SoLuotThaoTac,
       MAX(nk.ThoiGian) AS LanThaoTacGanNhat
FROM dbo.NGUOIDUNG AS nd
LEFT JOIN dbo.NHATKY_HETHONG AS nk ON nk.TenDangNhap = nd.TenDangNhap
GROUP BY nd.MaND, nd.TenDangNhap, nd.VaiTro
ORDER BY SoLuotThaoTac DESC, nd.TenDangNhap;
GO

-- Câu 20. Thống kê tổng số lớp học phần, tổng số tín chỉ và tổng số tiết yêu cầu theo từng bộ môn trong năm học 2026-2027
SELECT k.TenKhoa, bm.MaBM, bm.TenBM,
       COUNT(DISTINCT hp.MaLHP) AS SoLopHocPhan,
       SUM(mh.SoTinChi)         AS TongTinChi,
       SUM(mh.TongSoTiet)       AS TongSoTietYeuCau
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.HOCKY      AS hk ON hk.MaHK  = hp.MaHK
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE hk.NamHoc = '2026-2027' AND hp.TrangThai <> N'Đã hủy'
GROUP BY k.TenKhoa, bm.MaBM, bm.TenBM
ORDER BY TongSoTietYeuCau DESC;
GO

-- Câu 21. Xếp hạng giáo viên theo tổng số tiết đã duyệt trong từng Khoa bằng CTE và hàm cửa sổ DENSE_RANK()
WITH TaiGiangDay AS (
    SELECT k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet,
           SUM(pc.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY k.TenKhoa, bm.TenBM, gv.MaGV, gv.HoTen, gv.DinhMucTiet
)
SELECT TenKhoa, TenBM, MaGV, HoTen, TongTiet, DinhMucTiet,
       DENSE_RANK() OVER (PARTITION BY TenKhoa
          ORDER BY TongTiet DESC) AS HangTrongKhoa
FROM TaiGiangDay
ORDER BY TenKhoa, HangTrongKhoa, MaGV;
GO

-- Câu 22. Tìm các giáo viên có tổng số tiết phân công lớn hơn mức trung bình của chính bộ môn mình công tác (CTE + Subquery tương quan)
WITH GioDayGV AS (
    SELECT gv.MaGV, gv.HoTen, gv.MaBM, bm.TenBM,
           SUM(pc.SoTietPhanCong) AS TongTiet
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY gv.MaGV, gv.HoTen, gv.MaBM, bm.TenBM
)
SELECT g.MaGV, g.HoTen, g.TenBM, g.TongTiet,
       (SELECT CAST(AVG(CAST(g2.TongTiet AS FLOAT)) AS DECIMAL(10,1))
        FROM GioDayGV AS g2 WHERE g2.MaBM = g.MaBM) AS TrungBinhBoMon
FROM GioDayGV AS g
WHERE g.TongTiet > (
    SELECT AVG(CAST(g2.TongTiet AS FLOAT))
    FROM GioDayGV AS g2 WHERE g2.MaBM = g.MaBM
)
ORDER BY g.TenBM, g.TongTiet DESC;
GO

-- Câu 23. Tìm các phòng học còn trống và đủ sức chứa cho lớp học phần 03EG vào sáng ngày 14/09/2026 (tiết 1–3) bằng NOT EXISTS
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
FROM dbo.PHONGHOC   AS ph
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = '03EG'
WHERE ph.SucChua >= hp.SiSoToiDa
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.LICHGIANGDAY AS l
      WHERE l.MaPhong = ph.MaPhong
        AND l.NgayHoc = '2026-09-14'
        AND l.TrangThai <> N'Nghỉ'
        AND l.TietBatDau <= 3 AND l.TietKetThuc >= 1
  )
ORDER BY ph.SucChua ASC, ph.MaPhong;
GO

-- Câu 24. Lập bảng xoay chéo (PIVOT) thống kê tổng số tiết giảng dạy của từng phòng học theo các tháng 8–12 năm 2026
SELECT MaPhong, TenPhong,
       ISNULL([8],  0) AS Thang08,
       ISNULL([9],  0) AS Thang09,
       ISNULL([10], 0) AS Thang10,
       ISNULL([11], 0) AS Thang11,
       ISNULL([12], 0) AS Thang12
FROM (
    SELECT ph.MaPhong, ph.TenPhong, MONTH(l.NgayHoc) AS Thang, l.SoTiet
    FROM dbo.LICHGIANGDAY AS l
    JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
    WHERE YEAR(l.NgayHoc) = 2026
      AND MONTH(l.NgayHoc) IN (8, 9, 10, 11, 12)
      AND l.TrangThai <> N'Nghỉ'
) AS Nguon
PIVOT (
    SUM(SoTiet) FOR Thang IN ([8], [9], [10], [11], [12])
) AS BangXoay
ORDER BY (ISNULL([8],0)+ISNULL([9],0)+ISNULL([10],0)+ISNULL([11],0)+ISNULL([12],0)) DESC;
GO

-- Câu 25. Tính lũy kế (Running Total) số tiết giảng dạy theo từng ngày của lớp học phần 03EG bằng SUM() OVER
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, l.SoTiet,
       SUM(l.SoTiet) OVER (
           PARTITION BY pc.MaLHP
           ORDER BY l.NgayHoc, l.TietBatDau
           ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
       ) AS TietLuyKe,
       mh.TongSoTiet AS TietYeuCau
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
WHERE pc.MaLHP = '03EG' AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 26. Báo cáo tổng hợp số lớp học phần và tổng số tiết phân công đa cấp Khoa → Bộ môn → Vai trò bằng GROUP BY ROLLUP
SELECT ISNULL(k.TenKhoa, N'[Tổng toàn Học viện]') AS Khoa,
       ISNULL(bm.TenBM,  N'[Tổng cấp Khoa]')       AS BoMon,
       ISNULL(pc.VaiTro, N'[Tổng cấp Bộ môn]')     AS VaiTro,
       COUNT(DISTINCT pc.MaLHP) AS SoLopHocPhan,
       SUM(pc.SoTietPhanCong)   AS TongSoTiet
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY ROLLUP (k.TenKhoa, bm.TenBM, pc.VaiTro);
GO

-- Câu 27. Tìm các giáo viên đang giảng dạy nhưng chưa được phân công bất kỳ lớp học phần nào trong học kỳ HK1_2627 (NOT EXISTS)
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.PHANCONGGIANGDAY AS pc
      JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
      WHERE pc.MaGV = gv.MaGV
        AND hp.MaHK = 'HK1_2627'
        AND pc.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
  )
ORDER BY k.TenKhoa, bm.TenBM, gv.MaGV;
GO

-- Câu 28. Tìm các lớp học phần có tổng sĩ số học viên ghép lớn hơn hoặc bằng sức chứa của tất cả các phòng Thực hành (ALL)
SELECT hp.MaLHP, hp.TenLop, mh.TenMH, SUM(lcn.SiSo) AS TongSiSoGhep
FROM dbo.LOPHOCPHAN     AS hp
JOIN dbo.MONHOC         AS mh  ON mh.MaMH   = hp.MaMH
JOIN dbo.LHP_LCN        AS g   ON g.MaLHP   = hp.MaLHP
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = g.MaLCN
GROUP BY hp.MaLHP, hp.TenLop, mh.TenMH
HAVING SUM(lcn.SiSo) >= ALL (
    SELECT ph.SucChua FROM dbo.PHONGHOC AS ph
        WHERE ph.LoaiPhong = N'Thực hành'
)
ORDER BY TongSiSoGhep DESC;
GO

-- Câu 29. Phân tích tiến độ phân công và tiến độ xếp lịch của từng lớp học phần trong HK1_2627 bằng OUTER APPLY đa tầng
SELECT hp.MaLHP, mh.TenMH, mh.TongSoTiet AS TietYeuCau,
       ISNULL(pc.TietGC,   0) AS TietGiangChinhDuyet,
       ISNULL(pc.ChoDuyet, 0) AS SoDeXuatChoDuyet,
       ISNULL(lg.TietLich, 0) AS TietDaXepLich,
       CASE
           WHEN ISNULL(pc.TietGC, 0) = 0             THEN N'Chưa phân công'
           WHEN ISNULL(pc.TietGC, 0) < mh.TongSoTiet THEN N'Thiếu tiết'
           WHEN ISNULL(pc.TietGC, 0) = mh.TongSoTiet THEN N'Đủ tiết'
           ELSE N'Vượt tiết'
       END AS TrangThaiPhanCong
FROM dbo.LOPHOCPHAN AS hp
JOIN dbo.MONHOC     AS mh ON mh.MaMH = hp.MaMH
OUTER APPLY (
    SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt'
        AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong
        ELSE 0 END) AS TietGC,
           SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1
          ELSE 0 END) AS ChoDuyet
    FROM dbo.PHANCONGGIANGDAY AS p
    WHERE p.MaLHP = hp.MaLHP
) AS pc
OUTER APPLY (
    SELECT SUM(l.SoTiet) AS TietLich
    FROM dbo.LICHGIANGDAY     AS l
    JOIN dbo.PHANCONGGIANGDAY AS p2 ON p2.MaPC = l.MaPC
    WHERE p2.MaLHP = hp.MaLHP AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
) AS lg
WHERE hp.MaHK = 'HK1_2627'
ORDER BY TrangThaiPhanCong, hp.MaLHP;
GO

-- Câu 30. Tìm ba ngày có tổng số tiết cao nhất, kể cả các ngày đồng hạng ở vị trí cuối, và liệt kê lớp học phần tương ứng
SELECT TOP (3) WITH TIES
       l.NgayHoc,
       COUNT(l.MaLich) AS SoBuoiHoc,
       SUM(l.SoTiet)   AS TongSoTietTrongNgay,
       STRING_AGG(CAST(pc.MaLHP AS NVARCHAR(MAX)), N', ')
           WITHIN GROUP (ORDER BY l.TietBatDau) AS DanhSachLop
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY l.NgayHoc
ORDER BY TongSoTietTrongNgay DESC;
GO

-- Câu 31. Ngăn hai buổi học trùng phòng và giao nhau về tiết học
-- CREATE   TRIGGER dbo.trg_Lich_KiemTraTrungPhong
-- ON dbo.LICHGIANGDAY
-- AFTER INSERT, UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT (UPDATE(MaPhong) OR UPDATE(NgayHoc) OR UPDATE(TietBatDau)
--             OR UPDATE(TietKetThuc) OR UPDATE(TrangThai)) RETURN;
--     IF EXISTS (
--         SELECT 1
--         FROM inserted AS i
--         JOIN dbo.LICHGIANGDAY AS l WITH (UPDLOCK, HOLDLOCK)
--           ON l.MaPhong = i.MaPhong AND l.NgayHoc = i.NgayHoc
--           AND l.MaLich <> i.MaLich
--          AND l.TietBatDau <= i.TietKetThuc AND i.TietBatDau <= l.TietKetThuc
--         WHERE i.TrangThai <> N'Nghỉ' AND l.TrangThai <> N'Nghỉ'
--     )
--         THROW 51005, N'Phòng đã có lịch trùng tiết trong ngày.', 1;
-- END;

-- Câu 32. Kiểm soát phân công đã duyệt trùng giáo viên và lớp học phần
-- CREATE   TRIGGER dbo.trg_PhanCong_ChongTrungDuyet
-- ON dbo.PHANCONGGIANGDAY AFTER INSERT, UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT (UPDATE(MaGV) OR UPDATE(MaLHP) OR UPDATE(TrangThai)) RETURN;
--     IF EXISTS (
--         SELECT 1 FROM inserted AS i
--         JOIN dbo.PHANCONGGIANGDAY AS p WITH (UPDLOCK, HOLDLOCK)
--           ON p.MaGV = i.MaGV AND p.MaLHP = i.MaLHP AND p.MaPC <> i.MaPC
--         WHERE i.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
--           AND p.TrangThai IN (N'Chờ duyệt', N'Đã duyệt')
--     )
--         THROW 51004,
--  N'Giáo viên đã có phân công đang chờ duyệt hoặc đã duyệt trong lớp học phần.', 1;
-- END;

-- Câu 33. Kiểm tra khóa tuyển sinh khi ghép lớp
-- CREATE   TRIGGER dbo.trg_LHP_LCN_CungKhoa
-- ON dbo.LHP_LCN AFTER INSERT, UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF EXISTS (
--         SELECT g.MaLHP FROM dbo.LHP_LCN g WITH (UPDLOCK, HOLDLOCK)
--         JOIN dbo.LOPCHUYENNGANH l WITH (HOLDLOCK) ON l.MaLCN = g.MaLCN
--         WHERE g.MaLHP IN (SELECT MaLHP FROM inserted)
--         GROUP BY g.MaLHP HAVING MIN(l.KhoaHoc) <> MAX(l.KhoaHoc)
--     ) THROW 51005,
--         N'Chỉ được ghép các lớp chuyên ngành cùng khóa tuyển sinh.', 1;
-- END;

-- Câu 34. Kiểm soát việc đổi khóa của lớp chuyên ngành đã ghép
-- CREATE   TRIGGER dbo.trg_LCN_DoiKhoaKhiDaGhep
-- ON dbo.LOPCHUYENNGANH AFTER UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT UPDATE(KhoaHoc) RETURN;
--     IF EXISTS (
--         SELECT 1 FROM inserted i JOIN deleted d ON d.MaLCN = i.MaLCN
--         JOIN dbo.LHP_LCN g WITH (UPDLOCK, HOLDLOCK) ON g.MaLCN = i.MaLCN
--         JOIN dbo.LHP_LCN khac WITH (HOLDLOCK) ON khac.MaLHP = g.MaLHP
--         JOIN dbo.LOPCHUYENNGANH l WITH (HOLDLOCK) ON l.MaLCN = khac.MaLCN
--         WHERE i.KhoaHoc <> d.KhoaHoc AND i.KhoaHoc <> l.KhoaHoc
--     ) THROW 51005,
--      N'Đổi khóa sẽ làm lớp học phần đang ghép có nhiều khóa tuyển sinh.', 1;
-- END;

-- Câu 35. Tính tiến độ phân công của một lớp học phần
-- CREATE   FUNCTION dbo.fn_TienDoLopHocPhan(@MaLHP varchar(15))
-- RETURNS TABLE
-- AS RETURN
-- (
--     SELECT hp.MaLHP, hp.TenLop, hp.MaMH, mh.TenMH, mh.MaBM, bm.TenBM,
--         bm.MaKhoa,
--            hp.MaHK, hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
--           hp.TrangThai AS TrangThaiLop,
--            ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH) AS SoTietYeuCau,
--            ISNULL(pc.TietGC, 0) AS TietGiangChinh, ISNULL(pc.TietTG,
--           0) AS TietTroGiang,
--            CASE WHEN ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) > ISNULL(pc.TietGC, 0)
--                 THEN ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) - ISNULL(pc.TietGC, 0)
--           ELSE 0 END AS SoTietConLai,
--            ISNULL(pc.SoGV, 0) AS SoGiaoVien,
--            CASE WHEN ISNULL(pc.SoDong, 0) = 0 AND ISNULL(pc.SoChoDuyet,
--           0) > 0 THEN N'Chờ duyệt'
--                 WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
--                 WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) AND ISNULL(pc.SoChoDuyet, 0) > 0
--           THEN N'Chờ duyệt'
--                 WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
--                 WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
--                 ELSE N'Vượt tiết' END AS TrangThaiPhanCong
--     FROM dbo.LOPHOCPHAN AS hp
--     JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
--     JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
--     JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
--     OUTER APPLY (
--         SELECT SUM(CASE WHEN p.TrangThai = N'Đã duyệt'
--           AND p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong
--           ELSE 0 END) AS TietGC,
--                SUM(CASE WHEN p.TrangThai = N'Đã duyệt'
--           AND p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong
--           ELSE 0 END) AS TietTG,
--                COUNT(DISTINCT CASE WHEN p.TrangThai = N'Đã duyệt'
--           THEN p.MaGV END) AS SoGV,
--                SUM(CASE WHEN p.TrangThai = N'Đã duyệt' THEN 1
--           ELSE 0 END) AS SoDong,
--                SUM(CASE WHEN p.TrangThai = N'Chờ duyệt' THEN 1
--           ELSE 0 END) AS SoChoDuyet
--         FROM dbo.PHANCONGGIANGDAY AS p WHERE p.MaLHP = hp.MaLHP
--     ) AS pc
--     WHERE hp.MaLHP = @MaLHP
-- );

-- Câu 36. Tổng hợp khối lượng giảng dạy của giáo viên
-- CREATE   FUNCTION dbo.fn_KhoiLuongGiaoVien(@MaHK varchar(10))
-- RETURNS TABLE
-- AS
-- RETURN
-- (
--     SELECT p.MaGV,
--            COUNT(DISTINCT p.MaLHP) AS SoLop,
--            SUM(CASE WHEN p.VaiTro = N'Giảng chính' THEN p.SoTietPhanCong
--           ELSE 0 END) AS TietGiangChinh,
--            SUM(CASE WHEN p.VaiTro = N'Trợ giảng' THEN p.SoTietPhanCong
--           ELSE 0 END) AS TietTroGiang,
--            SUM(p.SoTietPhanCong) AS TongTiet
--     FROM dbo.PHANCONGGIANGDAY AS p
--     JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
--     WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
--         AND (@MaHK IS NULL OR hp.MaHK = @MaHK)
--     GROUP BY p.MaGV
-- );

-- Câu 37. Ghi nhận phân công giảng dạy theo lớp học phần
-- CREATE   PROCEDURE dbo.sp_PhanCongGiangDay
--     @MaND varchar(10), @MaLHP varchar(15), @MaGV varchar(10),
--     @VaiTro nvarchar(20), @SoTietPhanCong int, @NgayPhanCong date
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     SET XACT_ABORT ON;
--     BEGIN TRY
--         BEGIN TRANSACTION;
--         IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
--           WHERE MaND = @MaND AND TrangThai = N'Hoạt động'
--           AND VaiTro = N'Admin')
--             THROW 51001, N'Không có quyền thực hiện.', 1;
--         IF @VaiTro NOT IN (N'Giảng chính', N'Trợ giảng')
--           OR @SoTietPhanCong <= 0 OR @NgayPhanCong IS NULL
--             THROW 51004, N'Thông tin phân công không hợp lệ.', 1;
--         DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int,
--           @MaBMLop varchar(20),
--                 @MaHKLop varchar(10), @MaMHLop varchar(10),
--           @TrangThaiGV nvarchar(20);
--         SELECT @TrangThaiLop = hp.TrangThai,
--           @SoTietYeuCau = ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
--                @MaBMLop = mh.MaBM, @MaHKLop = hp.MaHK, @MaMHLop = hp.MaMH
--         FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
--         JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
--         WHERE hp.MaLHP = @MaLHP;
--         IF @TrangThaiLop IS NULL THROW 51006,
--           N'Lớp học phần không tồn tại.', 1;
--         IF @TrangThaiLop <> N'Đang mở' THROW 51006,
--           N'Lớp học phần không đang mở.', 1;
--         IF NOT EXISTS (
--             SELECT 1
--             FROM dbo.PHIEUPHANCONG AS pp WITH (HOLDLOCK)
--             JOIN dbo.CHITIET_PHIEUPHANCONG AS ct WITH (HOLDLOCK)
--           ON ct.MaPhieu = pp.MaPhieu
--             WHERE pp.MaHK = @MaHKLop AND pp.MaBM = @MaBMLop
--           AND pp.TrangThai = N'Đã duyệt'
--               AND ct.MaMH = @MaMHLop AND ct.MaGV = @MaGV)
--             THROW 51006,
--           N'Chưa có phiếu đã duyệt cho môn và giảng viên này.', 1;
--         SELECT @TrangThaiGV = gv.TrangThai FROM dbo.GIAOVIEN AS gv
--           WITH (UPDLOCK, HOLDLOCK) WHERE gv.MaGV = @MaGV;
--         IF @TrangThaiGV IS NULL THROW 51006, N'Giáo viên không tồn tại.', 1;
--         IF @TrangThaiGV <> N'Đang giảng dạy' THROW 51005,
--           N'Giáo viên không đang giảng dạy.', 1;
--         IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK,
--           HOLDLOCK) WHERE MaLHP = @MaLHP AND MaGV = @MaGV
--           AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt'))
--             THROW 51004,
--           N'Giáo viên đã được phân công ở lớp học phần này.', 1;
--         DECLARE @TongGC int = 0, @TongTG int = 0;
--         SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính'
--           THEN SoTietPhanCong ELSE 0 END), 0),
--                @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng'
--           THEN SoTietPhanCong ELSE 0 END), 0)
--         FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP
--           AND TrangThai IN (N'Chờ duyệt', N'Đã duyệt');
--         IF @VaiTro = N'Giảng chính'
--           AND @TongGC + @SoTietPhanCong > @SoTietYeuCau
--             THROW 51004, N'Tổng tiết giảng chính vượt số tiết yêu cầu.', 1;
--         IF @VaiTro = N'Trợ giảng'
--           AND @TongTG + @SoTietPhanCong > @SoTietYeuCau
--             THROW 51004, N'Tổng tiết trợ giảng vượt số tiết môn học.', 1;
--         INSERT dbo.PHANCONGGIANGDAY (MaLHP, MaGV, VaiTro, SoTietPhanCong,
--           NgayPhanCong, TrangThai, NguoiDeXuat, NguoiDuyet, NgayDuyet)
--         VALUES (@MaLHP, @MaGV, @VaiTro, @SoTietPhanCong, @NgayPhanCong,
--           N'Đã duyệt', @MaND, @MaND, SYSDATETIME());
--         DECLARE @MaPC int = CAST(SCOPE_IDENTITY() AS int);
--         DECLARE @DuyetGC int = 0, @DuyetTG int = 0;
--         SELECT @DuyetGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính'
--           THEN SoTietPhanCong ELSE 0 END), 0),
--                @DuyetTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng'
--           THEN SoTietPhanCong ELSE 0 END), 0)
--         FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt';
--         SELECT @MaPC AS MaPC, @DuyetGC AS TietGiangChinh,
--           @DuyetTG AS TietTroGiang,
--                CASE WHEN @SoTietYeuCau > @DuyetGC
--           THEN @SoTietYeuCau - @DuyetGC ELSE 0 END AS SoTietConLai;
--         COMMIT;
--     END TRY
--     BEGIN CATCH
--         IF XACT_STATE() <> 0 ROLLBACK;
--         THROW;
--     END CATCH
-- END;

-- Câu 38. Thêm buổi học và kiểm tra các điều kiện lập lịch
-- CREATE   PROCEDURE dbo.sp_ThemLichGiangDay
--     @MaND varchar(10), @MaLHP varchar(15), @MaPhong varchar(10),
--         @NgayHoc date,
--     @TietBatDau tinyint, @TietKetThuc tinyint, @TrangThai nvarchar(50),
--     @MaGVKiemTra varchar(10) = NULL, @MaPC int = NULL
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     SET XACT_ABORT ON;
--     BEGIN TRY
--         BEGIN TRANSACTION;
--         IF NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WITH (HOLDLOCK)
--           WHERE MaND = @MaND AND VaiTro = N'Admin'
--           AND TrangThai = N'Hoạt động')
--             THROW 51001,
--       N'Chỉ Phòng Đào tạo (Admin) mới có quyền thêm buổi giảng dạy mới.', 1;
--         IF @TrangThai NOT IN (N'Bình thường', N'Đã học', N'Nghỉ', N'Thi')
--           OR @NgayHoc IS NULL
--            OR @TietBatDau < 1 OR @TietBatDau > 12 OR @TietKetThuc < 1
--           OR @TietKetThuc > 12 OR @TietBatDau > @TietKetThuc
--             THROW 51004,
--   N'Ngày học, khoảng tiết (1-12) hoặc trạng thái buổi học không hợp lệ.', 1;
--         DECLARE @KhoaNgay nvarchar(40) = N'MTA_LICH_' +
--           CONVERT(nvarchar(10), @NgayHoc, 120);
--         EXEC sys.sp_getapplock @Resource = @KhoaNgay,
--           @LockMode = 'Exclusive', @LockOwner = 'Transaction',
--           @LockTimeout = 10000;
--         DECLARE @TrangThaiLop nvarchar(20), @NgayBD date, @NgayKT date,
--           @SiSoToiDa int;
--         SELECT @TrangThaiLop = hp.TrangThai, @NgayBD = hk.NgayBatDau,
--           @NgayKT = hk.NgayKetThuc, @SiSoToiDa = hp.SiSoToiDa
--         FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
--         JOIN dbo.HOCKY AS hk WITH (HOLDLOCK) ON hk.MaHK = hp.MaHK
--         WHERE hp.MaLHP = @MaLHP;
--         IF @TrangThaiLop IS NULL THROW 51006,
--           N'Lớp học phần không tồn tại.', 1;
--         IF @TrangThaiLop <> N'Đang mở' THROW 51006,
--           N'Chỉ lập lịch cho lớp học phần đang mở.', 1;
--         IF @NgayHoc < @NgayBD OR @NgayHoc > @NgayKT THROW 51006,
--           N'Ngày học nằm ngoài thời gian của học kỳ.', 1;
--         DECLARE @SoLop int = 0, @TongGhep int = 0, @SiSoApDung int;
--         SELECT @SoLop = COUNT(*), @TongGhep = ISNULL(SUM(lcn.SiSo), 0)
--         FROM dbo.LHP_LCN AS gl WITH (HOLDLOCK)
--         JOIN dbo.LOPCHUYENNGANH AS lcn WITH (UPDLOCK, HOLDLOCK)
--           ON lcn.MaLCN = gl.MaLCN WHERE gl.MaLHP = @MaLHP;
--         SET @SiSoApDung = CASE WHEN @SoLop > 0 THEN @TongGhep
--           ELSE @SiSoToiDa END;
--         -- Đọc danh sách GV của lớp trước (không giữ RangeS-S trên PHANCONGGIANGDAY) rồi khóa GIAOVIEN (UPDLOCK, HOLDLOCK) trước khi kiểm tra PHANCONGGIANGDAY để triệt tiêu deadlock với sp_PhanCong_Duyet
--         DECLARE @DsGvLock TABLE (MaGV varchar(10) PRIMARY KEY);
--         INSERT INTO @DsGvLock (MaGV)
--         SELECT DISTINCT MaGV FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt';
--         DECLARE @KhoaGvCheck nvarchar(20);
--         SELECT @KhoaGvCheck = MAX(gv.TrangThai)
--         FROM dbo.GIAOVIEN AS gv WITH (UPDLOCK, HOLDLOCK)
--         JOIN @DsGvLock AS d ON d.MaGV = gv.MaGV;
--         DECLARE @SoPC int = 0, @MaGVBuoi varchar(10) = NULL;
--         SELECT @SoPC = COUNT(*)
--         FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
--         WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt';
--         IF @SoPC = 0 THROW 51006,
--  N'Lớp học phần chưa có phân công giảng dạy đã duyệt nên chưa thể lập lịch.', 1;
--         IF @MaPC IS NOT NULL
--         BEGIN
--             SELECT @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY
--           WITH (HOLDLOCK)
--             WHERE MaPC = @MaPC AND MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt' AND (@MaGVKiemTra IS NULL
--           OR MaGV = @MaGVKiemTra);
--             IF @MaGVBuoi IS NULL THROW 51006,
--       N'Phân công được chọn không hợp lệ hoặc không thuộc lớp học phần.', 1;
--         END
--         ELSE IF @MaGVKiemTra IS NOT NULL
--         BEGIN
--             SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV
--           FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
--             WHERE MaLHP = @MaLHP AND MaGV = @MaGVKiemTra
--           AND TrangThai = N'Đã duyệt';
--             IF @MaPC IS NULL THROW 51006,
--  N'Giáo viên được chọn không thuộc phân công đang duyệt của lớp học phần.', 1;
--         END
--         ELSE
--         BEGIN
--             SELECT TOP (1) @MaPC = MaPC, @MaGVBuoi = MaGV
--           FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
--             WHERE MaLHP = @MaLHP AND TrangThai = N'Đã duyệt'
--             ORDER BY CASE WHEN VaiTro = N'Giảng chính' THEN 0 ELSE 1 END,
--           MaPC;
--         END
--         DECLARE @SucChua int;
--         SELECT @SucChua = SucChua FROM dbo.PHONGHOC WITH (UPDLOCK,
--           HOLDLOCK) WHERE MaPhong = @MaPhong;
--         IF @SucChua IS NULL THROW 51006, N'Phòng học không tồn tại.', 1;
--         IF @TrangThai <> N'Nghỉ'
--         BEGIN
--             IF @SiSoApDung > @SucChua
--                 THROW 51005,
--           N'Sức chứa phòng nhỏ hơn sĩ số áp dụng của lớp học phần.', 1;
--             DECLARE @LhpTrung nvarchar(20), @TuTrung tinyint,
--           @DenTrung tinyint, @TenTrung nvarchar(150);
--             SELECT TOP (1) @TuTrung = l2.TietBatDau,
--           @DenTrung = l2.TietKetThuc
--             FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--             JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK)
--           ON pcL2.MaPC = l2.MaPC
--             WHERE pcL2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--               AND l2.TietBatDau <= @TietKetThuc
--           AND @TietBatDau <= l2.TietKetThuc;
--             IF @TuTrung IS NOT NULL THROW 51005,
--    N'Lớp học phần đã có buổi giảng dạy trùng thời gian trong cùng ngày.', 1;
--             SELECT TOP (1) @LhpTrung = pcL2.MaLHP,
--           @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
--             FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--             JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK)
--           ON pcL2.MaPC = l2.MaPC
--             WHERE l2.MaPhong = @MaPhong AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--               AND l2.TietBatDau <= @TietKetThuc
--           AND @TietBatDau <= l2.TietKetThuc;
--             IF @LhpTrung IS NOT NULL THROW 51005,
--           N'Trùng lịch phòng học với lớp khác trong cùng khung tiết.', 1;
--             IF @MaGVBuoi IS NOT NULL
--                 SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + @MaGVBuoi +
--           N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau,
--           @DenTrung = l2.TietKetThuc
--                 FROM dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--                 JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK)
--           ON pc2b.MaPC = l2.MaPC
--                 JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = @MaGVBuoi
--                 WHERE pc2b.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--                   AND l2.TietBatDau <= @TietKetThuc
--           AND @TietBatDau <= l2.TietKetThuc
--                   AND pc2b.MaGV = @MaGVBuoi;
--             ELSE
--                 SELECT TOP (1) @TenTrung = gv.HoTen + N' (' + pc1.MaGV +
--           N')', @LhpTrung = pc2b.MaLHP, @TuTrung = l2.TietBatDau,
--           @DenTrung = l2.TietKetThuc
--                 FROM dbo.PHANCONGGIANGDAY AS pc1 WITH (HOLDLOCK)
--                 JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc1.MaGV
--                 JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK)
--           ON pc2b.MaLHP <> @MaLHP AND pc2b.MaGV = pc1.MaGV
--                 JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--           ON l2.MaPC = pc2b.MaPC AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--                     AND l2.TietBatDau <= @TietKetThuc
--           AND @TietBatDau <= l2.TietKetThuc
--                 WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt';
--             IF @LhpTrung IS NOT NULL
--             BEGIN
--                 DECLARE @LoiGv nvarchar(240) = N'Trùng lịch giáo viên ' +
--           @TenTrung + N' với lớp ' + @LhpTrung + N' (tiết ' +
--           CAST(@TuTrung AS nvarchar(5)) + N'-' + CAST(@DenTrung AS
--           nvarchar(5)) + N').';
--                 THROW 51005, @LoiGv, 1;
--             END
--             SELECT TOP (1) @TenTrung = g1.MaLCN, @LhpTrung = pcL2.MaLHP,
--           @TuTrung = l2.TietBatDau, @DenTrung = l2.TietKetThuc
--             FROM dbo.LHP_LCN AS g1 WITH (HOLDLOCK)
--             JOIN dbo.LHP_LCN AS g2 WITH (HOLDLOCK) ON g2.MaLCN = g1.MaLCN
--           AND g2.MaLHP <> @MaLHP
--             JOIN dbo.PHANCONGGIANGDAY AS pcL2 WITH (HOLDLOCK)
--           ON pcL2.MaLHP = g2.MaLHP
--             JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--           ON l2.MaPC = pcL2.MaPC AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--                 AND l2.TietBatDau <= @TietKetThuc
--           AND @TietBatDau <= l2.TietKetThuc
--             WHERE g1.MaLHP = @MaLHP;
--             IF @LhpTrung IS NOT NULL THROW 51005,
--         N'Trùng lịch lớp chuyên ngành ghép chung với lớp học phần khác.', 1;
--         END
--         INSERT dbo.LICHGIANGDAY (MaPhong, NgayHoc, TietBatDau, TietKetThuc,
--           TrangThai, MaPC)
--         VALUES (@MaPhong, @NgayHoc, @TietBatDau, @TietKetThuc, @TrangThai,
--           @MaPC);
--         SELECT CAST(SCOPE_IDENTITY() AS int) AS MaLich;
--         COMMIT;
--     END TRY
--     BEGIN CATCH
--         IF XACT_STATE() <> 0 ROLLBACK;
--         THROW;
--     END CATCH
-- END;

-- Câu 39. Gợi ý giáo viên cho lớp học phần
-- CREATE   PROCEDURE dbo.sp_GoiY_PhanCong
--     @MaND varchar(10),
--     @MaLHP varchar(15)
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     DECLARE @VaiTro nvarchar(30), @MaBMND varchar(20),
--         @MaKhoaND varchar(10);
--     SELECT @VaiTro = nd.VaiTro, @MaBMND = gv.MaBM, @MaKhoaND = bmND.MaKhoa
--     FROM dbo.NGUOIDUNG AS nd
--     LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
--     LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gv.MaBM
--     WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--         AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
--     IF @VaiTro IS NULL
--         THROW 51001, N'Tài khoản không có quyền nhận gợi ý phân công.', 1;
--     DECLARE @MaBM varchar(20), @MaKhoa varchar(10), @MaHK varchar(10);
--     SELECT @MaBM = mh.MaBM, @MaKhoa = bm.MaKhoa, @MaHK = hp.MaHK
--     FROM dbo.LOPHOCPHAN AS hp
--     JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
--     JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
--     WHERE hp.MaLHP = @MaLHP;
--     IF @MaBM IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
--     IF @VaiTro = N'Trưởng khoa' AND (@MaKhoaND IS NULL
--         OR @MaKhoa <> @MaKhoaND)
--         THROW 51001,
--   N'Trưởng khoa chỉ được nhận gợi ý giảng viên cho lớp thuộc khoa mình.', 1;
--     IF @VaiTro = N'Chủ nhiệm bộ môn' AND (@MaBMND IS NULL
--         OR @MaBM <> @MaBMND)
--         THROW 51001,
--  N'Chủ nhiệm bộ môn chỉ được nhận gợi ý giảng viên cho lớp thuộc bộ môn mình.', 1;
--     SELECT TOP (15)
--         gv.MaGV, gv.HoTen, ISNULL(gv.HocVi, N'') AS HocVi, bm.TenBM,
--         CAST(CASE WHEN gv.MaBM = @MaBM THEN 1
--           ELSE 0 END AS bit) AS CungBoMon,
--         tk.Tong AS TongTietHK, gv.DinhMucTiet,
--           gv.DinhMucTiet - tk.Tong AS ConDinhMuc,
--         (CASE WHEN gv.MaBM = @MaBM THEN N'Cùng bộ môn'
--           WHEN bm.MaKhoa = @MaKhoa THEN N'Cùng khoa' ELSE N'Ngoài khoa' END
--          + CASE WHEN gv.DinhMucTiet - tk.Tong > 0
--           THEN N' · Còn ' + CAST(gv.DinhMucTiet - tk.Tong AS nvarchar(10))
--           + N' tiết định mức'
--                 ELSE N' · Đã đạt/vượt định mức' END) AS LyDo
--     FROM dbo.GIAOVIEN AS gv
--     JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--     OUTER APPLY (
--         SELECT ISNULL(SUM(pc2.SoTietPhanCong), 0) AS Tong
--         FROM dbo.PHANCONGGIANGDAY AS pc2
--         JOIN dbo.LOPHOCPHAN AS hp2 ON hp2.MaLHP = pc2.MaLHP
--         WHERE pc2.MaGV = gv.MaGV AND pc2.TrangThai = N'Đã duyệt'
--           AND hp2.MaHK = @MaHK
--     ) AS tk
--     WHERE gv.TrangThai = N'Đang giảng dạy'
--       AND (@VaiTro = N'Admin'
--            OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
--            OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND))
--       AND (@VaiTro <> N'Trưởng khoa' OR NOT EXISTS (
--           SELECT 1 FROM dbo.NGUOIDUNG AS ndA
--           WHERE ndA.MaGV = gv.MaGV AND ndA.TrangThai = N'Hoạt động'
--           AND ndA.VaiTro = N'Admin'))
--       AND (@VaiTro <> N'Chủ nhiệm bộ môn' OR NOT EXISTS (
--           SELECT 1 FROM dbo.NGUOIDUNG AS ndC
--           WHERE ndC.MaGV = gv.MaGV AND ndC.TrangThai = N'Hoạt động'
--           AND ndC.VaiTro IN (N'Admin', N'Trưởng khoa')))
--       AND NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc
--           WHERE pc.MaLHP = @MaLHP AND pc.MaGV = gv.MaGV
--           AND pc.TrangThai IN (N'Chờ duyệt', N'Đã duyệt'))
--     ORDER BY CASE WHEN gv.MaBM = @MaBM THEN 1 ELSE 0 END DESC,
--              CASE WHEN bm.MaKhoa = @MaKhoa THEN 1 ELSE 0 END DESC,
--              CASE WHEN gv.DinhMucTiet - tk.Tong > 0 THEN 1 ELSE 0 END DESC,
--              tk.Tong ASC, gv.HoTen ASC;
-- END;

-- Câu 40. Thống kê giờ dạy theo học kỳ
-- CREATE   PROCEDURE dbo.sp_ThongKeGioDay
--     @MaND varchar(10), @LocHK varchar(10) = NULL,
--     @LocKhoa varchar(10) = NULL, @LocBM varchar(20) = NULL,
--         @LocGV varchar(10) = NULL
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--         DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10),
--           @MaBMND varchar(20);
--         SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
--         FROM dbo.NGUOIDUNG AS nd
--         LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
--         LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--           AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
--         IF @VaiTro IS NULL
--             THROW 51001, N'Tài khoản không có quyền xem thống kê đào tạo.',
--           1;
--         IF @VaiTro = N'Trưởng khoa'
--         BEGIN
--             IF @LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL
--           OR @LocKhoa <> @MaKhoaND)
--                 THROW 51001,
--           N'Trưởng khoa chỉ được phép xem thống kê thuộc khoa của mình.',
--           1;
--             SET @LocKhoa = ISNULL(@MaKhoaND, '');
--         END
--         ELSE IF @VaiTro = N'Chủ nhiệm bộ môn'
--         BEGIN
--             IF (@LocKhoa IS NOT NULL AND (@MaKhoaND IS NULL
--           OR @LocKhoa <> @MaKhoaND))
--                OR (@LocBM IS NOT NULL AND (@MaBMND IS NULL
--           OR @LocBM <> @MaBMND))
--                 THROW 51001,
--    N'Chủ nhiệm bộ môn chỉ được phép xem thống kê thuộc bộ môn của mình.', 1;
--             SET @LocKhoa = ISNULL(@MaKhoaND, '');
--             SET @LocBM = ISNULL(@MaBMND, '');
--         END
--         SELECT COUNT(*) AS TongGiaoVien,
--                ISNULL(SUM(CASE WHEN ISNULL(gpc.TongTiet, 0) > 0 THEN 1
--           ELSE 0 END), 0) AS SoGiaoVienCoPhanCong,
--                ISNULL(SUM(ISNULL(gpc.TietGC, 0)), 0) AS TongTietGiangChinh,
--                ISNULL(SUM(ISNULL(gpc.TietTG, 0)), 0) AS TongTietTroGiang,
--                ISNULL(SUM(ISNULL(gpc.TongTiet, 0)), 0) AS TongTiet,
--                CASE WHEN COUNT(*) = 0 THEN CAST(0.0 AS decimal(10,1))
--                     ELSE CAST(ISNULL(SUM(ISNULL(gpc.TongTiet, 0)),
--           0) * 1.0 / COUNT(*) AS decimal(10,1)) END AS TietTrungBinh
--         FROM dbo.GIAOVIEN AS gv
--         JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         LEFT JOIN (
--             SELECT p.MaGV,
--                    SUM(CASE WHEN p.VaiTro = N'Giảng chính'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
--                    SUM(CASE WHEN p.VaiTro = N'Trợ giảng'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
--                    SUM(p.SoTietPhanCong) AS TongTiet
--             FROM dbo.PHANCONGGIANGDAY AS p
--             JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
--             WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
--               AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
--             GROUP BY p.MaGV
--         ) AS gpc ON gpc.MaGV = gv.MaGV
--         WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
--           AND (@LocBM IS NULL OR gv.MaBM = @LocBM)
--           AND (@LocGV IS NULL OR gv.MaGV = @LocGV);
--         SELECT bm.MaBM, bm.TenBM,
--                COUNT(gv.MaGV) AS SoGiaoVien,
--                ISNULL(SUM(ISNULL(gpc.TietGC, 0)), 0) AS TietGiangChinh,
--                ISNULL(SUM(ISNULL(gpc.TietTG, 0)), 0) AS TietTroGiang,
--                ISNULL(SUM(ISNULL(gpc.TongTiet, 0)), 0) AS TongTiet
--         FROM dbo.BOMON AS bm
--         LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaBM = bm.MaBM
--           AND (@LocGV IS NULL OR gv.MaGV = @LocGV)
--         LEFT JOIN (
--             SELECT p.MaGV,
--                    SUM(CASE WHEN p.VaiTro = N'Giảng chính'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
--                    SUM(CASE WHEN p.VaiTro = N'Trợ giảng'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
--                    SUM(p.SoTietPhanCong) AS TongTiet
--             FROM dbo.PHANCONGGIANGDAY AS p
--             JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = p.MaLHP
--             WHERE p.TrangThai = N'Đã duyệt' AND hp.TrangThai <> N'Đã hủy'
--               AND (@LocHK IS NULL OR hp.MaHK = @LocHK)
--             GROUP BY p.MaGV
--         ) AS gpc ON gpc.MaGV = gv.MaGV
--         WHERE (@LocKhoa IS NULL OR bm.MaKhoa = @LocKhoa)
--           AND (@LocBM IS NULL OR bm.MaBM = @LocBM)
--         GROUP BY bm.MaBM, bm.TenBM
--         ORDER BY TongTiet DESC, bm.MaBM;
-- END;

-- Câu 41. Liệt kê danh sách giáo viên có học vị Tiến sĩ kèm bộ môn và khoa công tác
SELECT gv.MaGV, gv.HoTen, gv.HocVi, gv.DinhMucTiet, bm.TenBM, k.TenKhoa
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.HocVi IN (N'Tiến sĩ', N'PGS.TS', N'GS.TS')
ORDER BY k.TenKhoa, gv.HocVi, gv.HoTen;
GO

-- Câu 42. Thống kê số lượng môn học, tổng số tín chỉ và tổng số tiết lý thuyết/thực hành theo từng khoa
SELECT k.MaKhoa, k.TenKhoa,
       COUNT(mh.MaMH)             AS SoMonHoc,
       ISNULL(SUM(mh.SoTinChi),0) AS TongTinChi,
       ISNULL(SUM(mh.SoTietLT),0) AS TongTietLT,
       ISNULL(SUM(mh.SoTietTH),0) AS TongTietTH
FROM dbo.KHOA AS k
LEFT JOIN dbo.BOMON  AS bm ON bm.MaKhoa = k.MaKhoa
LEFT JOIN dbo.MONHOC AS mh ON mh.MaBM   = bm.MaBM
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY SoMonHoc DESC;
GO

-- Câu 43. Liệt kê các phòng học có sức chứa từ 100 trở lên kèm số buổi đã xếp lịch trong học kỳ HK1_2627
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua,
       COUNT(l.MaLich) AS SoBuoiTrongHK
FROM dbo.PHONGHOC AS ph
LEFT JOIN dbo.LICHGIANGDAY     AS l  ON l.MaPhong = ph.MaPhong
    AND l.TrangThai <> N'Nghỉ'
LEFT JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC   = l.MaPC
LEFT JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP  = pc.MaLHP
    AND hp.MaHK = 'HK1_2627'
WHERE ph.SucChua >= 100
GROUP BY ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua
ORDER BY SoBuoiTrongHK DESC, ph.SucChua DESC;
GO

-- Câu 44. Liệt kê các phiếu phân công bộ môn (PHIEUPHANCONG) kèm tên bộ môn, học kỳ và số môn trong phiếu
SELECT p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, p.TrangThai, p.HanNop,
       COUNT(ct.MaCT) AS SoChiTietMon,
       ISNULL(SUM(ct.SoTietPhanCong), 0) AS TongTietDeXuat
FROM dbo.PHIEUPHANCONG AS p
JOIN dbo.HOCKY         AS hk ON hk.MaHK   = p.MaHK
JOIN dbo.BOMON         AS bm ON bm.MaBM   = p.MaBM
LEFT JOIN dbo.CHITIET_PHIEUPHANCONG AS ct ON ct.MaPhieu = p.MaPhieu
GROUP BY p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, p.TrangThai, p.HanNop,
    p.NgayTao
ORDER BY p.NgayTao DESC, p.MaPhieu;
GO

-- Câu 45. Liệt kê chi tiết các dòng phân công trong phiếu (CHITIET_PHIEUPHANCONG) kèm môn học, giáo viên và trạng thái phiếu
SELECT p.MaPhieu, p.TrangThai AS TrangThaiPhieu, bm.TenBM,
       mh.MaMH, mh.TenMH, ct.SoTietMon,
       gv.MaGV, gv.HoTen AS GiangVienDeXuat, ct.VaiTro, ct.SoTietPhanCong
FROM dbo.CHITIET_PHIEUPHANCONG AS ct
JOIN dbo.PHIEUPHANCONG         AS p  ON p.MaPhieu = ct.MaPhieu
JOIN dbo.BOMON                 AS bm ON bm.MaBM   = p.MaBM
JOIN dbo.MONHOC                AS mh ON mh.MaMH   = ct.MaMH
LEFT JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV   = ct.MaGV
ORDER BY p.MaPhieu, mh.MaMH;
GO

-- Câu 46. Thống kê số lượng lớp học phần theo từng trạng thái (Đang mở, Đã đóng, Đã hủy) của mỗi học kỳ
SELECT hk.MaHK, hk.TenHK, hk.NamHoc,
       SUM(CASE WHEN hp.TrangThai = N'Đang mở' THEN 1
          ELSE 0 END) AS LopDangMo,
       SUM(CASE WHEN hp.TrangThai = N'Đã đóng' THEN 1
          ELSE 0 END) AS LopDaDong,
       SUM(CASE WHEN hp.TrangThai = N'Đã hủy'  THEN 1
          ELSE 0 END) AS LopDaHuy,
       COUNT(hp.MaLHP) AS TongLopHP
FROM dbo.HOCKY AS hk
LEFT JOIN dbo.LOPHOCPHAN AS hp ON hp.MaHK = hk.MaHK
GROUP BY hk.MaHK, hk.TenHK, hk.NamHoc, hk.NgayBatDau
ORDER BY hk.NgayBatDau DESC;
GO

-- Câu 47. Tìm các môn học chưa mở bất kỳ lớp học phần nào trong học kỳ HK2_2627 kèm tên bộ môn và khoa
SELECT mh.MaMH, mh.TenMH, mh.SoTinChi, bm.TenBM, k.TenKhoa
FROM dbo.MONHOC AS mh
JOIN dbo.BOMON  AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA   AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LOPHOCPHAN AS hp
       ON hp.MaMH = mh.MaMH AND hp.MaHK = 'HK2_2627'
WHERE hp.MaLHP IS NULL
ORDER BY k.TenKhoa, bm.TenBM, mh.MaMH;
GO

-- Câu 48. Liệt kê các lớp chuyên ngành khóa K60 kèm bộ môn, khoa và số lượng lớp học phần đã ghép
SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa,
       COUNT(g.MaLHP) AS SoLopHocPhanGhep
FROM dbo.LOPCHUYENNGANH AS lcn
JOIN dbo.BOMON          AS bm ON bm.MaBM  = lcn.MaBM
JOIN dbo.KHOA           AS k  ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.LHP_LCN   AS g  ON g.MaLCN  = lcn.MaLCN
WHERE lcn.KhoaHoc = 'K60'
GROUP BY lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa
ORDER BY SoLopHocPhanGhep DESC, lcn.MaLCN;
GO

-- Câu 49. Thống kê tổng số tiết Giảng chính và Trợ giảng đã duyệt theo từng khoa trong học kỳ HK1_2627
SELECT k.MaKhoa, k.TenKhoa,
       SUM(CASE WHEN pc.VaiTro = N'Giảng chính' THEN pc.SoTietPhanCong
          ELSE 0 END) AS TongTietGiangChinh,
       SUM(CASE WHEN pc.VaiTro = N'Trợ giảng'   THEN pc.SoTietPhanCong
          ELSE 0 END) AS TongTietTroGiang,
       SUM(pc.SoTietPhanCong) AS TongCong
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
GROUP BY k.MaKhoa, k.TenKhoa
ORDER BY TongCong DESC;
GO

-- Câu 50. Liệt kê các giáo viên có tổng số tiết đã duyệt đạt từ 50% định mức giờ chuẩn trở lên trong HK1_2627
SELECT gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet,
       SUM(pc.SoTietPhanCong) AS TongTietDuyet,
       CAST(SUM(pc.SoTietPhanCong) * 100.0 / gv.DinhMucTiet AS
          DECIMAL(5,1)) AS TyLePct
FROM dbo.PHANCONGGIANGDAY AS pc
JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    AND gv.DinhMucTiet > 0
GROUP BY gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa, gv.DinhMucTiet
HAVING SUM(pc.SoTietPhanCong) >= gv.DinhMucTiet * 0.5
ORDER BY TyLePct DESC;
GO

-- Câu 51. Liệt kê các buổi học diễn ra vào Thứ Sáu (DATEPART(WEEKDAY) = 6) trong tháng 08/2026 kèm phòng học và giáo viên
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, ph.MaPhong,
       hp.MaLHP, mh.TenMH, gv.HoTen
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
WHERE DATEPART(WEEKDAY, l.NgayHoc) = 6
  AND YEAR(l.NgayHoc) = 2026 AND MONTH(l.NgayHoc) = 8
  AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 52. Thống kê tổng số buổi và tỷ lệ (%) buổi Thi theo từng khoa trong học kỳ HK1_2627
SELECT k.TenKhoa,
       COUNT(l.MaLich) AS TongBuoi,
       SUM(CASE WHEN l.TrangThai = N'Thi' THEN 1 ELSE 0 END) AS SoBuoiThi,
       CAST(SUM(CASE WHEN l.TrangThai = N'Thi' THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(l.MaLich), 0) AS DECIMAL(5,2)) AS TyLeThiPct
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH  = hp.MaMH
JOIN dbo.BOMON            AS bm ON bm.MaBM  = mh.MaBM
JOIN dbo.KHOA             AS k  ON k.MaKhoa = bm.MaKhoa
WHERE hp.MaHK = 'HK1_2627'
GROUP BY k.TenKhoa
ORDER BY TyLeThiPct DESC;
GO

-- Câu 53. Liệt kê danh sách tài khoản Trưởng khoa và Chủ nhiệm bộ môn kèm họ tên, bộ môn và khoa quản lý
SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.TrangThai,
       gv.MaGV, gv.HoTen, bm.TenBM, k.TenKhoa
FROM dbo.NGUOIDUNG AS nd
JOIN dbo.GIAOVIEN  AS gv ON gv.MaGV  = nd.MaGV
JOIN dbo.BOMON     AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA      AS k  ON k.MaKhoa = bm.MaKhoa
WHERE nd.VaiTro IN (N'Trưởng khoa', N'Chủ nhiệm bộ môn')
ORDER BY k.TenKhoa, nd.VaiTro, bm.TenBM;
GO

-- Câu 54. Thống kê số lượng buổi giảng theo từng thứ trong tuần và loại phòng học
SELECT DATEPART(WEEKDAY, l.NgayHoc) AS ThuTrongTuan,
       ISNULL(ph.LoaiPhong, N'Khác') AS LoaiPhong,
       COUNT(l.MaLich) AS SoBuoiGiang,
       SUM(l.SoTiet)   AS TongSoTiet
FROM dbo.LICHGIANGDAY AS l
JOIN dbo.PHONGHOC     AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
GROUP BY DATEPART(WEEKDAY, l.NgayHoc), ph.LoaiPhong
ORDER BY ThuTrongTuan, TongSoTiet DESC;
GO

-- Câu 55. Đối chiếu sĩ số tối đa của lớp học phần với sức chứa phòng học đã xếp lịch (tìm độ dư chỗ ngồi nhỏ nhất)
SELECT DISTINCT hp.MaLHP, hp.TenLop, mh.TenMH, hp.SiSoToiDa,
       ph.MaPhong, ph.TenPhong, ph.SucChua,
       (ph.SucChua - hp.SiSoToiDa) AS ChoNgoiDu
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
WHERE l.TrangThai <> N'Nghỉ'
ORDER BY ChoNgoiDu ASC, hp.MaLHP;
GO

-- Câu 56. Thống kê số lượng giáo viên theo từng học vị trong mỗi khoa
SELECT k.TenKhoa, ISNULL(gv.HocVi, N'Chưa cập nhật') AS HocVi,
       COUNT(gv.MaGV) AS SoGiangVien
FROM dbo.GIAOVIEN AS gv
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
WHERE gv.TrangThai = N'Đang giảng dạy'
GROUP BY k.TenKhoa, gv.HocVi
ORDER BY k.TenKhoa, SoGiangVien DESC;
GO

-- Câu 57. Tra cứu lịch giảng dạy chi tiết của giáo viên GV001 trong học kỳ HK1_2627 kèm phòng học và môn học
SELECT gv.MaGV, gv.HoTen, l.NgayHoc, DATEPART(WEEKDAY, l.NgayHoc) AS Thu,
       l.TietBatDau, l.TietKetThuc, ph.MaPhong, hp.MaLHP, mh.TenMH,
          l.TrangThai
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.GIAOVIEN         AS gv ON gv.MaGV    = pc.MaGV
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
WHERE gv.MaGV = 'GV001' AND hp.MaHK = 'HK1_2627' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 58. Thống kê tổng số buổi giảng và tổng số tiết đã xếp lịch theo từng bộ môn
SELECT k.TenKhoa, bm.TenBM,
       COUNT(l.MaLich)          AS SoBuoiDaXep,
       ISNULL(SUM(l.SoTiet), 0) AS TongTietDaXep
FROM dbo.BOMON AS bm
JOIN dbo.KHOA  AS k ON k.MaKhoa = bm.MaKhoa
LEFT JOIN dbo.MONHOC           AS mh ON mh.MaBM  = bm.MaBM
LEFT JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaMH  = mh.MaMH
LEFT JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaLHP = hp.MaLHP
    AND pc.TrangThai = N'Đã duyệt'
LEFT JOIN dbo.LICHGIANGDAY     AS l  ON l.MaPC   = pc.MaPC
    AND l.TrangThai NOT IN (N'Nghỉ', N'Thi')
GROUP BY k.TenKhoa, bm.TenBM
ORDER BY TongTietDaXep DESC;
GO

-- Câu 59. Liệt kê các bản ghi nhật ký hệ thống gần nhất kèm vai trò người thực hiện từ bảng NGUOIDUNG
SELECT TOP (20)
       nk.MaNK, nk.ThoiGian, nk.TenDangNhap, nd.VaiTro,
       nk.HanhDong, nk.DoiTuong, nk.MaDoiTuong, nk.ChiTiet
FROM dbo.NHATKY_HETHONG AS nk
LEFT JOIN dbo.NGUOIDUNG AS nd ON nd.TenDangNhap = nk.TenDangNhap
ORDER BY nk.ThoiGian DESC;
GO

-- Câu 60. Thống kê số lượng tài khoản đang hoạt động và bị khóa theo từng khoa thông qua liên kết giáo viên
SELECT k.TenKhoa,
       SUM(CASE WHEN nd.TrangThai = N'Hoạt động' THEN 1
          ELSE 0 END) AS TaiKhoanHoatDong,
       SUM(CASE WHEN nd.TrangThai = N'Bị khóa'      THEN 1
          ELSE 0 END) AS TaiKhoanKhoa,
       COUNT(nd.MaND) AS TongTaiKhoan
FROM dbo.NGUOIDUNG AS nd
JOIN dbo.GIAOVIEN  AS gv ON gv.MaGV  = nd.MaGV
JOIN dbo.BOMON     AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA      AS k  ON k.MaKhoa = bm.MaKhoa
GROUP BY k.TenKhoa
ORDER BY TongTaiKhoan DESC;
GO

-- Câu 61. Tìm Top 2 giáo viên có tổng số tiết phân công cao nhất ở mỗi Bộ môn trong HK1_2627 bằng CTE và ROW_NUMBER()
WITH XepHangBM AS (
    SELECT bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen,
           SUM(pc.SoTietPhanCong) AS TongTiet,
           ROW_NUMBER() OVER (PARTITION BY bm.MaBM
          ORDER BY SUM(pc.SoTietPhanCong) DESC, gv.MaGV) AS ThuHang
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.GIAOVIEN   AS gv ON gv.MaGV  = pc.MaGV
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY bm.MaBM, bm.TenBM, k.TenKhoa, gv.MaGV, gv.HoTen
)
SELECT TenKhoa, TenBM, ThuHang, MaGV, HoTen, TongTiet
FROM XepHangBM
WHERE ThuHang <= 2
ORDER BY TenKhoa, TenBM, ThuHang;
GO

-- Câu 62. Tính tỷ trọng (%) số tiết giảng dạy của từng bộ môn trên tổng số tiết toàn Khoa bằng SUM() OVER (PARTITION BY)
WITH TietBM AS (
    SELECT k.MaKhoa, k.TenKhoa, bm.MaBM, bm.TenBM,
           SUM(pc.SoTietPhanCong) AS TongTietBM
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
    WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627'
    GROUP BY k.MaKhoa, k.TenKhoa, bm.MaBM, bm.TenBM
)
SELECT TenKhoa, TenBM, TongTietBM,
       SUM(TongTietBM) OVER (PARTITION BY MaKhoa) AS TongTietKhoa,
       CAST(TongTietBM * 100.0 / NULLIF(SUM(TongTietBM) OVER (PARTITION BY
          MaKhoa), 0) AS DECIMAL(5,2)) AS TyTrongKhoaPct
FROM TietBM
ORDER BY TenKhoa, TyTrongKhoaPct DESC;
GO

-- Câu 63. Tìm các giáo viên vừa đảm nhận vai trò Giảng chính vừa đảm nhận vai trò Trợ giảng trong HK1_2627 bằng INTERSECT
WITH GvHaiVaiTro AS (
    SELECT pc.MaGV
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt'
        AND pc.VaiTro = N'Giảng chính'
    INTERSECT
    SELECT pc.MaGV
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt'
        AND pc.VaiTro = N'Trợ giảng'
)
SELECT gv.MaGV, gv.HoTen, gv.HocVi, bm.TenBM, k.TenKhoa
FROM GvHaiVaiTro AS g
JOIN dbo.GIAOVIEN AS gv ON gv.MaGV  = g.MaGV
JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
ORDER BY k.TenKhoa, gv.MaGV;
GO

-- Câu 64. Tìm các lớp chuyên ngành học môn Tư tưởng Hồ Chí Minh (48AE) nhưng không học môn Tiếng Anh A22 (72BN) bằng EXCEPT
WITH LopChiHoc48AE AS (
    SELECT g.MaLCN
    FROM dbo.LHP_LCN    AS g
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = g.MaLHP
    WHERE hp.MaMH = '48AE' AND hp.MaHK = 'HK1_2627'
    EXCEPT
    SELECT g.MaLCN
    FROM dbo.LHP_LCN    AS g
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = g.MaLHP
    WHERE hp.MaMH = '72BN' AND hp.MaHK = 'HK1_2627'
)
SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, bm.TenBM, k.TenKhoa
FROM LopChiHoc48AE AS x
JOIN dbo.LOPCHUYENNGANH AS lcn ON lcn.MaLCN = x.MaLCN
JOIN dbo.BOMON          AS bm  ON bm.MaBM   = lcn.MaBM
JOIN dbo.KHOA           AS k   ON k.MaKhoa  = bm.MaKhoa
ORDER BY k.TenKhoa, lcn.MaLCN;
GO

-- Câu 65. Lập bảng xoay chéo (PIVOT) thống kê số lượng phân công theo 4 trạng thái cho từng Khoa
SELECT TenKhoa,
       ISNULL([Chờ duyệt], 0) AS ChoDuyet,
       ISNULL([Đã duyệt],  0) AS DaDuyet,
       ISNULL([Từ chối],   0) AS TuChoi,
       ISNULL([Đã hủy],    0) AS DaHuy
FROM (
    SELECT k.TenKhoa, pc.TrangThai, pc.MaPC
    FROM dbo.PHANCONGGIANGDAY AS pc
    JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
    JOIN dbo.MONHOC     AS mh ON mh.MaMH  = hp.MaMH
    JOIN dbo.BOMON      AS bm ON bm.MaBM  = mh.MaBM
    JOIN dbo.KHOA       AS k  ON k.MaKhoa = bm.MaKhoa
) AS Nguon
PIVOT (
    COUNT(MaPC) FOR TrangThai IN ([Chờ duyệt], [Đã duyệt], [Từ chối],
        [Đã hủy])
) AS BangTrangThai
ORDER BY DaDuyet DESC;
GO

-- Câu 66. Thống kê đa chiều số buổi học và tổng số tiết theo Khoa và Loại phòng bằng GROUP BY CUBE
SELECT ISNULL(k.TenKhoa, N'[Tất cả Khoa]')        AS Khoa,
       ISNULL(ph.LoaiPhong, N'[Tất cả Loại phòng]') AS LoaiPhong,
       COUNT(l.MaLich) AS SoBuoiHoc,
       SUM(l.SoTiet)   AS TongSoTiet
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHONGHOC         AS ph ON ph.MaPhong = l.MaPhong
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC    = l.MaPC
JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP   = pc.MaLHP
JOIN dbo.MONHOC           AS mh ON mh.MaMH    = hp.MaMH
JOIN dbo.BOMON            AS bm ON bm.MaBM    = mh.MaBM
JOIN dbo.KHOA             AS k  ON k.MaKhoa   = bm.MaKhoa
WHERE l.TrangThai <> N'Nghỉ' AND hp.MaHK = 'HK1_2627'
GROUP BY CUBE (k.TenKhoa, ph.LoaiPhong);
GO

-- Câu 67. Tìm các phòng học chưa từng được sử dụng để xếp lịch Thi trong học kỳ HK1_2627 bằng NOT EXISTS
SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.LoaiPhong, ph.SucChua
FROM dbo.PHONGHOC AS ph
WHERE NOT EXISTS (
    SELECT 1
    FROM dbo.LICHGIANGDAY     AS l
    JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC  = l.MaPC
    JOIN dbo.LOPHOCPHAN       AS hp ON hp.MaLHP = pc.MaLHP
    WHERE l.MaPhong   = ph.MaPhong
      AND hp.MaHK     = 'HK1_2627'
      AND l.TrangThai = N'Thi'
)
ORDER BY ph.Toa, ph.MaPhong;
GO

-- Câu 68. Tìm các cặp giáo viên cùng được phân công giảng dạy chung một lớp học phần bằng Self-Join trên PHANCONGGIANGDAY
SELECT hp.MaLHP, mh.TenMH,
       gv1.MaGV AS MaGV1, gv1.HoTen AS GiangVien1, p1.VaiTro AS VaiTro1,
       gv2.MaGV AS MaGV2, gv2.HoTen AS GiangVien2, p2.VaiTro AS VaiTro2
FROM dbo.PHANCONGGIANGDAY AS p1
JOIN dbo.PHANCONGGIANGDAY AS p2
  ON p2.MaLHP = p1.MaLHP AND p2.MaGV > p1.MaGV
 AND p1.TrangThai = N'Đã duyệt' AND p2.TrangThai = N'Đã duyệt'
JOIN dbo.LOPHOCPHAN AS hp  ON hp.MaLHP = p1.MaLHP
JOIN dbo.MONHOC     AS mh  ON mh.MaMH  = hp.MaMH
JOIN dbo.GIAOVIEN   AS gv1 ON gv1.MaGV = p1.MaGV
JOIN dbo.GIAOVIEN   AS gv2 ON gv2.MaGV = p2.MaGV
ORDER BY hp.MaLHP, gv1.MaGV;
GO

-- Câu 69. Phân loại mức tải giảng dạy (Quá tải, Đạt định mức, Thiếu tải, Chưa phân công) và đếm số giáo viên theo Khoa bằng CTE đa tầng
WITH TaiGV AS (
    SELECT k.TenKhoa, gv.MaGV, gv.DinhMucTiet,
           ISNULL(SUM(pc.SoTietPhanCong), 0) AS TongTiet
    FROM dbo.GIAOVIEN AS gv
    JOIN dbo.BOMON    AS bm ON bm.MaBM  = gv.MaBM
    JOIN dbo.KHOA     AS k  ON k.MaKhoa = bm.MaKhoa
    LEFT JOIN dbo.PHANCONGGIANGDAY AS pc
           ON pc.MaGV = gv.MaGV AND pc.TrangThai = N'Đã duyệt'
          AND EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN AS hp
          WHERE hp.MaLHP = pc.MaLHP AND hp.MaHK = 'HK1_2627')
    WHERE gv.TrangThai = N'Đang giảng dạy'
    GROUP BY k.TenKhoa, gv.MaGV, gv.DinhMucTiet
),
PhanLoai AS (
    SELECT TenKhoa,
           CASE
               WHEN TongTiet = 0
          THEN N'Chưa phân công'
               WHEN DinhMucTiet > 0 AND TongTiet > DinhMucTiet
          THEN N'Quá tải'
               WHEN DinhMucTiet > 0 AND TongTiet = DinhMucTiet
          THEN N'Đạt định mức'
               ELSE N'Thiếu tải'
           END AS MucTai
    FROM TaiGV
)
SELECT TenKhoa, MucTai, COUNT(*) AS SoGiangVien
FROM PhanLoai
GROUP BY TenKhoa, MucTai
ORDER BY TenKhoa, MucTai;
GO

-- Câu 70. So sánh khoảng cách tiết học giữa buổi hiện tại với buổi liền trước và liền sau tại phòng H5-413 bằng LAG() và LEAD()
SELECT l.NgayHoc, l.TietBatDau, l.TietKetThuc, pc.MaLHP,
       LAG(l.TietKetThuc) OVER (PARTITION BY l.MaPhong, l.NgayHoc
          ORDER BY l.TietBatDau) AS TietKetThucBuoiTruoc,
       LEAD(l.TietBatDau) OVER (PARTITION BY l.MaPhong, l.NgayHoc
          ORDER BY l.TietBatDau) AS TietBatDauBuoiSau
FROM dbo.LICHGIANGDAY     AS l
JOIN dbo.PHANCONGGIANGDAY AS pc ON pc.MaPC = l.MaPC
WHERE l.MaPhong = 'H5-413' AND l.TrangThai <> N'Nghỉ'
ORDER BY l.NgayHoc, l.TietBatDau;
GO

-- Câu 71. Kiểm tra ngày học thuộc khoảng thời gian của học kỳ
-- CREATE   TRIGGER dbo.trg_Lich_NgayTrongHocKy
-- ON dbo.LICHGIANGDAY AFTER INSERT, UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT (UPDATE(NgayHoc) OR UPDATE(MaPC)) RETURN;
--     IF EXISTS (
--         SELECT 1 FROM inserted AS i
--         JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK) ON pc.MaPC = i.MaPC
--         JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaLHP = pc.MaLHP
--         JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = p.MaHK
--         WHERE i.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
--     )
--         THROW 51006, N'Ngày học nằm ngoài học kỳ của lớp học phần.', 1;
-- END;

-- Câu 72. Duy trì tài khoản quản trị hoạt động
-- CREATE   TRIGGER dbo.trg_NguoiDung_GiuAdmin
-- ON dbo.NGUOIDUNG
-- AFTER UPDATE, DELETE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF EXISTS (SELECT 1 FROM deleted WHERE VaiTro = N'Admin'
--         AND TrangThai = N'Hoạt động')
--        AND NOT EXISTS (
--            SELECT 1 FROM dbo.NGUOIDUNG WITH (UPDLOCK, HOLDLOCK)
--            WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động'
--        )
--         THROW 51004,
--           N'Hệ thống phải có ít nhất một tài khoản Admin đang hoạt động.',
--           1;
-- END;

-- Câu 73. Kiểm soát việc đổi học kỳ của lớp đã có lịch
-- CREATE   TRIGGER dbo.trg_LopHocPhan_DoiKyCoLich
-- ON dbo.LOPHOCPHAN AFTER UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT UPDATE(MaHK) RETURN;
--     IF EXISTS (
--         SELECT 1 FROM inserted AS i
--         JOIN deleted AS d ON d.MaLHP = i.MaLHP AND d.MaHK <> i.MaHK
--         JOIN dbo.HOCKY AS h WITH (HOLDLOCK) ON h.MaHK = i.MaHK
--         JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK)
--           ON pc.MaLHP = i.MaLHP
--         JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
--         WHERE l.NgayHoc NOT BETWEEN h.NgayBatDau AND h.NgayKetThuc
--     )
--         THROW 51006, N'Lớp có buổi học nằm ngoài học kỳ mới.', 1;
-- END;

-- Câu 74. Kiểm tra lịch hiện hữu khi thay đổi ngày của học kỳ
-- CREATE   TRIGGER dbo.trg_HocKy_DoiNgayCoLich
-- ON dbo.HOCKY AFTER UPDATE
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     IF NOT (UPDATE(NgayBatDau) OR UPDATE(NgayKetThuc)) RETURN;
--     IF EXISTS (
--         SELECT 1 FROM inserted AS i
--         JOIN dbo.LOPHOCPHAN AS p WITH (HOLDLOCK) ON p.MaHK = i.MaHK
--         JOIN dbo.PHANCONGGIANGDAY AS pc WITH (HOLDLOCK)
--           ON pc.MaLHP = p.MaLHP
--         JOIN dbo.LICHGIANGDAY AS l WITH (HOLDLOCK) ON l.MaPC = pc.MaPC
--         WHERE l.NgayHoc NOT BETWEEN i.NgayBatDau AND i.NgayKetThuc
--     )
--         THROW 51004, N'Có buổi học nằm ngoài khoảng ngày mới của học kỳ.',
--           1;
-- END;

-- Câu 75. Đối chiếu khối lượng giảng dạy với định mức
-- CREATE   FUNCTION dbo.fn_DoiChieuDinhMucGV(@MaGV varchar(10),
--     @MaHK varchar(10))
-- RETURNS TABLE
-- AS RETURN
-- (
--     SELECT gv.MaGV, gv.HoTen, hk.MaHK, gv.DinhMucTiet,
--            ISNULL(k.SoLop, 0) AS SoLop, ISNULL(k.TietGiangChinh,
--           0) AS TietGiangChinh,
--            ISNULL(k.TietTroGiang, 0) AS TietTroGiang, ISNULL(k.TongTiet,
--           0) AS TongTiet,
--            gv.DinhMucTiet - ISNULL(k.TongTiet, 0) AS ChenhLechDinhMuc
--     FROM dbo.GIAOVIEN AS gv
--     JOIN dbo.HOCKY AS hk ON hk.MaHK = @MaHK
--     LEFT JOIN dbo.fn_KhoiLuongGiaoVien(@MaHK) AS k ON k.MaGV = gv.MaGV
--     WHERE gv.MaGV = @MaGV
-- );

-- Câu 76. Tra cứu chi tiết phân công qua khung nhìn
-- CREATE   VIEW dbo.vw_ChiTietPhanCong AS
-- SELECT pc.MaPC, hp.MaHK, hp.MaLHP, hp.TenLop, mh.MaMH, mh.TenMH,
--        gv.MaGV, gv.HoTen, pc.VaiTro, pc.SoTietPhanCong, pc.NgayPhanCong,
--           pc.TrangThai
-- FROM dbo.PHANCONGGIANGDAY AS pc
-- JOIN dbo.LOPHOCPHAN AS hp ON hp.MaLHP = pc.MaLHP
-- JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
-- JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = pc.MaGV;

-- Câu 77. Duyệt đề xuất phân công
-- CREATE   PROCEDURE dbo.sp_PhanCong_Duyet
--     @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
--     @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int,
--         @NgayCu date, @TrangThaiCu nvarchar(20)
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     SET XACT_ABORT ON;
--     BEGIN TRY
--         BEGIN TRANSACTION;
--         DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
--         SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bm.MaKhoa
--         FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
--         LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
--         LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--           AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
--         IF @VaiTroND IS NULL
--             THROW 51001,
--           N'Tài khoản không có quyền duyệt phân công giảng dạy.', 1;
--         DECLARE @TrangThaiLop nvarchar(20), @SoTietYeuCau int,
--           @MaKhoaLop varchar(10);
--         SELECT @TrangThaiLop = hp.TrangThai,
--                @SoTietYeuCau = ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH),
--                @MaKhoaLop = bm.MaKhoa
--         FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
--         JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
--         JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
--         WHERE hp.MaLHP = @MaLHP;
--         IF @TrangThaiLop IS NULL THROW 51006,
--           N'Lớp học phần không tồn tại.', 1;
--         IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
--           OR @MaKhoaLop <> @MaKhoaND)
--             THROW 51001,
--           N'Trưởng khoa chỉ được duyệt phân công thuộc khoa mình.', 1;
--         IF @TrangThaiLop <> N'Đang mở'
--             THROW 51006, N'Chỉ duyệt phân công cho lớp học phần đang mở.',
--           1;
--         DECLARE @TrangThaiGV nvarchar(20);
--         SELECT @TrangThaiGV = TrangThai FROM dbo.GIAOVIEN WITH (UPDLOCK,
--           HOLDLOCK) WHERE MaGV = @MaGVCu;
--         IF @TrangThaiGV IS NULL OR @TrangThaiGV <> N'Đang giảng dạy'
--             THROW 51005,
--    N'Giáo viên được đề xuất hiện không còn ở trạng thái Đang giảng dạy.', 1;
--         IF NOT EXISTS (
--             SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
--             WHERE MaPC = @MaPC AND MaLHP = @MaLHP
--           AND TrangThai = N'Chờ duyệt'
--               AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong,
--           NgayPhanCong, TrangThai
--                               EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu,
--           @NgayCu, @TrangThaiCu))
--             THROW 51003,
--      N'Phân công đã được xử lý hoặc thay đổi ở phiên khác. Hãy tải lại.', 1;
--         IF EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK)
--           WHERE MaLHP = @MaLHP AND MaGV = @MaGVCu
--           AND TrangThai = N'Đã duyệt' AND MaPC <> @MaPC)
--             THROW 51004,
--     N'Giáo viên này đã có phân công đang duyệt khác trong lớp học phần.', 1;
--         DECLARE @NgayTrungLich date, @TuTrungLich tinyint,
--           @DenTrungLich tinyint, @LhpTrungLich varchar(15);
--         SELECT TOP (1)
--                @NgayTrungLich = l1.NgayHoc,
--                @TuTrungLich = l1.TietBatDau,
--                @DenTrungLich = l1.TietKetThuc,
--                @LhpTrungLich = pc2b.MaLHP
--         FROM dbo.LICHGIANGDAY AS l1 WITH (HOLDLOCK)
--         JOIN dbo.PHANCONGGIANGDAY AS pc1b WITH (HOLDLOCK)
--           ON pc1b.MaPC = l1.MaPC
--         JOIN dbo.LICHGIANGDAY AS l2 WITH (HOLDLOCK)
--           ON l2.NgayHoc = l1.NgayHoc
--          AND l2.TrangThai <> N'Nghỉ'
--          AND l1.TietBatDau <= l2.TietKetThuc
--          AND l2.TietBatDau <= l1.TietKetThuc
--         JOIN dbo.PHANCONGGIANGDAY AS pc2b WITH (HOLDLOCK)
--           ON pc2b.MaPC = l2.MaPC
--         WHERE pc1b.MaLHP = @MaLHP
--           AND l1.MaPC IS NULL
--           AND l1.TrangThai <> N'Nghỉ'
--           AND pc2b.MaLHP <> @MaLHP
--           AND pc2b.MaGV = @MaGVCu AND pc2b.TrangThai = N'Đã duyệt'
--         ORDER BY l1.NgayHoc, l1.TietBatDau, l1.MaLich;
--         IF @LhpTrungLich IS NOT NULL
--         BEGIN
--             DECLARE @LoiTrungLich nvarchar(260) =
--           N'Không thể duyệt vì giáo viên ' + @MaGVCu
--                 + N' bị trùng giờ với lớp ' + @LhpTrungLich
--                 + N' vào ngày ' + CONVERT(nvarchar(10), @NgayTrungLich, 103)
--                 + N' (tiết ' + CAST(@TuTrungLich AS nvarchar(5)) + N'-' +
--           CAST(@DenTrungLich AS nvarchar(5))
--                 + N') do lớp ' + @MaLHP + N' đã có lịch chung.';
--             THROW 51005, @LoiTrungLich, 1;
--         END
--         DECLARE @TongGC int = 0, @TongTG int = 0;
--         SELECT @TongGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính'
--           THEN SoTietPhanCong ELSE 0 END), 0),
--                @TongTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng'
--           THEN SoTietPhanCong ELSE 0 END), 0)
--         FROM dbo.PHANCONGGIANGDAY WITH (HOLDLOCK) WHERE MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt';
--         IF @VaiTroCu = N'Giảng chính'
--           AND @TongGC + @SoTietCu > @SoTietYeuCau
--             THROW 51004,
--  N'Tổng tiết giảng chính sau duyệt vượt quá số tiết yêu cầu của lớp học phần.', 1;
--         IF @VaiTroCu = N'Trợ giảng' AND @TongTG + @SoTietCu > @SoTietYeuCau
--             THROW 51004,
--           N'Tổng tiết trợ giảng sau duyệt vượt quá số tiết của môn học.',
--           1;
--         UPDATE dbo.PHANCONGGIANGDAY
--         SET TrangThai = N'Đã duyệt', NguoiDuyet = @MaND,
--           NgayDuyet = SYSDATETIME(), LyDoTuChoi = NULL
--         WHERE MaPC = @MaPC;
--         DECLARE @MoiGC int = @TongGC + CASE WHEN @VaiTroCu = N'Giảng chính'
--           THEN @SoTietCu ELSE 0 END;
--         DECLARE @MoiTG int = @TongTG + CASE WHEN @VaiTroCu = N'Trợ giảng'
--           THEN @SoTietCu ELSE 0 END;
--         SELECT @MaPC AS MaPC, @MoiGC AS TietGiangChinh,
--           @MoiTG AS TietTroGiang,
--                CASE WHEN @SoTietYeuCau > @MoiGC THEN @SoTietYeuCau - @MoiGC
--           ELSE 0 END AS SoTietConLai;
--         COMMIT;
--     END TRY
--     BEGIN CATCH
--         IF XACT_STATE() <> 0 ROLLBACK;
--         THROW;
--     END CATCH
-- END;

-- Câu 78. Từ chối đề xuất phân công và lưu lý do
-- CREATE   PROCEDURE dbo.sp_PhanCong_TuChoi
--     @MaND varchar(10), @MaPC int, @MaLHP varchar(15),
--     @MaGVCu varchar(10), @VaiTroCu nvarchar(20), @SoTietCu int,
--         @NgayCu date, @TrangThaiCu nvarchar(20),
--     @LyDoTuChoi nvarchar(300) = NULL
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     SET XACT_ABORT ON;
--     BEGIN TRY
--         BEGIN TRANSACTION;
--         DECLARE @VaiTroND nvarchar(30), @MaKhoaND varchar(10);
--         SELECT @VaiTroND = nd.VaiTro, @MaKhoaND = bm.MaKhoa
--         FROM dbo.NGUOIDUNG AS nd WITH (HOLDLOCK)
--         LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
--         LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--           AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
--         IF @VaiTroND IS NULL
--             THROW 51001,
--           N'Tài khoản không có quyền từ chối phân công giảng dạy.', 1;
--         DECLARE @SoTietYeuCau int = 0, @MaKhoaLop varchar(10);
--         SELECT @SoTietYeuCau = ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH),
--                @MaKhoaLop = bm.MaKhoa
--         FROM dbo.LOPHOCPHAN AS hp WITH (UPDLOCK, HOLDLOCK)
--         JOIN dbo.MONHOC AS mh WITH (HOLDLOCK) ON mh.MaMH = hp.MaMH
--         JOIN dbo.BOMON AS bm WITH (HOLDLOCK) ON bm.MaBM = mh.MaBM
--         WHERE hp.MaLHP = @MaLHP;
--         IF @MaKhoaLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.',
--           1;
--         IF @VaiTroND = N'Trưởng khoa' AND (@MaKhoaND IS NULL
--           OR @MaKhoaLop <> @MaKhoaND)
--             THROW 51001,
--           N'Trưởng khoa chỉ được từ chối phân công thuộc khoa mình.', 1;
--         IF NOT EXISTS (
--             SELECT 1 FROM dbo.PHANCONGGIANGDAY WITH (UPDLOCK, HOLDLOCK)
--             WHERE MaPC = @MaPC AND MaLHP = @MaLHP
--           AND TrangThai = N'Chờ duyệt'
--               AND NOT EXISTS (SELECT MaGV, VaiTro, SoTietPhanCong,
--           NgayPhanCong, TrangThai
--                               EXCEPT SELECT @MaGVCu, @VaiTroCu, @SoTietCu,
--           @NgayCu, @TrangThaiCu))
--             THROW 51003,
--      N'Phân công đã được xử lý hoặc thay đổi ở phiên khác. Hãy tải lại.', 1;
--         UPDATE dbo.PHANCONGGIANGDAY
--         SET TrangThai = N'Từ chối', NguoiDuyet = @MaND,
--           NgayDuyet = SYSDATETIME(),
--             LyDoTuChoi = NULLIF(LTRIM(RTRIM(@LyDoTuChoi)), N'')
--         WHERE MaPC = @MaPC;
--         DECLARE @MoiGC int = 0, @MoiTG int = 0;
--         SELECT @MoiGC = ISNULL(SUM(CASE WHEN VaiTro = N'Giảng chính'
--           THEN SoTietPhanCong ELSE 0 END), 0),
--                @MoiTG = ISNULL(SUM(CASE WHEN VaiTro = N'Trợ giảng'
--           THEN SoTietPhanCong ELSE 0 END), 0)
--         FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt';
--         SELECT @MaPC AS MaPC, @MoiGC AS TietGiangChinh,
--           @MoiTG AS TietTroGiang,
--                CASE WHEN @SoTietYeuCau > @MoiGC THEN @SoTietYeuCau - @MoiGC
--           ELSE 0 END AS SoTietConLai;
--         COMMIT;
--     END TRY
--     BEGIN CATCH
--         IF XACT_STATE() <> 0 ROLLBACK;
--         THROW;
--     END CATCH
-- END;

-- Câu 79. Gợi ý phòng và thời gian học
-- CREATE   PROCEDURE dbo.sp_GoiY_LichGiangDay
--     @MaND varchar(10),
--     @MaLHP varchar(15),
--     @NgayHoc date,
--     @SoTiet tinyint,
--     @MaPC int = NULL
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--     DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10);
--     SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bmND.MaKhoa
--     FROM dbo.NGUOIDUNG AS nd
--     LEFT JOIN dbo.GIAOVIEN AS gvND ON gvND.MaGV = nd.MaGV
--     LEFT JOIN dbo.BOMON AS bmND ON bmND.MaBM = gvND.MaBM
--     WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--         AND nd.VaiTro IN (N'Admin', N'Trưởng khoa');
--     IF @VaiTro IS NULL
--         THROW 51001, N'Tài khoản không có quyền nhận gợi ý lịch.', 1;
--     IF @NgayHoc IS NULL OR @SoTiet < 1 OR @SoTiet > 12
--         THROW 51004, N'Ngày học hoặc số tiết gợi ý (1–12) không hợp lệ.', 1;
--     DECLARE @TrangThaiLop nvarchar(20), @NgayBD date, @NgayKT date,
--         @SiSoToiDa int, @MaKhoaLop varchar(10);
--     SELECT @TrangThaiLop = hp.TrangThai, @NgayBD = hk.NgayBatDau,
--         @NgayKT = hk.NgayKetThuc, @SiSoToiDa = hp.SiSoToiDa,
--         @MaKhoaLop = bm.MaKhoa
--     FROM dbo.LOPHOCPHAN AS hp
--     JOIN dbo.HOCKY AS hk ON hk.MaHK = hp.MaHK
--     JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
--     JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
--     WHERE hp.MaLHP = @MaLHP;
--     IF @TrangThaiLop IS NULL THROW 51006, N'Lớp học phần không tồn tại.', 1;
--     IF @VaiTro = N'Trưởng khoa' AND (@MaKhoaND IS NULL
--         OR @MaKhoaLop <> @MaKhoaND)
--         THROW 51001,
--         N'Trưởng khoa chỉ được nhận gợi ý lịch cho lớp thuộc khoa mình.', 1;
--     IF @TrangThaiLop <> N'Đang mở' THROW 51006,
--         N'Chỉ gợi ý lịch cho lớp học phần đang mở.', 1;
--     IF @NgayHoc < @NgayBD OR @NgayHoc > @NgayKT THROW 51006,
--         N'Ngày học nằm ngoài phạm vi học kỳ.', 1;
--     IF NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @MaLHP
--         AND TrangThai = N'Đã duyệt')
--         THROW 51006, N'Lớp học phần chưa có phân công giảng dạy đã duyệt.',
--           1;
--     DECLARE @MaGVBuoi varchar(10) = NULL;
--     IF @MaPC IS NOT NULL
--     BEGIN
--         SELECT @MaGVBuoi = MaGV FROM dbo.PHANCONGGIANGDAY
--           WHERE MaPC = @MaPC AND MaLHP = @MaLHP
--           AND TrangThai = N'Đã duyệt';
--         IF @MaGVBuoi IS NULL THROW 51006,
--           N'Phân công được chọn không hợp lệ.', 1;
--     END
--     DECLARE @SoLop int = 0, @TongGhep int = 0, @SiSoApDung int;
--     SELECT @SoLop = COUNT(*), @TongGhep = ISNULL(SUM(lcn.SiSo), 0)
--     FROM dbo.LHP_LCN AS gl JOIN dbo.LOPCHUYENNGANH AS lcn
--         ON lcn.MaLCN = gl.MaLCN WHERE gl.MaLHP = @MaLHP;
--     SET @SiSoApDung = CASE WHEN @SoLop > 0 THEN @TongGhep
--         ELSE @SiSoToiDa END;
--     ;WITH Khung AS (
--         SELECT 1 AS TietBatDau UNION ALL SELECT TietBatDau + 1 FROM Khung
--           WHERE TietBatDau < 12
--     )
--     SELECT TOP (15)
--         p.MaPhong, p.TenPhong, p.SucChua,
--         CAST(k.TietBatDau AS tinyint) AS TietBatDau,
--         CAST(k.TietBatDau + @SoTiet - 1 AS tinyint) AS TietKetThuc,
--         N'Phù hợp sĩ số (' + CAST(@SiSoApDung AS nvarchar(10)) + N'/' +
--           CAST(p.SucChua AS nvarchar(10)) + N') · Tiết '
--             + CAST(k.TietBatDau AS nvarchar(5)) + N'–' + CAST(k.TietBatDau
--           + @SoTiet - 1 AS nvarchar(5)) AS LyDo
--     FROM Khung AS k
--     CROSS JOIN dbo.PHONGHOC AS p
--     WHERE k.TietBatDau + @SoTiet - 1 <= 12
--       AND p.SucChua >= @SiSoApDung
--       AND NOT EXISTS (
--           SELECT 1 FROM dbo.LICHGIANGDAY AS l2
--           JOIN dbo.PHANCONGGIANGDAY AS pcL2 ON pcL2.MaPC = l2.MaPC
--           WHERE pcL2.MaLHP = @MaLHP AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--             AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1
--           AND k.TietBatDau <= l2.TietKetThuc)
--       AND NOT EXISTS (
--           SELECT 1 FROM dbo.LICHGIANGDAY AS l2
--           WHERE l2.MaPhong = p.MaPhong AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--             AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1
--           AND k.TietBatDau <= l2.TietKetThuc)
--       AND NOT EXISTS (
--           SELECT 1 FROM dbo.LHP_LCN AS g1
--           JOIN dbo.LHP_LCN AS g2 ON g2.MaLCN = g1.MaLCN
--           AND g2.MaLHP <> @MaLHP
--           JOIN dbo.PHANCONGGIANGDAY AS pcL2 ON pcL2.MaLHP = g2.MaLHP
--           JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaPC = pcL2.MaPC
--           AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
--             AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1
--           AND k.TietBatDau <= l2.TietKetThuc
--           WHERE g1.MaLHP = @MaLHP)
--       AND (
--           (@MaGVBuoi IS NOT NULL AND NOT EXISTS (
--               SELECT 1 FROM dbo.LICHGIANGDAY AS l2
--               JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaPC = l2.MaPC
--               WHERE pc2b.MaLHP <> @MaLHP AND l2.NgayHoc = @NgayHoc
--           AND l2.TrangThai <> N'Nghỉ'
--                 AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1
--           AND k.TietBatDau <= l2.TietKetThuc
--                 AND pc2b.MaGV = @MaGVBuoi))
--           OR (@MaGVBuoi IS NULL AND NOT EXISTS (
--               SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc1
--               JOIN dbo.PHANCONGGIANGDAY AS pc2b ON pc2b.MaLHP <> @MaLHP
--           AND pc2b.MaGV = pc1.MaGV
--               JOIN dbo.LICHGIANGDAY AS l2 ON l2.MaPC = pc2b.MaPC
--           AND l2.NgayHoc = @NgayHoc AND l2.TrangThai <> N'Nghỉ'
--                 AND l2.TietBatDau <= k.TietBatDau + @SoTiet - 1
--           AND k.TietBatDau <= l2.TietKetThuc
--               WHERE pc1.MaLHP = @MaLHP AND pc1.TrangThai = N'Đã duyệt'))
--       )
--     ORDER BY (p.SucChua - @SiSoApDung) ASC, k.TietBatDau ASC, p.MaPhong ASC;
-- END;

-- Câu 80. Tổng hợp số liệu đào tạo theo phạm vi quản lý
-- CREATE   PROCEDURE dbo.sp_Dashboard_TongQuan
--     @MaND varchar(10), @LocHK varchar(10) = NULL
-- AS
-- BEGIN
--     SET NOCOUNT ON;
--         DECLARE @VaiTro nvarchar(30), @MaKhoaND varchar(10),
--           @MaBMND varchar(20);
--         SELECT @VaiTro = nd.VaiTro, @MaKhoaND = bm.MaKhoa, @MaBMND = gv.MaBM
--         FROM dbo.NGUOIDUNG AS nd
--         LEFT JOIN dbo.GIAOVIEN AS gv ON gv.MaGV = nd.MaGV
--         LEFT JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         WHERE nd.MaND = @MaND AND nd.TrangThai = N'Hoạt động'
--           AND nd.VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn');
--         IF @VaiTro IS NULL
--             THROW 51001,
--           N'Tài khoản không có quyền xem tổng quan đào tạo.', 1;
--         IF @VaiTro = N'Trưởng khoa'
--           AND @MaKhoaND IS NULL SET @MaKhoaND = '';
--         IF @VaiTro = N'Chủ nhiệm bộ môn'
--           AND @MaBMND IS NULL SET @MaBMND = '';
--         DECLARE @TongGV int = 0, @GvDangDay int = 0, @TongMH int = 0;
--         SELECT @TongGV = COUNT(*),
--                @GvDangDay = ISNULL(SUM(CASE
--           WHEN gv.TrangThai = N'Đang giảng dạy' THEN 1 ELSE 0 END), 0)
--         FROM dbo.GIAOVIEN AS gv
--         JOIN dbo.BOMON AS bm ON bm.MaBM = gv.MaBM
--         WHERE @VaiTro = N'Admin'
--            OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
--            OR (@VaiTro = N'Chủ nhiệm bộ môn' AND gv.MaBM = @MaBMND);
--         CREATE TABLE #LopPC (
--             MaLHP varchar(15) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
--             TenLop nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL,
--             MaMH varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
--             TenMH nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
--             MaBM varchar(20) COLLATE DATABASE_DEFAULT NOT NULL,
--             MaHK varchar(10) COLLATE DATABASE_DEFAULT NOT NULL,
--             SoTietYeuCau int NOT NULL,
--             TietGC int NOT NULL,
--             TietTG int NOT NULL,
--             TrangThaiPC nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL
--         );
--         INSERT INTO #LopPC (MaLHP, TenLop, MaMH, TenMH, MaBM, MaHK,
--           SoTietYeuCau, TietGC, TietTG, TrangThaiPC)
--         SELECT hp.MaLHP, hp.TenLop, mh.MaMH, mh.TenMH, mh.MaBM, hp.MaHK,
--                ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH),
--                ISNULL(pc.TietGC, 0), ISNULL(pc.TietTG, 0),
--                CASE WHEN ISNULL(pc.SoDong, 0) = 0 THEN N'Chưa phân công'
--                     WHEN ISNULL(pc.TietGC, 0) < ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) THEN N'Thiếu tiết'
--                     WHEN ISNULL(pc.TietGC, 0) = ISNULL(mh.TongSoTiet,
--           mh.SoTietLT + mh.SoTietTH) THEN N'Đủ tiết'
--                     ELSE N'Vượt tiết' END
--         FROM dbo.LOPHOCPHAN AS hp
--         JOIN dbo.MONHOC AS mh ON mh.MaMH = hp.MaMH
--         JOIN dbo.BOMON AS bm ON bm.MaBM = mh.MaBM
--         LEFT JOIN (
--             SELECT p.MaLHP,
--                    SUM(CASE WHEN p.VaiTro = N'Giảng chính'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietGC,
--                    SUM(CASE WHEN p.VaiTro = N'Trợ giảng'
--           THEN p.SoTietPhanCong ELSE 0 END) AS TietTG,
--                    COUNT(*) AS SoDong
--             FROM dbo.PHANCONGGIANGDAY AS p
--             WHERE p.TrangThai = N'Đã duyệt'
--             GROUP BY p.MaLHP
--         ) AS pc ON pc.MaLHP = hp.MaLHP
--         WHERE hp.TrangThai <> N'Đã hủy' AND (@LocHK IS NULL
--           OR hp.MaHK = @LocHK)
--           AND (@VaiTro = N'Admin'
--                OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
--                OR (@VaiTro = N'Chủ nhiệm bộ môn' AND mh.MaBM = @MaBMND));
--         SELECT @TongMH = CASE WHEN @LocHK IS NULL THEN (
--             SELECT COUNT(*) FROM dbo.MONHOC AS m JOIN dbo.BOMON AS bm
--           ON bm.MaBM = m.MaBM
--             WHERE @VaiTro = N'Admin'
--                OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
--                OR (@VaiTro = N'Chủ nhiệm bộ môn' AND m.MaBM = @MaBMND))
--                               ELSE (SELECT COUNT(DISTINCT MaMH)
--           FROM #LopPC) END;
--         SELECT @TongGV AS TongGiaoVien, @GvDangDay AS GiaoVienDangDay,
--           @TongMH AS TongMonHoc,
--                COUNT(*) AS TongLopHocPhan,
--                ISNULL(SUM(CASE WHEN TrangThaiPC = N'Chưa phân công' THEN 1
--           ELSE 0 END), 0) AS LopChuaPhanCong,
--                ISNULL(SUM(CASE WHEN TrangThaiPC = N'Thiếu tiết' THEN 1
--           ELSE 0 END), 0) AS LopThieuTiet,
--                ISNULL(SUM(CASE WHEN TrangThaiPC = N'Đủ tiết' THEN 1
--           ELSE 0 END), 0) AS LopDuTiet,
--                ISNULL(SUM(CASE WHEN TrangThaiPC = N'Vượt tiết' THEN 1
--           ELSE 0 END), 0) AS LopVuotTiet,
--                ISNULL(SUM(SoTietYeuCau), 0) AS TongTietYeuCau,
--                ISNULL(SUM(TietGC), 0) AS TongTietGiangChinh,
--                ISNULL(SUM(TietTG), 0) AS TongTietTroGiang
--         FROM #LopPC;
--         SELECT bm.MaBM, bm.TenBM, k.TenKhoa,
--                COUNT(l.MaLHP) AS SoLop,
--                ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Chưa phân công'
--           THEN 1 ELSE 0 END), 0) AS ChuaPhanCong,
--                ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Thiếu tiết' THEN 1
--           ELSE 0 END), 0) AS ThieuTiet,
--                ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Đủ tiết' THEN 1
--           ELSE 0 END), 0) AS DuTiet,
--                ISNULL(SUM(CASE WHEN l.TrangThaiPC = N'Vượt tiết' THEN 1
--           ELSE 0 END), 0) AS VuotTiet,
--                ISNULL(SUM(l.SoTietYeuCau), 0) AS TietYeuCau,
--                ISNULL(SUM(l.TietGC), 0) AS TietGiangChinh,
--                ISNULL(SUM(l.TietTG), 0) AS TietTroGiang,
--                CASE WHEN ISNULL(SUM(l.SoTietYeuCau), 0) = 0
--           THEN CAST(0.0 AS decimal(5,1))
--                     ELSE CAST(CASE
--           WHEN SUM(l.TietGC) * 100.0 / SUM(l.SoTietYeuCau) > 100.0
--           THEN 100.0
--                                    ELSE SUM(l.TietGC) * 100.0 /
--           SUM(l.SoTietYeuCau) END AS decimal(5,1)) END AS TyLePhanCong
--         FROM dbo.BOMON AS bm
--         JOIN dbo.KHOA AS k ON k.MaKhoa = bm.MaKhoa
--         LEFT JOIN #LopPC AS l ON l.MaBM = bm.MaBM
--         WHERE @VaiTro = N'Admin'
--            OR (@VaiTro = N'Trưởng khoa' AND bm.MaKhoa = @MaKhoaND)
--            OR (@VaiTro = N'Chủ nhiệm bộ môn' AND bm.MaBM = @MaBMND)
--         GROUP BY bm.MaBM, bm.TenBM, k.TenKhoa
--         ORDER BY bm.TenBM, bm.MaBM;
--         SELECT l.MaLHP, l.TenLop, l.TenMH, bm.TenBM,
--                hk.TenHK + N' (' + hk.NamHoc + N')' AS TenHK,
--                l.SoTietYeuCau, l.TietGC AS TietGiangChinh,
--                l.SoTietYeuCau - l.TietGC AS SoTietConLai,
--                l.TrangThaiPC AS TrangThaiPhanCong
--         FROM #LopPC AS l
--         JOIN dbo.BOMON AS bm ON bm.MaBM = l.MaBM
--         JOIN dbo.HOCKY AS hk ON hk.MaHK = l.MaHK
--         WHERE l.TrangThaiPC IN (N'Chưa phân công', N'Thiếu tiết')
--         ORDER BY hk.NgayBatDau DESC, l.MaLHP;
-- END;