using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class NguoiDungDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string proc, Phien phien)
    {
        var cmd = new SqlCommand("dbo." + proc, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static Exception DichLoiSql(SqlException ex)
    {
        if (ex.Number is 2601 or 2627) return new InvalidOperationException("Mã người dùng hoặc tên đăng nhập đã tồn tại.", ex);
        return LoiSql.ChuyenDoi(ex);
    }

    private static NguoiDung DocNguoiDung(SqlDataReader doc) => new(
        doc.GetString(0),
        doc.GetString(1),
        doc.GetString(2),
        doc.GetString(3),
        doc.IsDBNull(4) ? null : doc.GetString(4),
        doc.GetString(5),
        doc.GetDateTime(6),
        doc.GetString(7));

    public static async Task<ThongTinDangNhap?> TimDangNhapAsync(string tenDangNhap)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = new SqlCommand("dbo.sp_DangNhap_LayTaiKhoan", conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@TenDangNhap", SqlDbType.VarChar, 50, tenDangNhap);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            if (!await doc.ReadAsync()) return null;
            var phien = new Phien(doc.GetString(0), doc.GetString(1), doc.GetString(3));
            string? maGv = doc.IsDBNull(5) ? null : doc.GetString(5);
            return new ThongTinDangNhap(phien, doc.GetString(2), doc.GetString(4), maGv);
        }
        catch (SqlException ex)
        {
            throw LoiSql.ChuyenDoi(ex, "Không thể kết nối SQL Server để xác thực. Hãy kiểm tra dịch vụ SQL và cấu hình kết nối.");
        }
    }

    public static async Task<List<(string MaND, string TenDangNhap)>> LayDanhSachCanDatLaiAsync(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_LayCanDatLai", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<(string, string)>();
            while (await doc.ReadAsync()) ds.Add((doc.GetString(0), doc.GetString(1)));
            return ds;
        }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task<List<LuaChonGvTaiKhoan>> ChonGiaoVienAsync(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_ChonGiaoVien", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<LuaChonGvTaiKhoan>();
            while (await doc.ReadAsync()) ds.Add(new LuaChonGvTaiKhoan(doc.GetString(0), doc.GetString(1)));
            return ds;
        }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task<TrangNguoiDung> LayTrangAsync(
        Phien phien, string tim, string? locVaiTro, string? locTrangThai, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocVaiTro", SqlDbType.NVarChar, 30, locVaiTro);
        Chuoi(cmd, "@LocTrangThai", SqlDbType.NVarChar, 20, locTrangThai);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var kq = new TrangNguoiDung(new List<NguoiDung>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) kq.DanhSach.Add(DocNguoiDung(doc));
            return kq;
        }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task<NguoiDung?> LayTheoMaAsync(Phien phien, string maCanLay)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_LayTheoMa", phien);
        Chuoi(cmd, "@MaCanLay", SqlDbType.VarChar, 10, maCanLay);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocNguoiDung(doc) : null;
        }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task ThemAsync(
        Phien phien, string maMoi, string tenDangNhap, string vaiTro, string trangThai, string? maGv, string matKhauBam)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_Them", phien);
        Chuoi(cmd, "@MaMoi", SqlDbType.VarChar, 10, maMoi);
        Chuoi(cmd, "@TenDangNhap", SqlDbType.VarChar, 50, tenDangNhap);
        Chuoi(cmd, "@VaiTro", SqlDbType.NVarChar, 30, vaiTro);
        Chuoi(cmd, "@TrangThai", SqlDbType.NVarChar, 20, trangThai);
        Chuoi(cmd, "@MaGV", SqlDbType.VarChar, 10, maGv);
        Chuoi(cmd, "@MatKhauBam", SqlDbType.VarChar, 255, matKhauBam);
        try { await conn.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task SuaAsync(Phien phien, NguoiDung cu, string vaiTro, string? maGv)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_Sua", phien);
        Chuoi(cmd, "@MaSua", SqlDbType.VarChar, 10, cu.MaND);
        Chuoi(cmd, "@VaiTroCu", SqlDbType.NVarChar, 30, cu.VaiTro);
        Chuoi(cmd, "@MaGVCu", SqlDbType.VarChar, 10, cu.MaGV);
        Chuoi(cmd, "@VaiTro", SqlDbType.NVarChar, 30, vaiTro);
        Chuoi(cmd, "@MaGV", SqlDbType.VarChar, 10, maGv);
        try { await conn.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task DoiTrangThaiAsync(Phien phien, NguoiDung cu, string trangThaiMoi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_DoiTrangThai", phien);
        Chuoi(cmd, "@MaSua", SqlDbType.VarChar, 10, cu.MaND);
        Chuoi(cmd, "@TrangThaiCu", SqlDbType.NVarChar, 20, cu.TrangThai);
        Chuoi(cmd, "@TrangThaiMoi", SqlDbType.NVarChar, 20, trangThaiMoi);
        try { await conn.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task DatLaiMatKhauAsync(Phien phien, string maSua, string matKhauBamMoi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_DatLaiMatKhau", phien);
        Chuoi(cmd, "@MaSua", SqlDbType.VarChar, 10, maSua);
        Chuoi(cmd, "@MatKhauBamMoi", SqlDbType.VarChar, 255, matKhauBamMoi);
        try { await conn.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task<string> LayHashCaNhanAsync(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_LayHashCaNhan", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            if (!await doc.ReadAsync()) throw new InvalidOperationException("Không đọc được thông tin mật khẩu hiện tại.");
            return doc.GetString(0);
        }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }

    public static async Task DoiMatKhauAsync(Phien phien, string matKhauBamCu, string matKhauBamMoi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_NguoiDung_DoiMatKhau", phien);
        Chuoi(cmd, "@MatKhauBamCu", SqlDbType.VarChar, 255, matKhauBamCu);
        Chuoi(cmd, "@MatKhauBamMoi", SqlDbType.VarChar, 255, matKhauBamMoi);
        try { await conn.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
        catch (SqlException ex) { throw DichLoiSql(ex); }
    }
}
