using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class KhoaDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien) =>
        DuLieu.TaoLenh(conn, "dbo.sp_Khoa_" + ten, phien);

    private static Khoa Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.IsDBNull(2) ? null : doc.GetString(2), doc.IsDBNull(3) ? null : doc.GetString(3),
        doc.FieldCount > 4 && !doc.IsDBNull(4) ? doc.GetString(4) : "Chưa bổ nhiệm");

    public static async Task<TrangKhoa> LayTrang(Phien phien, string tim, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        cmd.ThemChuoi("@TuKhoa", SqlDbType.NVarChar, 100, tim);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangKhoa(new List<Khoa>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task Ghi(Phien phien, Khoa? cu, Khoa? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        cmd.ThemChuoi("@MaKhoa", SqlDbType.VarChar, 10, (cu ?? moi!).MaKhoa);
        if (cu != null)
        {
            cmd.ThemChuoi("@TenCu", SqlDbType.NVarChar, 100, cu.TenKhoa);
            cmd.ThemChuoi("@DienThoaiCu", SqlDbType.VarChar, 15, cu.DienThoai);
            cmd.ThemChuoi("@EmailCu", SqlDbType.VarChar, 100, cu.Email);
        }
        if (moi != null)
        {
            cmd.ThemChuoi("@TenKhoa", SqlDbType.NVarChar, 100, moi.TenKhoa);
            cmd.ThemChuoi("@DienThoai", SqlDbType.VarChar, 15, moi.DienThoai);
            cmd.ThemChuoi("@Email", SqlDbType.VarChar, 100, moi.Email);
        }
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã khoa hoặc tên khoa đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Khoa đang được bộ môn tham chiếu nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
