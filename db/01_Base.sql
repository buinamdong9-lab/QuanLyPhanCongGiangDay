CREATE TABLE dbo.NGUOIDUNG (
  MaND varchar(10) NOT NULL,
  TenDangNhap varchar(50) NOT NULL,
  MatKhau varchar(255) NOT NULL,
  VaiTro nvarchar(30) NOT NULL,
  TrangThai nvarchar(20) NOT NULL,
  NgayTao datetime NOT NULL DEFAULT (getdate()),
  MaGV varchar(10) NULL,
  CONSTRAINT [CK_NGUOIDUNG_VaiTro] CHECK ([VaiTro]=N'Giảng viên' OR [VaiTro]=N'Chủ nhiệm bộ môn' OR [VaiTro]=N'Trưởng khoa' OR [VaiTro]=N'Admin'),
  CONSTRAINT [CK_NGUOIDUNG_TrangThai] CHECK ([TrangThai]=N'Bị khóa' OR [TrangThai]=N'Hoạt động'),
  PRIMARY KEY (MaND)
);
CREATE TABLE dbo.KHOA (
  MaKhoa varchar(10) NOT NULL,
  TenKhoa nvarchar(100) NOT NULL,
  DienThoai varchar(15) NULL,
  Email varchar(100) NULL,
  CONSTRAINT [CK_KHOA_Email] CHECK ([Email] IS NULL OR [Email] like '%@%'),
  PRIMARY KEY (MaKhoa)
);
CREATE TABLE dbo.BOMON (
  MaBM varchar(20) NOT NULL,
  TenBM nvarchar(100) NOT NULL,
  DienThoai varchar(15) NULL,
  Email varchar(100) NULL,
  MaKhoa varchar(10) NOT NULL,
  CONSTRAINT [CK_BOMON_Email] CHECK ([Email] IS NULL OR [Email] like '%@%'),
  CONSTRAINT [CK_BOMON_DienThoai] CHECK ([DienThoai] IS NULL OR len([DienThoai])>=(10) AND len([DienThoai])<=(11) AND NOT [DienThoai] like '%[^0-9]%'),
  PRIMARY KEY (MaBM)
);
CREATE TABLE dbo.GIAOVIEN (
  MaGV varchar(10) NOT NULL,
  HoTen nvarchar(100) NOT NULL,
  NgaySinh date NOT NULL,
  GioiTinh nvarchar(3) NULL,
  HocVi nvarchar(30) NULL,
  Email varchar(100) NOT NULL,
  SDT varchar(15) NULL,
  TrangThai nvarchar(20) NOT NULL DEFAULT (N'Đang giảng dạy'),
  DinhMucTiet int NOT NULL,
  MaBM varchar(20) NOT NULL,
  CONSTRAINT [CK_GIAOVIEN_NgaySinh] CHECK ([NgaySinh]<CONVERT([date],getdate())),
  CONSTRAINT [CK_GIAOVIEN_GioiTinh] CHECK ([GioiTinh]=N'Nữ' OR [GioiTinh]=N'Nam'),
  CONSTRAINT [CK_GIAOVIEN_Email] CHECK ([Email] like '%@%'),
  CONSTRAINT [CK_GIAOVIEN_TrangThai] CHECK ([TrangThai]=N'Đã nghỉ việc' OR [TrangThai]=N'Tạm nghỉ' OR [TrangThai]=N'Đang giảng dạy'),
  CONSTRAINT [CK_GIAOVIEN_DinhMucTiet] CHECK ([DinhMucTiet]>=(0)),
  CONSTRAINT [CK_GIAOVIEN_SDT] CHECK ([SDT] IS NULL OR len([SDT])>=(10) AND len([SDT])<=(11) AND NOT [SDT] like '%[^0-9]%'),
  PRIMARY KEY (MaGV)
);
CREATE TABLE dbo.MONHOC (
  MaMH varchar(10) NOT NULL,
  TenMH nvarchar(150) NOT NULL,
  SoTinChi tinyint NOT NULL,
  SoTietLT int NOT NULL DEFAULT ((0)),
  SoTietTH int NOT NULL DEFAULT ((0)),
  TongSoTiet AS ([SoTietLT]+[SoTietTH]) PERSISTED,
  MaBM varchar(20) NOT NULL,
  CONSTRAINT [CK_MONHOC_TongSoTiet] CHECK (([SoTietLT]+[SoTietTH])>(0)),
  CONSTRAINT [CK_MONHOC_SoTinChi] CHECK ([SoTinChi]>(0)),
  CONSTRAINT [CK_MONHOC_SoTietLT] CHECK ([SoTietLT]>=(0)),
  CONSTRAINT [CK_MONHOC_SoTietTH] CHECK ([SoTietTH]>=(0)),
  PRIMARY KEY (MaMH)
);
CREATE TABLE dbo.HOCKY (
  MaHK varchar(10) NOT NULL,
  TenHK nvarchar(30) NOT NULL,
  NamHoc varchar(9) NOT NULL,
  NgayBatDau date NOT NULL,
  NgayKetThuc date NOT NULL,
  CONSTRAINT [CK_HOCKY_NamHoc_Format] CHECK ([NamHoc] like '[0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]' AND CONVERT([int],right([NamHoc],(4)))=(CONVERT([int],left([NamHoc],(4)))+(1))),
  CONSTRAINT [CK_HOCKY_Ngay] CHECK ([NgayKetThuc]>[NgayBatDau]),
  PRIMARY KEY (MaHK)
);
CREATE TABLE dbo.LOPHOCPHAN (
  MaLHP varchar(15) NOT NULL,
  TenLop nvarchar(100) NOT NULL,
  SiSoToiDa int NOT NULL,
  TrangThai nvarchar(20) NOT NULL DEFAULT (N'Đang mở'),
  MaMH varchar(10) NOT NULL,
  MaHK varchar(10) NOT NULL,
  CONSTRAINT [CK_LOPHOCPHAN_SiSo] CHECK ([SiSoToiDa]>(0)),
  CONSTRAINT [CK_LOPHOCPHAN_TrangThai] CHECK ([TrangThai]=N'Đã hủy' OR [TrangThai]=N'Đã đóng' OR [TrangThai]=N'Đang mở'),
  PRIMARY KEY (MaLHP)
);
CREATE TABLE dbo.PHONGHOC (
  MaPhong varchar(10) NOT NULL,
  TenPhong nvarchar(50) NOT NULL,
  SucChua int NOT NULL,
  Toa nvarchar(30) NULL,
  LoaiPhong nvarchar(30) NULL,
  CONSTRAINT [CK_PHONGHOC_SucChua] CHECK ([SucChua]>(0)),
  PRIMARY KEY (MaPhong)
);
CREATE TABLE dbo.LOPCHUYENNGANH (
  MaLCN varchar(15) NOT NULL,
  TenLCN nvarchar(100) NOT NULL,
  KhoaHoc varchar(10) NOT NULL,
  SiSo int NOT NULL,
  MaBM varchar(20) NOT NULL,
  CONSTRAINT [CK_LCN_SiSo] CHECK ([SiSo]>(0)),
  PRIMARY KEY (MaLCN)
);
CREATE TABLE dbo.LHP_LCN (
  MaLHP varchar(15) NOT NULL,
  MaLCN varchar(15) NOT NULL,
  PRIMARY KEY (MaLHP,MaLCN)
);
CREATE TABLE dbo.PHANCONGGIANGDAY (
  MaPC int IDENTITY NOT NULL,
  VaiTro nvarchar(20) NOT NULL,
  SoTietPhanCong int NOT NULL,
  NgayPhanCong date NOT NULL DEFAULT (CONVERT([date],getdate())),
  TrangThai nvarchar(20) NOT NULL DEFAULT (N'Đã duyệt'),
  MaGV varchar(10) NOT NULL,
  MaLHP varchar(15) NOT NULL,
  NguoiDeXuat varchar(10) NULL,
  NguoiDuyet varchar(10) NULL,
  NgayDuyet datetime2(0) NULL,
  LyDoTuChoi nvarchar(300) NULL,
  CONSTRAINT [CK_PCGD_TrangThai] CHECK (([TrangThai]=N'Đã hủy' OR [TrangThai]=N'Từ chối' OR [TrangThai]=N'Đã duyệt' OR [TrangThai]=N'Chờ duyệt') OR TrangThai=N'Đã thay thế'),
  CONSTRAINT [CK_PCGD_VaiTro] CHECK ([VaiTro]=N'Trợ giảng' OR [VaiTro]=N'Giảng chính'),
  CONSTRAINT [CK_PCGD_SoTiet] CHECK ([SoTietPhanCong]>(0)),
  PRIMARY KEY (MaPC)
);
CREATE TABLE dbo.LICHGIANGDAY (
  MaLich int IDENTITY NOT NULL,
  NgayHoc date NOT NULL,
  TietBatDau tinyint NOT NULL,
  TietKetThuc tinyint NOT NULL,
  SoTiet AS (([TietKetThuc]-[TietBatDau])+(1)) PERSISTED,
  TrangThai nvarchar(50) NOT NULL DEFAULT (N'Bình thường'),
  MaPhong varchar(10) NOT NULL,
  MaPC int NOT NULL,
  Thu AS (case datepart(weekday,[NgayHoc]) when (1) then (8) else datepart(weekday,[NgayHoc]) end),
  Ngay AS (datepart(day,[NgayHoc])),
  Thang AS (datepart(month,[NgayHoc])),
  Nam AS (datepart(year,[NgayHoc])),
  CONSTRAINT [CK_LICH_TrangThai] CHECK ([TrangThai]=N'Thi' OR [TrangThai]=N'Nghỉ' OR [TrangThai]=N'Đã học' OR [TrangThai]=N'Bình thường'),
  CONSTRAINT [CK_LICH_TietBatDau] CHECK ([TietBatDau]>=(1) AND [TietBatDau]<=(12)),
  CONSTRAINT [CK_LICH_TietKetThuc] CHECK ([TietKetThuc]>=(1) AND [TietKetThuc]<=(12) AND [TietKetThuc]>=[TietBatDau]),
  PRIMARY KEY (MaLich)
);
CREATE TABLE dbo.NHATKY_HETHONG (
  MaNK bigint IDENTITY NOT NULL,
  ThoiGian datetime2(0) NOT NULL DEFAULT (sysdatetime()),
  MaND varchar(10) NULL,
  TenDangNhap varchar(50) NULL,
  HanhDong nvarchar(60) NOT NULL,
  DoiTuong nvarchar(60) NOT NULL,
  MaDoiTuong nvarchar(40) NULL,
  ChiTiet nvarchar(400) NULL,
  PRIMARY KEY (MaNK)
);
CREATE UNIQUE INDEX [UQ_NGUOIDUNG_TenDangNhap] ON NGUOIDUNG (TenDangNhap);
CREATE UNIQUE INDEX [UX_NGUOIDUNG_MaGV] ON NGUOIDUNG (MaGV) WHERE ([MaGV] IS NOT NULL);
CREATE UNIQUE INDEX [UQ_KHOA_TenKhoa] ON KHOA (TenKhoa);
CREATE INDEX [IX_BoMon_MaKhoa] ON BOMON (MaKhoa);
CREATE UNIQUE INDEX [UQ_GIAOVIEN_Email] ON GIAOVIEN (Email);
CREATE INDEX [IX_GiaoVien_MaBM] ON GIAOVIEN (MaBM,TrangThai);
CREATE INDEX [IX_MonHoc_MaBM] ON MONHOC (MaBM);
CREATE UNIQUE INDEX [UQ_HOCKY_TenHK_NamHoc] ON HOCKY (TenHK,NamHoc);
CREATE INDEX [IX_LopHocPhan_MaHK_TrangThai_MaMH] ON LOPHOCPHAN (MaHK,TrangThai,MaMH) INCLUDE (TenLop);
CREATE UNIQUE INDEX [UQ_LCN_TenLCN] ON LOPCHUYENNGANH (TenLCN);
CREATE INDEX [IX_LopChuyenNganh_MaBM] ON LOPCHUYENNGANH (MaBM,KhoaHoc);
CREATE INDEX [IX_LHP_LCN_MaLCN] ON LHP_LCN (MaLCN);
CREATE UNIQUE INDEX [UQ_PCGD_GV_LHP_Active] ON PHANCONGGIANGDAY (MaGV,MaLHP) WHERE ([TrangThai]=N'Đã duyệt');
CREATE INDEX [IX_PhanCong_MaLHP_TrangThai] ON PHANCONGGIANGDAY (MaLHP,TrangThai) INCLUDE (VaiTro,SoTietPhanCong,MaGV);
CREATE INDEX [IX_PhanCong_MaGV_TrangThai] ON PHANCONGGIANGDAY (MaGV,TrangThai) INCLUDE (MaLHP,VaiTro,SoTietPhanCong);
CREATE UNIQUE INDEX [UQ_LICH_Phong_Ngay_Tiet] ON LICHGIANGDAY (MaPhong,NgayHoc,TietBatDau);
CREATE INDEX [IX_LichGiangDay_NgayHoc_TrangThai] ON LICHGIANGDAY (NgayHoc,TrangThai) INCLUDE (MaPC,MaPhong,TietBatDau,TietKetThuc);
CREATE INDEX [IX_LichGiangDay_MaPhong_TrangThai] ON LICHGIANGDAY (MaPhong,TrangThai) INCLUDE (MaPC,TietBatDau,TietKetThuc);
CREATE INDEX [IX_LichGiangDay_NgayHocDesc_Tiet] ON LICHGIANGDAY (NgayHoc DESC,TietBatDau,MaLich) INCLUDE (MaPhong,TrangThai,MaPC);
CREATE INDEX [IX_LichGiangDay_MaPC_TrangThai] ON LICHGIANGDAY (MaPC,TrangThai) INCLUDE (NgayHoc,TietBatDau,TietKetThuc,MaPhong);
CREATE INDEX [IX_NhatKy_ThoiGian] ON NHATKY_HETHONG (ThoiGian DESC,MaNK DESC) INCLUDE (MaND,HanhDong,DoiTuong);
ALTER TABLE PHANCONGGIANGDAY ADD FOREIGN KEY(NguoiDeXuat) REFERENCES NGUOIDUNG(MaND) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE PHANCONGGIANGDAY ADD FOREIGN KEY(NguoiDuyet) REFERENCES NGUOIDUNG(MaND) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE BOMON ADD FOREIGN KEY(MaKhoa) REFERENCES KHOA(MaKhoa) ON UPDATE CASCADE ON DELETE NO ACTION;
ALTER TABLE GIAOVIEN ADD FOREIGN KEY(MaBM) REFERENCES BOMON(MaBM) ON UPDATE CASCADE ON DELETE NO ACTION;
ALTER TABLE MONHOC ADD FOREIGN KEY(MaBM) REFERENCES BOMON(MaBM) ON UPDATE CASCADE ON DELETE NO ACTION;
ALTER TABLE LOPCHUYENNGANH ADD FOREIGN KEY(MaBM) REFERENCES BOMON(MaBM) ON UPDATE CASCADE ON DELETE NO ACTION;
ALTER TABLE NGUOIDUNG ADD FOREIGN KEY(MaGV) REFERENCES GIAOVIEN(MaGV) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE PHANCONGGIANGDAY ADD FOREIGN KEY(MaGV) REFERENCES GIAOVIEN(MaGV) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LOPHOCPHAN ADD FOREIGN KEY(MaMH) REFERENCES MONHOC(MaMH) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LOPHOCPHAN ADD FOREIGN KEY(MaHK) REFERENCES HOCKY(MaHK) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LHP_LCN ADD FOREIGN KEY(MaLHP) REFERENCES LOPHOCPHAN(MaLHP) ON UPDATE NO ACTION ON DELETE CASCADE;
ALTER TABLE PHANCONGGIANGDAY ADD FOREIGN KEY(MaLHP) REFERENCES LOPHOCPHAN(MaLHP) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LICHGIANGDAY ADD FOREIGN KEY(MaPhong) REFERENCES PHONGHOC(MaPhong) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LHP_LCN ADD FOREIGN KEY(MaLCN) REFERENCES LOPCHUYENNGANH(MaLCN) ON UPDATE NO ACTION ON DELETE NO ACTION;
ALTER TABLE LICHGIANGDAY ADD FOREIGN KEY(MaPC) REFERENCES PHANCONGGIANGDAY(MaPC) ON UPDATE CASCADE ON DELETE CASCADE;