SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhanCong_MaLHP_TrangThai' AND object_id = OBJECT_ID(N'dbo.PHANCONGGIANGDAY'))
    CREATE NONCLUSTERED INDEX IX_PhanCong_MaLHP_TrangThai
        ON dbo.PHANCONGGIANGDAY (MaLHP, TrangThai)
        INCLUDE (VaiTro, SoTietPhanCong, MaGV);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhanCong_MaGV_TrangThai' AND object_id = OBJECT_ID(N'dbo.PHANCONGGIANGDAY'))
    CREATE NONCLUSTERED INDEX IX_PhanCong_MaGV_TrangThai
        ON dbo.PHANCONGGIANGDAY (MaGV, TrangThai)
        INCLUDE (MaLHP, VaiTro, SoTietPhanCong);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LopHocPhan_MaHK_TrangThai_MaMH' AND object_id = OBJECT_ID(N'dbo.LOPHOCPHAN'))
    CREATE NONCLUSTERED INDEX IX_LopHocPhan_MaHK_TrangThai_MaMH
        ON dbo.LOPHOCPHAN (MaHK, TrangThai, MaMH)
        INCLUDE (TenLop);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LichGiangDay_NgayHoc_TrangThai' AND object_id = OBJECT_ID(N'dbo.LICHGIANGDAY'))
    CREATE NONCLUSTERED INDEX IX_LichGiangDay_NgayHoc_TrangThai
        ON dbo.LICHGIANGDAY (NgayHoc, TrangThai)
        INCLUDE (MaLHP, MaPhong, TietBatDau, TietKetThuc);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LichGiangDay_MaPhong_TrangThai' AND object_id = OBJECT_ID(N'dbo.LICHGIANGDAY'))
    CREATE NONCLUSTERED INDEX IX_LichGiangDay_MaPhong_TrangThai
        ON dbo.LICHGIANGDAY (MaPhong, TrangThai)
        INCLUDE (MaLHP, TietBatDau, TietKetThuc);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LichGiangDay_NgayHocDesc_Tiet' AND object_id = OBJECT_ID(N'dbo.LICHGIANGDAY'))
    CREATE NONCLUSTERED INDEX IX_LichGiangDay_NgayHocDesc_Tiet
        ON dbo.LICHGIANGDAY (NgayHoc DESC, TietBatDau ASC, MaLich ASC)
        INCLUDE (MaLHP, MaPhong, TrangThai, MaPC);
GO
