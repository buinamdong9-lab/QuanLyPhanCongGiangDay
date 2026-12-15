$conn = New-Object System.Data.SqlClient.SqlConnection("Server=.\SQLEXPRESS;Database=PhanCongGiangDay;Integrated Security=True;TrustServerCertificate=True")
$conn.Open()

function Run-QueryTest($id, $sql) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    try {
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = $sql
        $cmd.CommandTimeout = 30
        $da = New-Object System.Data.SqlClient.SqlDataAdapter($cmd)
        $ds = New-Object System.Data.DataSet
        [void]$da.Fill($ds)
        $sw.Stop()
        $rows = if ($ds.Tables.Count -gt 0) { $ds.Tables[0].Rows.Count } else { 0 }
        $sample = ""
        if ($rows -gt 0) {
            $r0 = $ds.Tables[0].Rows[0]
            $vals = @()
            foreach ($c in $ds.Tables[0].Columns) {
                $v = $r0[$c.ColumnName]
                $vals += ($c.ColumnName + "=" + $(if ($v -is [DBNull]) { "NULL" } else { $v.ToString() }))
            }
            $sample = $vals -join " | "
        }
        return [PSCustomObject]@{ Id=$id; Status="PASS"; Rows=$rows; Ms=$sw.ElapsedMilliseconds; Sample=$sample; Error="" }
    } catch {
        $sw.Stop()
        return [PSCustomObject]@{ Id=$id; Status="FAIL"; Rows=0; Ms=$sw.ElapsedMilliseconds; Sample=""; Error=$_.Exception.Message }
    }
}

$dsqh_new = @(
    @{ Id="DSQH-21"; Sql="SELECT DISTINCT p.MaPhieu, hk.TenHK, hk.NamHoc, bm.TenBM, k.TenKhoa, p.TrangThai, p.HanNop FROM dbo.PHIEUPHANCONG p JOIN dbo.HOCKY hk ON p.MaHK = hk.MaHK JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM JOIN dbo.KHOA k ON bm.MaKhoa = k.MaKhoa WHERE p.TrangThai = N'Đã duyệt';" },
    @{ Id="DSQH-22"; Sql="SELECT DISTINCT ct.MaPhieu, mh.MaMH, mh.TenMH, ct.SoTietMon, gv.HoTen, ct.VaiTro, ct.SoTietPhanCong FROM dbo.CHITIET_PHIEUPHANCONG ct JOIN dbo.MONHOC mh ON ct.MaMH = mh.MaMH JOIN dbo.GIAOVIEN gv ON ct.MaGV = gv.MaGV WHERE ct.SoTietPhanCong > ct.SoTietMon / 2;" },
    @{ Id="DSQH-23"; Sql="SELECT DISTINCT p.MaPhieu, bm.TenBM, mh.MaMH, mh.TenMH FROM dbo.PHIEUPHANCONG p JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM JOIN dbo.CHITIET_PHIEUPHANCONG ct ON p.MaPhieu = ct.MaPhieu JOIN dbo.MONHOC mh ON ct.MaMH = mh.MaMH WHERE ct.MaGV IS NULL;" },
    @{ Id="DSQH-24"; Sql="SELECT mh.MaMH, mh.TenMH, mh.TongSoTiet, bm.TenBM FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE mh.SoTietTH > 0 UNION SELECT mh.MaMH, mh.TenMH, mh.TongSoTiet, bm.TenBM FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE mh.SoTinChi >= 4;" },
    @{ Id="DSQH-25"; Sql="SELECT gv.MaGV, gv.HoTen, gv.HocVi FROM dbo.GIAOVIEN gv WHERE gv.MaGV IN (SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt' INTERSECT SELECT ct.MaGV FROM dbo.CHITIET_PHIEUPHANCONG ct JOIN dbo.PHIEUPHANCONG p ON ct.MaPhieu = p.MaPhieu WHERE p.MaHK = 'HK1_2627' AND ct.MaGV IS NOT NULL);" },
    @{ Id="DSQH-26"; Sql="SELECT gv.MaGV, gv.HoTen, gv.DinhMucTiet, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE gv.MaGV IN (SELECT MaGV FROM dbo.GIAOVIEN WHERE TrangThai = N'Đang giảng dạy' EXCEPT SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE hp.MaHK = 'HK1_2627' AND pc.TrangThai = N'Đã duyệt');" },
    @{ Id="DSQH-27"; Sql="SELECT DISTINCT hp.MaLHP, hp.TenLop, mh.TenMH, hp.MaHK FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH WHERE hp.MaLHP IN (SELECT MaLHP FROM dbo.LOPHOCPHAN WHERE MaHK = 'HK1_2627' AND TrangThai = N'Đang mở' EXCEPT SELECT MaLHP FROM dbo.PHANCONGGIANGDAY WHERE TrangThai = N'Đã duyệt');" },
    @{ Id="DSQH-28"; Sql="SELECT DISTINCT p1.MaPhieu, p1.MaMH, p1.MaGV AS MaGV1, p2.MaGV AS MaGV2 FROM dbo.CHITIET_PHIEUPHANCONG p1 JOIN dbo.CHITIET_PHIEUPHANCONG p2 ON p1.MaPhieu = p2.MaPhieu AND p1.MaMH = p2.MaMH AND p1.MaGV < p2.MaGV WHERE p1.MaGV IS NOT NULL AND p2.MaGV IS NOT NULL;" },
    @{ Id="DSQH-29"; Sql="SELECT DISTINCT nd.MaND, nd.TenDangNhap, nd.VaiTro FROM dbo.NGUOIDUNG nd CROSS JOIN dbo.HOCKY hk WHERE hk.MaHK = 'HK1_2627' AND nd.VaiTro IN (N'Trưởng khoa', N'Chủ nhiệm bộ môn');" },
    @{ Id="DSQH-30"; Sql="SELECT DISTINCT pc.MaPC, hp.MaLHP, gv.HoTen AS GiangVien, nd1.TenDangNhap AS NguoiDeXuat, nd2.TenDangNhap AS NguoiDuyet, pc.NgayDuyet FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP JOIN dbo.GIAOVIEN gv ON pc.MaGV = gv.MaGV JOIN dbo.NGUOIDUNG nd1 ON pc.NguoiDeXuat = nd1.MaND JOIN dbo.NGUOIDUNG nd2 ON pc.NguoiDuyet = nd2.MaND WHERE pc.TrangThai = N'Đã duyệt';" },
    @{ Id="DSQH-31"; Sql="SELECT bm.MaBM, bm.TenBM FROM dbo.BOMON bm WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY hk WHERE hk.NamHoc = '2026-2027' AND NOT EXISTS (SELECT 1 FROM dbo.PHIEUPHANCONG p WHERE p.MaBM = bm.MaBM AND p.MaHK = hk.MaHK));" },
    @{ Id="DSQH-32"; Sql="SELECT k.MaKhoa, k.TenKhoa FROM dbo.KHOA k WHERE NOT EXISTS (SELECT 1 FROM dbo.HOCKY hk WHERE hk.NamHoc = '2026-2027' AND NOT EXISTS (SELECT 1 FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM WHERE bm.MaKhoa = k.MaKhoa AND hp.MaHK = hk.MaHK));" },
    @{ Id="DSQH-33"; Sql="SELECT p.MaPhieu, bm.TenBM, p.TrangThai, COUNT(DISTINCT ct.MaMH) AS SoMon, ISNULL(SUM(ct.SoTietPhanCong), 0) AS TongTietPC FROM dbo.PHIEUPHANCONG p JOIN dbo.BOMON bm ON p.MaBM = bm.MaBM LEFT JOIN dbo.CHITIET_PHIEUPHANCONG ct ON p.MaPhieu = ct.MaPhieu GROUP BY p.MaPhieu, bm.TenBM, p.TrangThai;" },
    @{ Id="DSQH-34"; Sql="SELECT mh.MaMH, mh.TenMH, bm.TenBM, COUNT(DISTINCT hp.MaLHP) AS SoLopMo, ISNULL(SUM(hp.SiSoToiDa), 0) AS TongSiSo FROM dbo.MONHOC mh JOIN dbo.BOMON bm ON mh.MaBM = bm.MaBM LEFT JOIN dbo.LOPHOCPHAN hp ON mh.MaMH = hp.MaMH AND hp.MaHK = 'HK1_2627' GROUP BY mh.MaMH, mh.TenMH, bm.TenBM;" },
    @{ Id="DSQH-35"; Sql="SELECT gv.MaGV, gv.HoTen, bm.TenBM, COUNT(l.MaLich) AS SoBuoiDay, ISNULL(SUM(l.SoTiet), 0) AS TongTietDay FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM LEFT JOIN dbo.PHANCONGGIANGDAY pc ON gv.MaGV = pc.MaGV AND pc.TrangThai = N'Đã duyệt' LEFT JOIN dbo.LICHGIANGDAY l ON pc.MaPC = l.MaPC AND l.TrangThai <> N'Nghỉ' GROUP BY gv.MaGV, gv.HoTen, bm.TenBM;" },
    @{ Id="DSQH-36"; Sql="SELECT lcn.MaLCN, lcn.TenLCN, lcn.SiSo, COUNT(DISTINCT g.MaLHP) AS SoLopHP FROM dbo.LOPCHUYENNGANH lcn LEFT JOIN dbo.LHP_LCN g ON lcn.MaLCN = g.MaLCN GROUP BY lcn.MaLCN, lcn.TenLCN, lcn.SiSo;" },
    @{ Id="DSQH-37"; Sql="SELECT DISTINCT l.MaLich, l.NgayHoc, l.Thu, l.TietBatDau, l.TietKetThuc, ph.MaPhong, hp.MaLHP, mh.TenMH FROM dbo.LICHGIANGDAY l JOIN dbo.PHONGHOC ph ON l.MaPhong = ph.MaPhong JOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH WHERE l.Thu = 2 AND l.TietBatDau <= 6 AND l.TrangThai = N'Bình thường';" },
    @{ Id="DSQH-38"; Sql="SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua FROM dbo.PHONGHOC ph WHERE ph.MaPhong IN (SELECT MaPhong FROM dbo.PHONGHOC WHERE LoaiPhong = N'Thực hành' EXCEPT SELECT l.MaPhong FROM dbo.LICHGIANGDAY l WHERE l.NgayHoc = '2026-09-14' AND l.TrangThai <> N'Nghỉ');" },
    @{ Id="DSQH-39"; Sql="SELECT hk.MaHK, hk.TenHK, hk.NamHoc, COUNT(DISTINCT hp.MaLHP) AS SoLopHP, COUNT(DISTINCT p.MaPhieu) AS SoPhieuPC FROM dbo.HOCKY hk LEFT JOIN dbo.LOPHOCPHAN hp ON hk.MaHK = hp.MaHK LEFT JOIN dbo.PHIEUPHANCONG p ON hk.MaHK = p.MaHK GROUP BY hk.MaHK, hk.TenHK, hk.NamHoc;" },
    @{ Id="DSQH-40"; Sql="SELECT k.TenKhoa, COUNT(DISTINCT bm.MaBM) AS SoBoMon, COUNT(DISTINCT lcn.MaLCN) AS SoLopCN, COUNT(DISTINCT mh.MaMH) AS SoMonHoc FROM dbo.KHOA k LEFT JOIN dbo.BOMON bm ON k.MaKhoa = bm.MaKhoa LEFT JOIN dbo.LOPCHUYENNGANH lcn ON bm.MaBM = lcn.MaBM LEFT JOIN dbo.MONHOC mh ON bm.MaBM = mh.MaBM GROUP BY k.TenKhoa;" }
)

$res = @()
foreach ($item in $dsqh_new) {
    $res += Run-QueryTest $item.Id $item.Sql
}
$conn.Close()
$res | Format-Table Id, Status, Rows, Ms, Error -AutoSize
$res | Export-Csv -Path "BaoCao_HoanThien\05_SQL_KiemThu\dsqh_21_40_results.csv" -NoTypeInformation -Encoding UTF8
