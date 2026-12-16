using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class GoiYDAL
{
    public static async Task<List<GoiYGiaoVien>> LayGoiYGiaoVienAsync(Phien phien, string maLhp)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_GoiY_PhanCong", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@MaND", SqlDbType.VarChar, 10).Value = phien.MaND;
        cmd.Parameters.Add("@MaLHP", SqlDbType.VarChar, 15).Value = maLhp;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<GoiYGiaoVien>();
            while (await doc.ReadAsync())
                ds.Add(new GoiYGiaoVien(doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
                    doc.GetBoolean(4), doc.GetInt32(5), doc.GetInt32(6), doc.GetInt32(7), doc.GetString(8)));
            return ds;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<GoiYKhungLich>> LayGoiYKhungLichAsync(
        Phien phien, string maLhp, DateTime ngayHoc, byte soTiet, int? maPc)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_GoiY_LichGiangDay", conn) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.Add("@MaND", SqlDbType.VarChar, 10).Value = phien.MaND;
        cmd.Parameters.Add("@MaLHP", SqlDbType.VarChar, 15).Value = maLhp;
        cmd.Parameters.Add("@NgayHoc", SqlDbType.Date).Value = ngayHoc.Date;
        cmd.Parameters.Add("@SoTiet", SqlDbType.TinyInt).Value = soTiet;
        cmd.Parameters.Add("@MaPC", SqlDbType.Int).Value = (object?)maPc ?? DBNull.Value;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<GoiYKhungLich>();
            while (await doc.ReadAsync())
                ds.Add(new GoiYKhungLich(doc.GetString(0), doc.GetString(1), doc.GetInt32(2), doc.GetByte(3), doc.GetByte(4), doc.GetString(5)));
            return ds;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
