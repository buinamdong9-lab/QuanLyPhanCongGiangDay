using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class PhongHocDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien)
    {
        var cmd = new SqlCommand("dbo.sp_PhongHoc_" + ten, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static PhongHoc Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetInt32(2), doc.IsDBNull(3) ? null : doc.GetString(3), doc.IsDBNull(4) ? null : doc.GetString(4));

    public static async Task<TrangPhongHoc> LayTrang(Phien phien, string tim, string? locLoai, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocLoai", SqlDbType.NVarChar, 60, locLoai);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangPhongHoc(new List<PhongHoc>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<string>> ChonLoai(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "ChonLoai", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var loai = new List<string>();
            while (await doc.ReadAsync()) loai.Add(doc.GetString(0));
            return loai;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemThongTin(SqlCommand cmd, PhongHoc p, string duoi)
    {
        Chuoi(cmd, "@TenPhong" + duoi, SqlDbType.NVarChar, 100, p.TenPhong);
        cmd.Parameters.Add("@SucChua" + duoi, SqlDbType.Int).Value = p.SucChua;
        Chuoi(cmd, "@Toa" + duoi, SqlDbType.NVarChar, 60, p.Toa);
        Chuoi(cmd, "@LoaiPhong" + duoi, SqlDbType.NVarChar, 60, p.LoaiPhong);
    }

    public static async Task Ghi(Phien phien, PhongHoc? cu, PhongHoc? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        Chuoi(cmd, "@MaPhong", SqlDbType.VarChar, 10, (cu ?? moi!).MaPhong);
        if (cu != null) ThemThongTin(cmd, cu, "Cu");
        if (moi != null) ThemThongTin(cmd, moi, "");
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã phòng học đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Phòng học đang có lịch giảng dạy nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Sức chứa phòng học phải lớn hơn 0.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51004)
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
