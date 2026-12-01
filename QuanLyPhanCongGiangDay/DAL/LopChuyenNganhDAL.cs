using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class LopChuyenNganhDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien)
    {
        var cmd = new SqlCommand("dbo.sp_LopChuyenNganh_" + ten, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static LopChuyenNganh Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetString(2), doc.GetInt32(3), doc.GetString(4), doc.GetString(5));

    public static async Task<TrangLopChuyenNganh> LayTrang(Phien phien, string tim, string? locBoMon, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocBoMon", SqlDbType.VarChar, 20, locBoMon);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangLopChuyenNganh(new List<LopChuyenNganh>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemThongTin(SqlCommand cmd, LopChuyenNganh lcn, string duoi)
    {
        Chuoi(cmd, "@TenLCN" + duoi, SqlDbType.NVarChar, 200, lcn.TenLCN);
        Chuoi(cmd, "@KhoaHoc" + duoi, SqlDbType.VarChar, 10, lcn.KhoaHoc);
        cmd.Parameters.Add("@SiSo" + duoi, SqlDbType.Int).Value = lcn.SiSo;
        Chuoi(cmd, "@MaBM" + duoi, SqlDbType.VarChar, 20, lcn.MaBM);
    }

    public static async Task Ghi(Phien phien, LopChuyenNganh? cu, LopChuyenNganh? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        Chuoi(cmd, "@MaLCN", SqlDbType.VarChar, 15, (cu ?? moi!).MaLCN);
        if (cu != null) ThemThongTin(cmd, cu, "Cu");
        if (moi != null) ThemThongTin(cmd, moi, "");
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã lớp chuyên ngành hoặc tên lớp chuyên ngành đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Lớp chuyên ngành đang được ghép vào lớp học phần nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Bộ môn đã chọn không còn tồn tại hoặc sĩ số không hợp lệ.", ex);
        }
        catch (SqlException ex) when (ex.Number is 51004 or 51005)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
