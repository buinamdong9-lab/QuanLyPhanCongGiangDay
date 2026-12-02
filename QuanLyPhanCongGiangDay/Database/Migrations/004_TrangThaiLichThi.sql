SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

/* ============================================================================
   004_TrangThaiLichThi.sql (Idempotent, UTF-8)
   Mở rộng CHECK constraint CK_LICH_TrangThai trên dbo.LICHGIANGDAY để hỗ trợ
   trạng thái N'Thi' phục vụ phân chia lịch thi kết thúc học phần.
   ============================================================================ */
IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.LICHGIANGDAY')
      AND name = 'CK_LICH_TrangThai'
      AND definition LIKE N'%Thi%'
)
BEGIN
    IF OBJECT_ID('dbo.CK_LICH_TrangThai', 'C') IS NOT NULL
        ALTER TABLE dbo.LICHGIANGDAY DROP CONSTRAINT CK_LICH_TrangThai;

    ALTER TABLE dbo.LICHGIANGDAY
        ADD CONSTRAINT CK_LICH_TrangThai
        CHECK (TrangThai IN (N'Bình thường', N'Đã học', N'Nghỉ', N'Thi'));
END;
GO
