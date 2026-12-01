using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class LichDAL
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

    private static LichGiangDay DocLich(SqlDataReader doc) => new(
        doc.GetInt32(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
        doc.GetString(4), doc.GetString(5), doc.GetString(6), doc.GetString(7),
        doc.GetInt32(8), doc.GetDateTime(9), doc.GetByte(10), doc.GetByte(11),
        doc.GetInt32(12), doc.GetInt32(13), doc.GetString(14), doc.GetInt32(15), doc.GetString(16),
        doc.IsDBNull(17) ? null : doc.GetInt32(17));

    public static async Task<DuLieuLich> ChonDuLieu(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_Lich_ChonDuLieu", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var hk = new List<LuaChonHocKyLich>();
            while (await doc.ReadAsync()) hk.Add(new LuaChonHocKyLich(doc.GetString(0), doc.GetString(1), doc.GetDateTime(2), doc.GetDateTime(3)));
            await doc.NextResultAsync();
            var lhp = new List<LuaChonLopLich>();
            while (await doc.ReadAsync())
                lhp.Add(new LuaChonLopLich(doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
                    doc.GetString(4), doc.GetDateTime(5), doc.GetDateTime(6), doc.GetString(7), doc.GetInt32(8), doc.GetString(9)));
            await doc.NextResultAsync();
            var phong = new List<LuaChonPhongLich>();
            while (await doc.ReadAsync()) phong.Add(new LuaChonPhongLich(doc.GetString(0), doc.GetString(1), doc.GetInt32(2), doc.GetString(3)));
            await doc.NextResultAsync();
            var gv = new List<LuaChonGvLich>();
            while (await doc.ReadAsync()) gv.Add(new LuaChonGvLich(doc.GetInt32(0), doc.GetString(1), doc.GetString(2), doc.GetString(3)));
            return new DuLieuLich(hk, lhp, phong, gv);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<TrangLichGiangDay> LayTrang(
        Phien phien, string tim, string? locHk, string? locPhong, string? locTrangThai,
        DateTime? tuNgay, DateTime? denNgay, long trang, int co)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_Lich_LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocHK", SqlDbType.VarChar, 10, locHk);
        Chuoi(cmd, "@LocPhong", SqlDbType.VarChar, 10, locPhong);
        Chuoi(cmd, "@LocTrangThai", SqlDbType.NVarChar, 50, locTrangThai);
        cmd.Parameters.Add("@TuNgay", SqlDbType.Date).Value = (object?)tuNgay?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@DenNgay", SqlDbType.Date).Value = (object?)denNgay?.Date ?? DBNull.Value;
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangLichGiangDay(new List<LichGiangDay>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(DocLich(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<LichGiangDay?> LayTheoMa(Phien phien, int maLich)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_Lich_LayTheoMa", phien);
        cmd.Parameters.Add("@MaLich", SqlDbType.Int).Value = maLich;
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            return await doc.ReadAsync() ? DocLich(doc) : null;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemDuLieuMoi(
        SqlCommand cmd, string maLhp, string maPhong, DateTime ngayHoc, byte tu, byte den, string trangThai, string? maGvKiemTra, int? maPc)
    {
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, maLhp);
        Chuoi(cmd, "@MaPhong", SqlDbType.VarChar, 10, maPhong);
        cmd.Parameters.Add("@NgayHoc", SqlDbType.Date).Value = ngayHoc.Date;
        cmd.Parameters.Add("@TietBatDau", SqlDbType.TinyInt).Value = tu;
        cmd.Parameters.Add("@TietKetThuc", SqlDbType.TinyInt).Value = den;
        Chuoi(cmd, "@TrangThai", SqlDbType.NVarChar, 50, trangThai);
        Chuoi(cmd, "@MaGVKiemTra", SqlDbType.VarChar, 10, maGvKiemTra);
        cmd.Parameters.Add("@MaPC", SqlDbType.Int).Value = (object?)maPc ?? DBNull.Value;
    }

    private static void ThemDuLieuCu(SqlCommand cmd, LichGiangDay cu, bool gomMaPcCu = false)
    {
        cmd.Parameters.Add("@MaLich", SqlDbType.Int).Value = cu.MaLich;
        Chuoi(cmd, "@MaLHPCu", SqlDbType.VarChar, 15, cu.MaLHP);
        Chuoi(cmd, "@MaPhongCu", SqlDbType.VarChar, 10, cu.MaPhong);
        cmd.Parameters.Add("@NgayCu", SqlDbType.Date).Value = cu.NgayHoc.Date;
        cmd.Parameters.Add("@TietBatDauCu", SqlDbType.TinyInt).Value = cu.TietBatDau;
        cmd.Parameters.Add("@TietKetThucCu", SqlDbType.TinyInt).Value = cu.TietKetThuc;
        Chuoi(cmd, "@TrangThaiCu", SqlDbType.NVarChar, 50, cu.TrangThai);
        if (gomMaPcCu) cmd.Parameters.Add("@MaPCCu", SqlDbType.Int).Value = (object?)cu.MaPC ?? DBNull.Value;
    }

    private static async Task<int> ThucThiGhi(SqlConnection conn, SqlCommand cmd)
    {
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            return doc.GetInt32(0);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Phòng đã có bản ghi lịch (kể cả trạng thái Nghỉ) ở cùng ngày và tiết bắt đầu.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Lớp học phần, phòng học hoặc khoảng tiết (1-12) không hợp lệ.", ex);
        }
        catch (SqlException ex) when (ex.Number == 51003)
        {
            throw new InvalidOperationException("Buổi học đã thay đổi hoặc đã được hủy trước đó. Hãy tải lại.", ex);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<int> Them(
        Phien phien, string maLhp, string maPhong, DateTime ngayHoc, byte tu, byte den, string trangThai, string? maGvKiemTra, int? maPc = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_ThemLichGiangDay", phien);
        ThemDuLieuMoi(cmd, maLhp, maPhong, ngayHoc, tu, den, trangThai, maGvKiemTra, maPc);
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<int> Sua(
        Phien phien, LichGiangDay cu, string maLhp, string maPhong, DateTime ngayHoc, byte tu, byte den, string trangThai, string? maGvKiemTra, int? maPc = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_Lich_Sua", phien);
        ThemDuLieuMoi(cmd, maLhp, maPhong, ngayHoc, tu, den, trangThai, maGvKiemTra, maPc);
        ThemDuLieuCu(cmd, cu, gomMaPcCu: true);
        return await ThucThiGhi(conn, cmd);
    }

    public static async Task<int> Huy(Phien phien, LichGiangDay cu)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_Lich_Huy", phien);
        ThemDuLieuCu(cmd, cu);
        return await ThucThiGhi(conn, cmd);
    }

    private static async Task<List<LuaChonTkb>> DocLuaChonTkb(SqlDataReader doc, CancellationToken huy, bool coKhoaHoc = false)
    {
        var ds = new List<LuaChonTkb>();
        while (await doc.ReadAsync(huy))
            ds.Add(new LuaChonTkb(doc.GetString(0), doc.GetString(1), coKhoaHoc ? doc.GetString(2) : null));
        return ds;
    }

    public static async Task<DuLieuThoiKhoaBieu> ChonDuLieuThoiKhoaBieu(Phien phien, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_ThoiKhoaBieu_ChonDuLieu", phien);
        try
        {
            await conn.OpenAsync(huy);
            using var doc = await cmd.ExecuteReaderAsync(huy);
            await doc.ReadAsync(huy);
            string? maGv = doc.IsDBNull(0) ? null : doc.GetString(0);
            await doc.NextResultAsync(huy);
            var hk = new List<LuaChonHocKyLich>();
            while (await doc.ReadAsync(huy)) hk.Add(new LuaChonHocKyLich(doc.GetString(0), doc.GetString(1), doc.GetDateTime(2), doc.GetDateTime(3)));
            await doc.NextResultAsync(huy);
            var gv = await DocLuaChonTkb(doc, huy);
            await doc.NextResultAsync(huy);
            var phong = await DocLuaChonTkb(doc, huy);
            await doc.NextResultAsync(huy);
            var lhp = await DocLuaChonTkb(doc, huy);
            await doc.NextResultAsync(huy);
            var lcn = await DocLuaChonTkb(doc, huy, coKhoaHoc: true);
            await doc.NextResultAsync(huy);
            var khoaHoc = await DocLuaChonTkb(doc, huy);
            return new DuLieuThoiKhoaBieu(maGv, hk, gv, phong, lhp, lcn, khoaHoc);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<List<BuoiThoiKhoaBieu>> LayThoiKhoaBieuTuan(
        Phien phien, DateTime dauTuan, string? locHk, string? locGv, string? locPhong, string? locLhp, string? locLcn, string? locKhoaHoc, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "sp_ThoiKhoaBieu_LayTuan", phien);
        cmd.Parameters.Add("@DauTuan", SqlDbType.Date).Value = dauTuan.Date;
        Chuoi(cmd, "@LocHK", SqlDbType.VarChar, 10, locHk);
        Chuoi(cmd, "@LocGV", SqlDbType.VarChar, 10, locGv);
        Chuoi(cmd, "@LocPhong", SqlDbType.VarChar, 10, locPhong);
        Chuoi(cmd, "@LocLHP", SqlDbType.VarChar, 15, locLhp);
        Chuoi(cmd, "@LocLCN", SqlDbType.VarChar, 15, locLcn);
        Chuoi(cmd, "@LocKhoaHoc", SqlDbType.VarChar, 10, locKhoaHoc);
        try
        {
            await conn.OpenAsync(huy);
            using var doc = await cmd.ExecuteReaderAsync(huy);
            var ds = new List<BuoiThoiKhoaBieu>();
            while (await doc.ReadAsync(huy))
                ds.Add(new BuoiThoiKhoaBieu(doc.GetInt32(0), doc.GetDateTime(1), doc.GetByte(2), doc.GetByte(3),
                    doc.GetInt32(4), doc.GetInt32(5), doc.GetString(6), doc.GetString(7), doc.GetString(8),
                    doc.GetString(9), doc.GetString(10), doc.GetString(11), doc.GetString(12), doc.GetString(13), doc.GetString(14)));
            return ds;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }
}
