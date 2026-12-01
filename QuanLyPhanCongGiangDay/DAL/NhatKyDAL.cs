using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class NhatKyDAL
{
    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? val) =>
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)val ?? DBNull.Value;

    public static async Task GhiAsync(
        Phien phien, string hanhDong, string doiTuong, string? maDoiTuong, string? chiTiet)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_NhatKy_Ghi", conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        Chuoi(cmd, "@HanhDong", SqlDbType.NVarChar, 60, hanhDong);
        Chuoi(cmd, "@DoiTuong", SqlDbType.NVarChar, 60, doiTuong);
        Chuoi(cmd, "@MaDoiTuong", SqlDbType.NVarChar, 40, maDoiTuong);
        Chuoi(cmd, "@ChiTiet", SqlDbType.NVarChar, 400, chiTiet);
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<TrangNhatKy> LayTrangAsync(
        Phien phien, string tim, string? locDoiTuong, DateTime? tuNgay, DateTime? denNgay, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_NhatKy_LayTrang", conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocDoiTuong", SqlDbType.NVarChar, 60, locDoiTuong);
        cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = (object?)tuNgay?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = (object?)denNgay?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var kq = new TrangNhatKy(new List<NhatKyHeThong>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync())
                kq.DanhSach.Add(new NhatKyHeThong(doc.GetInt64(0), doc.GetDateTime(1), doc.GetString(2),
                    doc.GetString(3), doc.GetString(4), doc.GetString(5), doc.GetString(6), doc.GetString(7)));
            return kq;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
