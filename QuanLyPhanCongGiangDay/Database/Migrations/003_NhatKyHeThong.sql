SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.NHATKY_HETHONG', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NHATKY_HETHONG (
        MaNK bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_NHATKY_HETHONG PRIMARY KEY,
        ThoiGian datetime2(0) NOT NULL CONSTRAINT DF_NHATKY_ThoiGian DEFAULT (SYSDATETIME()),
        MaND varchar(10) NULL,
        TenDangNhap varchar(50) NULL,
        HanhDong nvarchar(60) NOT NULL,
        DoiTuong nvarchar(60) NOT NULL,
        MaDoiTuong nvarchar(40) NULL,
        ChiTiet nvarchar(400) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.NHATKY_HETHONG') AND name = 'IX_NhatKy_ThoiGian')
BEGIN
    CREATE NONCLUSTERED INDEX IX_NhatKy_ThoiGian
        ON dbo.NHATKY_HETHONG (ThoiGian DESC, MaNK DESC)
        INCLUDE (MaND, HanhDong, DoiTuong);
END
GO
