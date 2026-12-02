using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class BoMonDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien)
    {
        var cmd = new SqlCommand("dbo.sp_BoMon_" + ten, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static BoMon Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.IsDBNull(2) ? null : doc.GetString(2), doc.IsDBNull(3) ? null : doc.GetString(3), doc.GetString(4), doc.GetString(5),
        doc.FieldCount > 6 && !doc.IsDBNull(6) ? doc.GetString(6) : "Chưa bổ nhiệm");

    public static async Task<TrangBoMon> LayTrang(Phien phien, string tim, string? locKhoa, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocKhoa", SqlDbType.VarChar, 10, locKhoa);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangBoMon(new List<BoMon>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<LuaChonKhoa>> ChonKhoa(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "ChonKhoa", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var khoa = new List<LuaChonKhoa>();
            while (await doc.ReadAsync()) khoa.Add(new LuaChonKhoa(doc.GetString(0), doc.GetString(1)));
            return khoa;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task Ghi(Phien phien, BoMon? cu, BoMon? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        Chuoi(cmd, "@MaBM", SqlDbType.VarChar, 20, (cu ?? moi!).MaBM);
        if (cu != null)
        {
            Chuoi(cmd, "@KhoaCu", SqlDbType.VarChar, 10, cu.MaKhoa);
            Chuoi(cmd, "@TenCu", SqlDbType.NVarChar, 100, cu.TenBM);
            Chuoi(cmd, "@DienThoaiCu", SqlDbType.VarChar, 15, cu.DienThoai);
            Chuoi(cmd, "@EmailCu", SqlDbType.VarChar, 100, cu.Email);
        }
        if (moi != null)
        {
            Chuoi(cmd, "@MaKhoa", SqlDbType.VarChar, 10, moi.MaKhoa);
            Chuoi(cmd, "@TenBM", SqlDbType.NVarChar, 100, moi.TenBM);
            Chuoi(cmd, "@DienThoai", SqlDbType.VarChar, 15, moi.DienThoai);
            Chuoi(cmd, "@Email", SqlDbType.VarChar, 100, moi.Email);
        }
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã bộ môn đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Bộ môn đang được giáo viên, môn học hoặc lớp chuyên ngành tham chiếu.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Khoa đã chọn không còn tồn tại. Hãy tải lại danh mục.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
