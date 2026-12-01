using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class HocKyDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien)
    {
        var cmd = new SqlCommand("dbo.sp_HocKy_" + ten, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static HocKy Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetString(2), doc.GetDateTime(3), doc.GetDateTime(4));

    public static async Task<TrangHocKy> LayTrang(Phien phien, string tim, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangHocKy(new List<HocKy>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task Ghi(Phien phien, HocKy? cu, HocKy? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        Chuoi(cmd, "@MaHK", SqlDbType.VarChar, 10, (cu ?? moi!).MaHK);
        if (cu != null)
        {
            Chuoi(cmd, "@TenCu", SqlDbType.NVarChar, 30, cu.TenHK);
            Chuoi(cmd, "@NamHocCu", SqlDbType.VarChar, 9, cu.NamHoc);
            cmd.Parameters.Add("@BatDauCu", SqlDbType.Date).Value = cu.NgayBatDau.Date;
            cmd.Parameters.Add("@KetThucCu", SqlDbType.Date).Value = cu.NgayKetThuc.Date;
        }
        if (moi != null)
        {
            Chuoi(cmd, "@TenHK", SqlDbType.NVarChar, 30, moi.TenHK);
            Chuoi(cmd, "@NamHoc", SqlDbType.VarChar, 9, moi.NamHoc);
            cmd.Parameters.Add("@BatDau", SqlDbType.Date).Value = moi.NgayBatDau.Date;
            cmd.Parameters.Add("@KetThuc", SqlDbType.Date).Value = moi.NgayKetThuc.Date;
        }
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã học kỳ hoặc tên học kỳ trong năm học này đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Học kỳ đã có lớp học phần nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51004)
        {
            throw new InvalidOperationException("Khoảng ngày mới không bao gồm tất cả buổi học đã xếp lịch.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
