using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class GiaoVienDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien) =>
        DuLieu.TaoLenh(conn, "dbo.sp_GiaoVien_" + ten, phien);

    private static GiaoVien Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetDateTime(2), doc.IsDBNull(3) ? null : doc.GetString(3), doc.IsDBNull(4) ? null : doc.GetString(4),
        doc.GetString(5), doc.IsDBNull(6) ? null : doc.GetString(6), doc.GetString(7), doc.GetInt32(8), doc.GetString(9), doc.GetString(10),
        doc.FieldCount > 11 && !doc.IsDBNull(11) ? doc.GetString(11) : "Chưa cấp TK");

    public static async Task<TrangGiaoVien> LayTrang(Phien phien, string tim, string? locBoMon, string? trangThai, long trang, int co, string? locVaiTro = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        cmd.ThemChuoi("@TuTim", SqlDbType.NVarChar, 100, tim);
        cmd.ThemChuoi("@LocBoMon", SqlDbType.VarChar, 20, locBoMon);
        cmd.ThemChuoi("@LocTrangThai", SqlDbType.NVarChar, 20, trangThai);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        cmd.ThemChuoi("@LocVaiTro", SqlDbType.NVarChar, 30, locVaiTro);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangGiaoVien(new List<GiaoVien>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemThongTin(SqlCommand cmd, GiaoVien gv, string duoi)
    {
        cmd.ThemChuoi("@HoTen" + duoi, SqlDbType.NVarChar, 100, gv.HoTen);
        cmd.Parameters.Add("@NgaySinh" + duoi, SqlDbType.Date).Value = gv.NgaySinh;
        cmd.ThemChuoi("@GioiTinh" + duoi, SqlDbType.NVarChar, 3, gv.GioiTinh);
        cmd.ThemChuoi("@HocVi" + duoi, SqlDbType.NVarChar, 30, gv.HocVi);
        cmd.ThemChuoi("@Email" + duoi, SqlDbType.VarChar, 100, gv.Email);
        cmd.ThemChuoi("@SDT" + duoi, SqlDbType.VarChar, 15, gv.SDT);
        cmd.ThemChuoi("@TrangThai" + duoi, SqlDbType.NVarChar, 20, gv.TrangThai);
        cmd.Parameters.Add("@DinhMucTiet" + duoi, SqlDbType.Int).Value = gv.DinhMucTiet;
        cmd.ThemChuoi("@MaBM" + duoi, SqlDbType.VarChar, 20, gv.MaBM);
    }

    public static async Task Ghi(Phien phien, GiaoVien? cu, GiaoVien? moi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        cmd.ThemChuoi("@MaGV", SqlDbType.VarChar, 10, (cu ?? moi!).MaGV);
        if (cu != null) ThemThongTin(cmd, cu, "Cu");
        if (moi != null) ThemThongTin(cmd, moi, "");
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã giáo viên hoặc email đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Giáo viên đang có tài khoản hoặc phân công giảng dạy nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Dữ liệu không đáp ứng ràng buộc của SQL Server. Hãy kiểm tra lại thông tin và bộ môn.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Dữ liệu đã thay đổi. Hãy hủy chỉnh sửa rồi tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
