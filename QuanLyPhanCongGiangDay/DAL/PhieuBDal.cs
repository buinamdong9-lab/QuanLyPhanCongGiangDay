using System.Data;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class PhieuBDal
{
    internal static async Task<DataSet> Doc(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "sp_B_Doc", phien);
        await conn.OpenAsync().ConfigureAwait(false);
        using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
        var data = new DataSet();
        while (!reader.IsClosed)
        {
            var table = new DataTable();
            table.Load(reader);
            data.Tables.Add(table);
        }
        return data;
    }

    internal static async Task<int> Ghi(Phien phien, LenhB lenh)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "sp_B_Ghi", phien);
        cmd.ThemChuoi("@Lenh", SqlDbType.VarChar, 20, lenh.Lenh);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = lenh.Id;
        cmd.ThemChuoi("@Ban", SqlDbType.VarChar, 18, lenh.Ban);
        cmd.ThemChuoi("@HK", SqlDbType.VarChar, 10, lenh.HK);
        cmd.ThemChuoi("@BM", SqlDbType.VarChar, 20, lenh.BM);
        cmd.ThemChuoi("@Lop", SqlDbType.VarChar, 15, lenh.Lop);
        cmd.ThemChuoi("@LyDo", SqlDbType.NVarChar, 300, lenh.LyDo);
        cmd.ThemChuoi("@Json", SqlDbType.NVarChar, -1, lenh.Json);
        cmd.Parameters.Add("@Han", SqlDbType.Date).Value = (object?)lenh.Han ?? DBNull.Value;
        await conn.OpenAsync().ConfigureAwait(false);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync().ConfigureAwait(false));
    }
}
