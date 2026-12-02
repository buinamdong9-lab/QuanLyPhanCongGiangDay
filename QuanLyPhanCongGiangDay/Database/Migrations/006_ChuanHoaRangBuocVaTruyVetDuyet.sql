SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* 1. Ràng buộc bảng NGUOIDUNG */
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('dbo.NGUOIDUNG') AND name = 'CK_NGUOIDUNG_VaiTro')
    ALTER TABLE dbo.NGUOIDUNG WITH CHECK
    ADD CONSTRAINT CK_NGUOIDUNG_VaiTro CHECK (VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID('dbo.NGUOIDUNG') AND name = 'CK_NGUOIDUNG_TrangThai')
    ALTER TABLE dbo.NGUOIDUNG WITH CHECK
    ADD CONSTRAINT CK_NGUOIDUNG_TrangThai CHECK (TrangThai IN (N'Hoạt động', N'Bị khóa'));
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.NGUOIDUNG') AND name = 'UX_NGUOIDUNG_MaGV')
    CREATE UNIQUE INDEX UX_NGUOIDUNG_MaGV ON dbo.NGUOIDUNG (MaGV) WHERE MaGV IS NOT NULL;
GO

/* 2. Cột truy vết phê duyệt 3 cấp trên PHANCONGGIANGDAY */
IF COL_LENGTH('dbo.PHANCONGGIANGDAY', 'NguoiDeXuat') IS NULL
    ALTER TABLE dbo.PHANCONGGIANGDAY ADD NguoiDeXuat varchar(10) NULL;
IF COL_LENGTH('dbo.PHANCONGGIANGDAY', 'NguoiDuyet') IS NULL
    ALTER TABLE dbo.PHANCONGGIANGDAY ADD NguoiDuyet varchar(10) NULL;
IF COL_LENGTH('dbo.PHANCONGGIANGDAY', 'NgayDuyet') IS NULL
    ALTER TABLE dbo.PHANCONGGIANGDAY ADD NgayDuyet datetime2(0) NULL;
IF COL_LENGTH('dbo.PHANCONGGIANGDAY', 'LyDoTuChoi') IS NULL
    ALTER TABLE dbo.PHANCONGGIANGDAY ADD LyDoTuChoi nvarchar(300) NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.PHANCONGGIANGDAY') AND name = 'FK_PCGD_NguoiDeXuat')
    ALTER TABLE dbo.PHANCONGGIANGDAY WITH CHECK
    ADD CONSTRAINT FK_PCGD_NguoiDeXuat FOREIGN KEY (NguoiDeXuat) REFERENCES dbo.NGUOIDUNG(MaND);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.PHANCONGGIANGDAY') AND name = 'FK_PCGD_NguoiDuyet')
    ALTER TABLE dbo.PHANCONGGIANGDAY WITH CHECK
    ADD CONSTRAINT FK_PCGD_NguoiDuyet FOREIGN KEY (NguoiDuyet) REFERENCES dbo.NGUOIDUNG(MaND);
GO

IF EXISTS (SELECT 1 FROM dbo.NGUOIDUNG WHERE MaND = 'ND001')
BEGIN
    UPDATE dbo.PHANCONGGIANGDAY
    SET NguoiDeXuat = ISNULL(NguoiDeXuat, 'ND001'),
        NguoiDuyet  = 'ND001',
        NgayDuyet   = ISNULL(NgayDuyet, CAST(NgayPhanCong AS datetime2(0)))
    WHERE TrangThai = N'Đã duyệt' AND NguoiDuyet IS NULL;
END
GO

/* 3. Index khóa ngoại tối ưu hiệu năng truy vấn */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.LICHGIANGDAY') AND name = 'IX_LichGiangDay_MaLHP_TrangThai')
    CREATE INDEX IX_LichGiangDay_MaLHP_TrangThai
    ON dbo.LICHGIANGDAY (MaLHP, TrangThai) INCLUDE (NgayHoc, TietBatDau, TietKetThuc, MaPhong, MaPC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.BOMON') AND name = 'IX_BoMon_MaKhoa')
    CREATE INDEX IX_BoMon_MaKhoa ON dbo.BOMON (MaKhoa);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.GIAOVIEN') AND name = 'IX_GiaoVien_MaBM')
    CREATE INDEX IX_GiaoVien_MaBM ON dbo.GIAOVIEN (MaBM, TrangThai);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.MONHOC') AND name = 'IX_MonHoc_MaBM')
    CREATE INDEX IX_MonHoc_MaBM ON dbo.MONHOC (MaBM);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.LOPCHUYENNGANH') AND name = 'IX_LopChuyenNganh_MaBM')
    CREATE INDEX IX_LopChuyenNganh_MaBM ON dbo.LOPCHUYENNGANH (MaBM, KhoaHoc);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.PHANCONGGIANGDAY') AND name = 'IX_PhanCong_NguoiDuyet')
    CREATE INDEX IX_PhanCong_NguoiDuyet ON dbo.PHANCONGGIANGDAY (NguoiDuyet) WHERE NguoiDuyet IS NOT NULL;
GO
