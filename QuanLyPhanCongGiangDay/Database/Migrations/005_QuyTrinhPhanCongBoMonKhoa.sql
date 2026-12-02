SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.PHANCONGGIANGDAY')
      AND name = 'CK_PCGD_TrangThai'
)
    ALTER TABLE dbo.PHANCONGGIANGDAY DROP CONSTRAINT CK_PCGD_TrangThai;
GO

ALTER TABLE dbo.PHANCONGGIANGDAY WITH CHECK
ADD CONSTRAINT CK_PCGD_TrangThai
CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối', N'Đã hủy'));
GO

DECLARE @TenCk nvarchar(128);
SELECT TOP (1) @TenCk = cc.name
FROM sys.check_constraints AS cc
JOIN sys.columns AS c ON c.object_id = cc.parent_object_id AND c.column_id = cc.parent_column_id
WHERE cc.parent_object_id = OBJECT_ID('dbo.NGUOIDUNG')
  AND c.name = 'VaiTro';

IF @TenCk IS NOT NULL
BEGIN
    EXEC(N'ALTER TABLE dbo.NGUOIDUNG DROP CONSTRAINT [' + @TenCk + N']');
    ALTER TABLE dbo.NGUOIDUNG WITH CHECK
    ADD CONSTRAINT CK_NGUOIDUNG_VaiTro
    CHECK (VaiTro IN (N'Admin', N'Trưởng khoa', N'Chủ nhiệm bộ môn', N'Giảng viên'));
END
GO
