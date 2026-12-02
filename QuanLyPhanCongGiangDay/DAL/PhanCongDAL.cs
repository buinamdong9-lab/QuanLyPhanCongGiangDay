using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class PhanCongDAL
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

    private static LopPhanCong DocLop(SqlDataReader doc) => new(
        doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
        doc.GetString(4), doc.GetString(5), doc.GetString(6), doc.GetString(7),
        doc.GetString(8), doc.GetString(9), doc.GetInt32(10), doc.GetInt32(11),
        doc.GetInt32(12), doc.GetInt32(13), doc.GetInt32(14), doc.GetString(15));

    private static GiaoVienPhanCong DocGiaoVien(SqlDataReader doc) => new(
        doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
        doc.GetString(4), doc.GetString(5), doc.GetInt32(6), doc.GetInt32(7),
        doc.FieldCount > 8 && !doc.IsDBNull(8) ? doc.GetString(8) : "Giảng viên");

    private static PhanCong DocPhanCong(SqlDataReader doc) => new(
        doc.GetInt32(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
        doc.GetString(4), doc.GetString(5), doc.GetString(6), doc.GetInt32(7),
        doc.GetDateTime(8), doc.GetString(9), doc.GetString(10),
        doc.FieldCount > 11 ? doc.GetString(11) : "",
        doc.FieldCount > 12 ? doc.GetString(12) : "",
        doc.FieldCount > 13 && !doc.IsDBNull(13) ? doc.GetDateTime(13) : null,
        doc.FieldCount > 14 ? doc.GetString(14) : "");

    private static KetQuaPhanCong DocKetQua(SqlDataReader doc) => new(
        doc.GetInt32(0), doc.GetInt32(1), doc.GetInt32(2), doc.GetInt32(3));

    public static async Task<DuLieuPhanCong> ChonDuLieu(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_ChonDuLieu", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var hk = new List<LuaChonHocKy>();
            while (await doc.ReadAsync()) hk.Add(new LuaChonHocKy(doc.GetString(0), doc.GetString(1)));
            await doc.NextResultAsync();
            var khoa = new List<LuaChonKhoaPc>();
            while (await doc.ReadAsync()) khoa.Add(new LuaChonKhoaPc(doc.GetString(0), doc.GetString(1)));
            await doc.NextResultAsync();
            var bm = new List<LuaChonBoMonPc>();
            while (await doc.ReadAsync()) bm.Add(new LuaChonBoMonPc(doc.GetString(0), doc.GetString(1), doc.GetString(2)));
            return new DuLieuPhanCong(hk, khoa, bm);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<TrangLopPhanCong> LayTrang(
        Phien phien, string tim, string? locHk, string? locKhoa, string? locBm, string? locTrangThai, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocHK", SqlDbType.VarChar, 10, locHk);
        Chuoi(cmd, "@LocKhoa", SqlDbType.VarChar, 10, locKhoa);
        Chuoi(cmd, "@LocBM", SqlDbType.VarChar, 20, locBm);
        Chuoi(cmd, "@LocTrangThai", SqlDbType.NVarChar, 30, locTrangThai);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangLopPhanCong(new List<LopPhanCong>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(DocLop(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<TrangGiaoVienPhanCong> LayGiaoVien(
        Phien phien, string tim, string? locKhoa, string? locBm, string? locHk, string? maBmUuTien, bool chiDangDay, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_LayGiaoVien", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocKhoa", SqlDbType.VarChar, 10, locKhoa);
        Chuoi(cmd, "@LocBM", SqlDbType.VarChar, 20, locBm);
        Chuoi(cmd, "@LocHK", SqlDbType.VarChar, 10, locHk);
        Chuoi(cmd, "@MaBMUuTien", SqlDbType.VarChar, 20, maBmUuTien);
        cmd.Parameters.Add("@ChiDangDay", SqlDbType.Bit).Value = chiDangDay;
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangGiaoVienPhanCong(new List<GiaoVienPhanCong>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(DocGiaoVien(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<ChiTietPhanCongLop?> LayTheoLop(Phien phien, string maLhp)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_LayTheoLop", phien);
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, maLhp);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            if (!await doc.ReadAsync()) return null;
            var lop = DocLop(doc);
            var ds = new List<PhanCong>();
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ds.Add(DocPhanCong(doc));
            return new ChiTietPhanCongLop(lop, ds);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemThongTinCu(SqlCommand cmd, PhanCong cu)
    {
        cmd.Parameters.Add("@MaPC", SqlDbType.Int).Value = cu.MaPC;
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, cu.MaLHP);
        Chuoi(cmd, "@MaGVCu", SqlDbType.VarChar, 10, cu.MaGV);
        Chuoi(cmd, "@VaiTroCu", SqlDbType.NVarChar, 20, cu.VaiTro);
        cmd.Parameters.Add("@SoTietCu", SqlDbType.Int).Value = cu.SoTietPhanCong;
        cmd.Parameters.Add("@NgayCu", SqlDbType.Date).Value = cu.NgayPhanCong.Date;
        Chuoi(cmd, "@TrangThaiCu", SqlDbType.NVarChar, 20, cu.TrangThai);
    }

    private static async Task<KetQuaPhanCong> ThucThiGhi(SqlConnection conn, SqlCommand cmd)
    {
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            return DocKetQua(doc);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Lớp học phần, giáo viên, vai trò hoặc số tiết không hợp lệ.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Phân công đã thay đổi hoặc đã bị hủy. Hãy làm mới danh sách.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<KetQuaPhanCong> Them(
        Phien phien, string maLhp, string maGv, string vaiTro, int soTiet, DateTime ngay)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCongGiangDay", phien);
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, maLhp);
        Chuoi(cmd, "@MaGV", SqlDbType.VarChar, 10, maGv);
        Chuoi(cmd, "@VaiTro", SqlDbType.NVarChar, 20, vaiTro);
        cmd.Parameters.Add("@SoTietPhanCong", SqlDbType.Int).Value = soTiet;
        cmd.Parameters.Add("@NgayPhanCong", SqlDbType.Date).Value = ngay.Date;
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<KetQuaPhanCong> CapNhat(
        Phien phien, PhanCong cu, string maGv, string vaiTro, int soTiet, DateTime ngay)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_CapNhatPhanCong", phien);
        ThemThongTinCu(cmd, cu);
        Chuoi(cmd, "@MaGV", SqlDbType.VarChar, 10, maGv);
        Chuoi(cmd, "@VaiTro", SqlDbType.NVarChar, 20, vaiTro);
        cmd.Parameters.Add("@SoTietPhanCong", SqlDbType.Int).Value = soTiet;
        cmd.Parameters.Add("@NgayPhanCong", SqlDbType.Date).Value = ngay.Date;
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<KetQuaPhanCong> Huy(Phien phien, PhanCong cu)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_Huy", phien);
        ThemThongTinCu(cmd, cu);
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<KetQuaPhanCong> Duyet(Phien phien, PhanCong cu)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_Duyet", phien);
        ThemThongTinCu(cmd, cu);
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<KetQuaPhanCong> TuChoi(Phien phien, PhanCong cu, string? lyDoTuChoi = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_PhanCong_TuChoi", phien);
        ThemThongTinCu(cmd, cu);
        Chuoi(cmd, "@LyDoTuChoi", SqlDbType.NVarChar, 300, lyDoTuChoi);
        return await ThucThiGhi(conn, cmd);
    }
}
