-- Chạy riêng trên CSDL đã có dữ liệu; lịch và phân công thuộc mã lớp gốc.
-- Chế độ mặc định chỉ tách lớp chưa có lịch và chưa có phân công.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @ToanBo bit = ISNULL(TRY_CONVERT(bit, SESSION_CONTEXT(N'TachCaLopCoLichSu')), 0);
SELECT DISTINCT g.MaLHP, l.KhoaHoc
INTO #KhoaGoc
FROM dbo.LHP_LCN g WITH (TABLOCKX,HOLDLOCK)
JOIN dbo.LOPCHUYENNGANH l WITH (HOLDLOCK) ON l.MaLCN=g.MaLCN;
SELECT k.MaLHP, k.KhoaHoc, k.MaLHP + '-' + k.KhoaHoc AS MaMoi
INTO #Tach
FROM #KhoaGoc k
WHERE EXISTS (SELECT 1 FROM #KhoaGoc n WHERE n.MaLHP=k.MaLHP AND n.KhoaHoc < k.KhoaHoc)
  AND (@ToanBo=1 OR (
    NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY p WITH (UPDLOCK,HOLDLOCK) WHERE p.MaLHP=k.MaLHP)
    AND NOT EXISTS (SELECT 1 FROM dbo.LICHGIANGDAY h WITH (UPDLOCK,HOLDLOCK) JOIN PHANCONGGIANGDAY pc ON pc.MaPC=h.MaPC WHERE pc.MaLHP=k.MaLHP)));
IF EXISTS (SELECT 1 FROM #Tach t WHERE LEN(t.MaMoi)>15 OR EXISTS
    (SELECT 1 FROM dbo.LOPHOCPHAN h WITH (UPDLOCK,HOLDLOCK) WHERE h.MaLHP=t.MaMoi))
    THROW 51101,N'Mã lớp mới vượt giới hạn hoặc đã được sử dụng.',1;
INSERT dbo.LOPHOCPHAN(MaLHP,TenLop,SiSoToiDa,TrangThai,MaMH,MaHK)
SELECT t.MaMoi,h.TenLop,h.SiSoToiDa,h.TrangThai,h.MaMH,h.MaHK
FROM #Tach t JOIN dbo.LOPHOCPHAN h ON h.MaLHP=t.MaLHP;
UPDATE g SET MaLHP=t.MaMoi
FROM dbo.LHP_LCN g JOIN dbo.LOPCHUYENNGANH l ON l.MaLCN=g.MaLCN
JOIN #Tach t ON t.MaLHP=g.MaLHP AND t.KhoaHoc=l.KhoaHoc;
SELECT COUNT(*) AS SoLopMoi FROM #Tach;
COMMIT;
DROP TABLE #Tach,#KhoaGoc;
GO
