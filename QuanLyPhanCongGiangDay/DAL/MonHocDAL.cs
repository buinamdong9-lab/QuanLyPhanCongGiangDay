using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class MonHocDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien) =>
        DuLieu.TaoLenh(conn, "dbo.sp_MonHoc_" + ten, phien);

    private static MonHoc Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetByte(2), doc.GetInt32(3), doc.GetInt32(4), doc.GetString(5), doc.GetString(6), doc.GetInt32(7));

    public static async Task<TrangMonHoc> LayTrang(Phien phien, string tim, string? locBoMon, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        cmd.ThemChuoi("@TuTim", SqlDbType.NVarChar, 100, tim);
        cmd.ThemChuoi("@LocBoMon", SqlDbType.VarChar, 20, locBoMon);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangMonHoc(new List<MonHoc>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<LuaChonBoMon>> ChonBoMon(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "ChonBoMon", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var boMon = new List<LuaChonBoMon>();
            while (await doc.ReadAsync()) boMon.Add(new LuaChonBoMon(doc.GetString(0), doc.GetString(1)));
            return boMon;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task Ghi(Phien phien, MonHoc? cu, MonHoc? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        cmd.ThemChuoi("@MaMH", SqlDbType.VarChar, 10, (cu ?? moi!).MaMH);
        if (cu != null)
        {
            cmd.ThemChuoi("@BoMonCu", SqlDbType.VarChar, 20, cu.MaBM);
            cmd.ThemChuoi("@TenCu", SqlDbType.NVarChar, 150, cu.TenMH);
            cmd.Parameters.Add("@TinChiCu", SqlDbType.TinyInt).Value = cu.SoTinChi;
            cmd.Parameters.Add("@LTCu", SqlDbType.Int).Value = cu.SoTietLT;
            cmd.Parameters.Add("@THCu", SqlDbType.Int).Value = cu.SoTietTH;
        }
        if (moi != null)
        {
            cmd.ThemChuoi("@MaBM", SqlDbType.VarChar, 20, moi.MaBM);
            cmd.ThemChuoi("@TenMH", SqlDbType.NVarChar, 150, moi.TenMH);
            cmd.Parameters.Add("@SoTinChi", SqlDbType.TinyInt).Value = moi.SoTinChi;
            cmd.Parameters.Add("@SoTietLT", SqlDbType.Int).Value = moi.SoTietLT;
            cmd.Parameters.Add("@SoTietTH", SqlDbType.Int).Value = moi.SoTietTH;
        }
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã môn học đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Môn học đang được lớp học phần tham chiếu.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Bộ môn đã chọn không còn tồn tại. Hãy tải lại danh mục.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
