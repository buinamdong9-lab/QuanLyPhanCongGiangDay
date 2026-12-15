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
        $cols = if ($ds.Tables.Count -gt 0) { ($ds.Tables[0].Columns | ForEach-Object { $_.ColumnName }) -join ", " } else { "" }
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
        return [PSCustomObject]@{ Id=$id; Status="PASS"; Rows=$rows; Ms=$sw.ElapsedMilliseconds; Cols=$cols; Sample=$sample; Error="" }
    } catch {
        $sw.Stop()
        return [PSCustomObject]@{ Id=$id; Status="FAIL"; Rows=0; Ms=$sw.ElapsedMilliseconds; Cols=""; Sample=""; Error=$_.Exception.Message }
    }
}

# 20 DSQH SQL equivalents
$dsqh = @(
    @{ Id="DSQH-01"; Sql="SELECT DISTINCT gv.MaGV, gv.HoTen, gv.HocVi, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM JOIN dbo.KHOA k ON bm.MaKhoa = k.MaKhoa WHERE gv.TrangThai = N'Đang giảng dạy' AND k.MaKhoa = 'CNTT-TT';" },
    @{ Id="DSQH-02"; Sql="SELECT DISTINCT hp.MaLHP, mh.TenMH, mh.SoTinChi, mh.TongSoTiet, hk.TenHK, hk.NamHoc FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.HOCKY hk ON hp.MaHK = hk.MaHK WHERE hp.MaHK = 'HK1_2627' AND hp.TrangThai = N'Đang mở';" },
    @{ Id="DSQH-03"; Sql="SELECT DISTINCT ph.MaPhong, ph.TenPhong, ph.SucChua, ph.Toa, hp.SiSoToiDa FROM dbo.PHONGHOC ph JOIN dbo.LOPHOCPHAN hp ON ph.SucChua >= hp.SiSoToiDa WHERE hp.MaLHP = '03EG';" },
    @{ Id="DSQH-04"; Sql="SELECT DISTINCT gv.MaGV, gv.HoTen, gv.HocVi, mh.TenMH FROM dbo.GIAOVIEN gv CROSS JOIN dbo.MONHOC mh WHERE mh.MaMH = '02AB' AND gv.MaBM = mh.MaBM;" },
    @{ Id="DSQH-05"; Sql="SELECT gv.MaGV, gv.HoTen, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE bm.MaBM = 'BMKHMT' UNION SELECT gv.MaGV, gv.HoTen, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE bm.MaBM = 'BMATTT';" },
    @{ Id="DSQH-06"; Sql="SELECT gv.MaGV, gv.HoTen, gv.HocVi FROM dbo.GIAOVIEN gv WHERE gv.MaGV IN (SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE pc.VaiTro = N'Giảng chính' AND pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627' INTERSECT SELECT pc.MaGV FROM dbo.PHANCONGGIANGDAY pc JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE pc.VaiTro = N'Trợ giảng' AND pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627');" },
    @{ Id="DSQH-07"; Sql="SELECT gv.MaGV, gv.HoTen, gv.Email, bm.TenBM FROM dbo.GIAOVIEN gv JOIN dbo.BOMON bm ON gv.MaBM = bm.MaBM WHERE gv.MaGV IN (SELECT MaGV FROM dbo.GIAOVIEN WHERE TrangThai = N'Đang giảng dạy' EXCEPT SELECT MaGV FROM dbo.NGUOIDUNG WHERE MaGV IS NOT NULL);" },
    @{ Id="DSQH-08"; Sql="SELECT lcn.MaLCN, lcn.TenLCN, lcn.MaBM FROM dbo.LOPCHUYENNGANH lcn WHERE lcn.MaLCN IN (SELECT g.MaLCN FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP WHERE hp.MaMH = '48AE' AND hp.MaHK = 'HK1_2627' EXCEPT SELECT g.MaLCN FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP WHERE hp.MaMH = '72BN' AND hp.MaHK = 'HK1_2627');" },
    @{ Id="DSQH-09"; Sql="SELECT DISTINCT p1.MaLHP, p1.MaGV AS MaGV1, p1.VaiTro AS VT1, p2.MaGV AS MaGV2, p2.VaiTro AS VT2 FROM dbo.PHANCONGGIANGDAY p1 JOIN dbo.PHANCONGGIANGDAY p2 ON p1.MaLHP = p2.MaLHP AND p1.MaGV < p2.MaGV WHERE p1.TrangThai = N'Đã duyệt' AND p2.TrangThai = N'Đã duyệt';" },
    @{ Id="DSQH-10"; Sql="SELECT DISTINCT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, hp.MaLHP, mh.TenMH FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.PHANCONGGIANGDAY pc ON hp.MaLHP = pc.MaLHP JOIN dbo.LICHGIANGDAY l ON pc.MaPC = l.MaPC WHERE g.MaLCN = 'TTNT60' AND pc.TrangThai = N'Đã duyệt' AND l.NgayHoc BETWEEN '2026-08-01' AND '2026-08-31' AND l.TrangThai <> N'Nghỉ';" },
    @{ Id="DSQH-11"; Sql="SELECT lcn.MaLCN, lcn.TenLCN FROM dbo.LOPCHUYENNGANH lcn WHERE NOT EXISTS (SELECT 1 FROM dbo.MONHOC mh WHERE mh.MaMH IN ('48AE','45AK','50AC') AND NOT EXISTS (SELECT 1 FROM dbo.LHP_LCN g JOIN dbo.LOPHOCPHAN hp ON g.MaLHP = hp.MaLHP WHERE g.MaLCN = lcn.MaLCN AND hp.MaHK = 'HK1_2627' AND hp.MaMH = mh.MaMH));" },
    @{ Id="DSQH-12"; Sql="SELECT gv.MaGV, gv.HoTen, gv.MaBM FROM dbo.GIAOVIEN gv WHERE NOT EXISTS (SELECT DISTINCT VaiTro FROM dbo.PHANCONGGIANGDAY vt WHERE NOT EXISTS (SELECT 1 FROM dbo.PHANCONGGIANGDAY pc WHERE pc.MaGV = gv.MaGV AND pc.TrangThai = N'Đã duyệt' AND pc.VaiTro = vt.VaiTro));" },
    @{ Id="DSQH-13"; Sql="SELECT k.MaKhoa, k.TenKhoa, COUNT(DISTINCT bm.MaBM) AS SoBM, COUNT(DISTINCT gv.MaGV) AS SoGV FROM dbo.KHOA k LEFT JOIN dbo.BOMON bm ON k.MaKhoa = bm.MaKhoa LEFT JOIN dbo.GIAOVIEN gv ON bm.MaBM = gv.MaBM GROUP BY k.MaKhoa, k.TenKhoa;" },
    @{ Id="DSQH-14"; Sql="SELECT gv.MaGV, gv.HoTen, gv.DinhMucTiet, COUNT(DISTINCT pc.MaLHP) AS SoLop, ISNULL(SUM(pc.SoTietPhanCong), 0) AS TongTiet FROM dbo.GIAOVIEN gv JOIN dbo.PHANCONGGIANGDAY pc ON gv.MaGV = pc.MaGV JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE pc.TrangThai = N'Đã duyệt' AND hp.MaHK = 'HK1_2627' GROUP BY gv.MaGV, gv.HoTen, gv.DinhMucTiet;" },
    @{ Id="DSQH-15"; Sql="SELECT nd.MaND, nd.TenDangNhap, nd.VaiTro, nd.MaGV, gv.HoTen FROM dbo.NGUOIDUNG nd LEFT JOIN dbo.GIAOVIEN gv ON nd.MaGV = gv.MaGV WHERE nd.TrangThai = N'Hoạt động';" },
    @{ Id="DSQH-16"; Sql="SELECT ph.MaPhong, ph.TenPhong, ph.SucChua, COUNT(l.MaLich) AS SoBuoi, ISNULL(SUM(l.SoTiet), 0) AS TongTiet FROM dbo.PHONGHOC ph LEFT JOIN dbo.LICHGIANGDAY l ON ph.MaPhong = l.MaPhong AND l.TrangThai <> N'Nghỉ' GROUP BY ph.MaPhong, ph.TenPhong, ph.SucChua;" },
    @{ Id="DSQH-17"; Sql="SELECT DISTINCT l.NgayHoc, l.TietBatDau, l.TietKetThuc, l.MaPhong, hp.MaLHP, mh.TenMH, gv.HoTen FROM dbo.LICHGIANGDAY l JOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.GIAOVIEN gv ON pc.MaGV = gv.MaGV WHERE l.TrangThai = N'Thi' AND hp.MaHK = 'HK1_2627';" },
    @{ Id="DSQH-18"; Sql="SELECT ph.MaPhong, ph.TenPhong, ph.Toa, ph.SucChua FROM dbo.PHONGHOC ph WHERE ph.MaPhong IN (SELECT MaPhong FROM dbo.PHONGHOC EXCEPT SELECT l.MaPhong FROM dbo.LICHGIANGDAY l JOIN dbo.PHANCONGGIANGDAY pc ON l.MaPC = pc.MaPC JOIN dbo.LOPHOCPHAN hp ON pc.MaLHP = hp.MaLHP WHERE l.TrangThai = N'Thi' AND hp.MaHK = 'HK1_2627');" },
    @{ Id="DSQH-19"; Sql="SELECT hp.MaLHP, mh.TenMH, hp.SiSoToiDa, COUNT(g.MaLCN) AS SoLopGhep, SUM(lcn.SiSo) AS TongSiSo FROM dbo.LOPHOCPHAN hp JOIN dbo.MONHOC mh ON hp.MaMH = mh.MaMH JOIN dbo.LHP_LCN g ON hp.MaLHP = g.MaLHP JOIN dbo.LOPCHUYENNGANH lcn ON g.MaLCN = lcn.MaLCN GROUP BY hp.MaLHP, mh.TenMH, hp.SiSoToiDa HAVING COUNT(g.MaLCN) >= 3;" },
    @{ Id="DSQH-20"; Sql="SELECT nd.TenDangNhap, nd.VaiTro, COUNT(nk.MaNK) AS SoLuotThaoTac FROM dbo.NGUOIDUNG nd LEFT JOIN dbo.NHATKY_HETHONG nk ON nd.TenDangNhap = nk.TenDangNhap GROUP BY nd.TenDangNhap, nd.VaiTro;" }
)

$res = @()
foreach ($item in $dsqh) {
    $res += Run-QueryTest $item.Id $item.Sql
}
$conn.Close()
$res | Format-Table Id, Status, Rows, Ms, Error -AutoSize
$res | Export-Csv -Path "BaoCao_HoanThien\05_SQL_KiemThu\dsqh_20_results.csv" -NoTypeInformation -Encoding UTF8
