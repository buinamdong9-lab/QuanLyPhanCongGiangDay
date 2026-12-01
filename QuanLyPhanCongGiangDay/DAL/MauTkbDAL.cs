using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class MauTkbDAL
{
    private static void ThemChuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    public static async Task<DuLieuMauTkbHocVien> LayDuLieuAsync(
        Phien phien, string maHk, string? locLcn, string? locGv, string? locPhong, string? locLhp, string? locKhoaHoc, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_ThoiKhoaBieu_MauHocVien", conn) { CommandType = CommandType.StoredProcedure };
        ThemChuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        ThemChuoi(cmd, "@MaHK", SqlDbType.VarChar, 10, maHk);
        ThemChuoi(cmd, "@LocLCN", SqlDbType.VarChar, 15, locLcn);
        ThemChuoi(cmd, "@LocGV", SqlDbType.VarChar, 10, locGv);
        ThemChuoi(cmd, "@LocPhong", SqlDbType.VarChar, 10, locPhong);
        ThemChuoi(cmd, "@LocLHP", SqlDbType.VarChar, 15, locLhp);
        ThemChuoi(cmd, "@LocKhoaHoc", SqlDbType.VarChar, 10, locKhoaHoc);

        try
        {
            await conn.OpenAsync(huy);
            using var doc = await cmd.ExecuteReaderAsync(huy);
            if (!await doc.ReadAsync(huy))
                throw new InvalidOperationException("Không tìm thấy thông tin học kỳ để kết xuất thời khóa biểu.");

            string hkMa = doc.GetString(0);
            string hkTen = doc.GetString(1);
            string hkNam = doc.GetString(2);
            DateTime hkBatDau = doc.GetDateTime(3);
            DateTime hkKetThuc = doc.GetDateTime(4);

            var dsLop = new List<TrangTkbLop>();
            var theoMaLop = new Dictionary<string, TrangTkbLop>(StringComparer.OrdinalIgnoreCase);

            await doc.NextResultAsync(huy);
            while (await doc.ReadAsync(huy))
            {
                string maLcn = doc.GetString(0);
                if (!theoMaLop.TryGetValue(maLcn, out var lop))
                {
                    lop = new TrangTkbLop(maLcn, doc.GetString(1), doc.GetString(2), doc.GetInt32(3), [], []);
                    theoMaLop[maLcn] = lop;
                    dsLop.Add(lop);
                }

                lop.MonHoc.Add(new MonHocMauTkb(
                    doc.GetString(4),
                    doc.GetString(5),
                    doc.GetString(6),
                    doc.GetInt32(7),
                    doc.GetInt32(8),
                    doc.GetInt32(9),
                    doc.GetInt32(10),
                    doc.GetString(11),
                    doc.GetString(12),
                    doc.GetString(13)));
            }

            await doc.NextResultAsync(huy);
            while (await doc.ReadAsync(huy))
            {
                string maLcn = doc.GetString(0);
                if (!theoMaLop.TryGetValue(maLcn, out var lop)) continue;

                lop.BuoiHoc.Add(new BuoiMauTkb(
                    doc.GetInt32(1),
                    doc.GetDateTime(2),
                    doc.GetByte(3),
                    doc.GetByte(4),
                    doc.GetInt32(5),
                    doc.GetString(6),
                    doc.GetString(7),
                    doc.GetString(8),
                    doc.GetString(9),
                    doc.GetString(10)));
            }

            return new DuLieuMauTkbHocVien(hkMa, hkTen, hkNam, hkBatDau, hkKetThuc, dsLop);
        }
        catch (SqlException ex)
        {
            throw LoiSql.ChuyenDoi(ex);
        }
    }
}
