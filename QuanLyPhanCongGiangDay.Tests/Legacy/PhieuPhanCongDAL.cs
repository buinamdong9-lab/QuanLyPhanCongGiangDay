using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class PhieuPhanCongDAL
{
    public static async Task<DuLieuPhieuPhanCong> ChonDuLieuAsync(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_ChonDuLieu", phien);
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

            await doc.NextResultAsync();
            var mh = new List<MonHocPhieuItem>();
            while (await doc.ReadAsync())
                mh.Add(new MonHocPhieuItem(doc.GetString(0), doc.GetString(1), doc.GetInt32(2), doc.GetInt32(3), doc.GetInt32(4), doc.GetInt32(5), doc.GetString(6)));

            await doc.NextResultAsync();
            var gv = new List<GiaoVienPhieuItem>();
            while (await doc.ReadAsync())
                gv.Add(new GiaoVienPhieuItem(doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3), doc.GetString(4)));

            return new DuLieuPhieuPhanCong(hk, khoa, bm, mh, gv);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<PhieuPhanCong>> LayDanhSachAsync(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locTrangThai)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_LayDanhSach", phien);
        cmd.ThemChuoi("@LocHK", SqlDbType.VarChar, 10, locHk);
        cmd.ThemChuoi("@LocKhoa", SqlDbType.VarChar, 10, locKhoa);
        cmd.ThemChuoi("@LocBM", SqlDbType.VarChar, 20, locBm);
        cmd.ThemChuoi("@LocTrangThai", SqlDbType.NVarChar, 30, locTrangThai);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<PhieuPhanCong>();
            while (await doc.ReadAsync())
            {
                ds.Add(new PhieuPhanCong(
                    doc.GetInt32(0),
                    doc.GetString(1),
                    doc.GetString(2),
                    doc.GetString(3),
                    doc.GetString(4),
                    doc.GetString(5),
                    doc.GetString(6),
                    doc.GetString(7),
                    doc.IsDBNull(8) ? null : doc.GetDateTime(8),
                    doc.GetString(9),
                    doc.GetDateTime(10),
                    doc.GetInt32(11),
                    doc.GetInt32(12),
                    doc.GetInt32(13),
                    doc.GetInt32(14)));
            }
            return ds;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<ChiTietPhieuPc>> LayChiTietAsync(
        Phien phien, int? maPhieu, string? maHk = null, string? maKhoa = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_LayChiTiet", phien);
        cmd.Parameters.Add("@MaPhieu", SqlDbType.Int).Value = (object?)maPhieu ?? DBNull.Value;
        cmd.ThemChuoi("@MaHK", SqlDbType.VarChar, 10, maHk);
        cmd.ThemChuoi("@MaKhoa", SqlDbType.VarChar, 10, maKhoa);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var ds = new List<ChiTietPhieuPc>();
            while (await doc.ReadAsync())
            {
                ds.Add(new ChiTietPhieuPc(
                    doc.GetInt32(0),
                    doc.GetInt32(1),
                    doc.GetString(2),
                    doc.GetString(3),
                    doc.GetString(4),
                    doc.GetString(5),
                    doc.GetInt32(6),
                    doc.GetInt32(7),
                    doc.GetInt32(8),
                    doc.GetInt32(9),
                    doc.GetString(10),
                    doc.GetString(11),
                    doc.GetString(12),
                    doc.GetString(13),
                    doc.GetInt32(14),
                    doc.GetString(15)));
            }
            return ds;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<int> TaoVaGuiBoMonAsync(
        Phien phien, string maHk, string maBm, DateTime? hanNop, string? ghiChuKhoa, List<MonGiaoKhoa> dsMon)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_TaoVaGuiBoMon", phien);
        cmd.ThemChuoi("@MaHK", SqlDbType.VarChar, 10, maHk);
        cmd.ThemChuoi("@MaBM", SqlDbType.VarChar, 20, maBm);
        cmd.Parameters.Add("@HanNop", SqlDbType.Date).Value = hanNop.HasValue ? hanNop.Value.Date : DBNull.Value;
        cmd.ThemChuoi("@GhiChuKhoa", SqlDbType.NVarChar, 300, ghiChuKhoa);
        cmd.Parameters.Add("@DsMonJson", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(dsMon);
        try
        {
            await conn.OpenAsync();
            object? val = await cmd.ExecuteScalarAsync();
            return val is int id ? id : Convert.ToInt32(val);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<KetQuaPhanCongMon> BoMonPhanCongAsync(
        Phien phien, int maPhieu, int? maCt, string? maMh, int? soTietMon,
        string? maGv, string? vaiTro, int? soTietPc, string? ghiChu, string hanhDong)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_BoMonPhanCong", phien);
        cmd.Parameters.Add("@MaPhieu", SqlDbType.Int).Value = maPhieu;
        cmd.Parameters.Add("@MaCT", SqlDbType.Int).Value = (object?)maCt ?? DBNull.Value;
        cmd.ThemChuoi("@MaMH", SqlDbType.VarChar, 10, maMh);
        cmd.Parameters.Add("@SoTietMon", SqlDbType.Int).Value = (object?)soTietMon ?? DBNull.Value;
        cmd.ThemChuoi("@MaGV", SqlDbType.VarChar, 10, maGv);
        cmd.ThemChuoi("@VaiTro", SqlDbType.NVarChar, 20, vaiTro);
        cmd.Parameters.Add("@SoTietPhanCong", SqlDbType.Int).Value = (object?)soTietPc ?? DBNull.Value;
        cmd.ThemChuoi("@GhiChu", SqlDbType.NVarChar, 200, ghiChu);
        cmd.ThemChuoi("@HanhDong", SqlDbType.VarChar, 20, hanhDong);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            if (!await doc.ReadAsync()) return new KetQuaPhanCongMon(0, 0, 0);
            return new KetQuaPhanCongMon(doc.GetInt32(0), doc.GetInt32(1), doc.GetInt32(2));
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task BoMonNopKhoaAsync(Phien phien, int maPhieu, string? ghiChuBoMon)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_BoMonNopKhoa", phien);
        cmd.Parameters.Add("@MaPhieu", SqlDbType.Int).Value = maPhieu;
        cmd.ThemChuoi("@GhiChuBoMon", SqlDbType.NVarChar, 300, ghiChuBoMon);
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<int> KhoaXuLyAsync(
        Phien phien, int? maPhieu, string? maHk, string? maKhoa, string hanhDong, string? noiDung)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_KhoaXuLy", phien);
        cmd.Parameters.Add("@MaPhieu", SqlDbType.Int).Value = (object?)maPhieu ?? DBNull.Value;
        cmd.ThemChuoi("@MaHK", SqlDbType.VarChar, 10, maHk);
        cmd.ThemChuoi("@MaKhoa", SqlDbType.VarChar, 10, maKhoa);
        cmd.ThemChuoi("@HanhDong", SqlDbType.VarChar, 20, hanhDong);
        cmd.ThemChuoi("@NoiDung", SqlDbType.NVarChar, 300, noiDung);
        try
        {
            await conn.OpenAsync();
            object? val = await cmd.ExecuteScalarAsync();
            return val is int n ? n : Convert.ToInt32(val);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task SuaNoiDungKhoaAsync(
        Phien phien, int maPhieu, DateTime? hanNop, string? ghiChuKhoa, List<MonGiaoKhoa>? dsMon, string hanhDong)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_PhieuPhanCong_SuaNoiDungKhoa", phien);
        cmd.Parameters.Add("@MaPhieu", SqlDbType.Int).Value = maPhieu;
        cmd.Parameters.Add("@HanNop", SqlDbType.Date).Value = hanNop.HasValue ? hanNop.Value.Date : DBNull.Value;
        cmd.ThemChuoi("@GhiChuKhoa", SqlDbType.NVarChar, 300, ghiChuKhoa);
        cmd.Parameters.Add("@DsMonJson", SqlDbType.NVarChar, -1).Value = dsMon != null ? JsonSerializer.Serialize(dsMon) : DBNull.Value;
        cmd.ThemChuoi("@HanhDong", SqlDbType.VarChar, 20, hanhDong);
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
