using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class LopHocPhanDAL
{
    private static SqlCommand Lenh(SqlConnection conn, string ten, Phien phien)
    {
        var cmd = new SqlCommand("dbo.sp_LopHocPhan_" + ten, conn) { CommandType = CommandType.StoredProcedure };
        Chuoi(cmd, "@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    private static void Chuoi(SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    private static LopHocPhan Doc(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetInt32(2), doc.GetString(3), doc.GetString(4), doc.GetString(5),
        doc.GetString(6), doc.GetString(7), doc.GetInt32(8), doc.GetInt32(9),
        doc.GetString(10), doc.GetString(11), doc.GetString(12), doc.GetString(13));

    private static LopChuyenNganh DocLopCn(SqlDataReader doc) => new(doc.GetString(0), doc.GetString(1),
        doc.GetString(2), doc.GetInt32(3), doc.GetString(4), doc.GetString(5));

    public static async Task<TrangLopHocPhan> LayTrang(
        Phien phien, string tim, string? locHk, string? locMh, string? locTrangThai, long trang, int co, string? locBm = null)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTrang", phien);
        Chuoi(cmd, "@TuTim", SqlDbType.NVarChar, 100, tim);
        Chuoi(cmd, "@LocHK", SqlDbType.VarChar, 10, locHk);
        Chuoi(cmd, "@LocMH", SqlDbType.VarChar, 10, locMh);
        Chuoi(cmd, "@LocTrangThai", SqlDbType.NVarChar, 40, locTrangThai);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        Chuoi(cmd, "@LocBM", SqlDbType.VarChar, 20, locBm);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            await doc.ReadAsync();
            var ketQua = new TrangLopHocPhan(new List<LopHocPhan>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) ketQua.DanhSach.Add(Doc(doc));
            return ketQua;
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<ChiTietLopHocPhan?> LayTheoMa(Phien phien, string maLhp)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "LayTheoMa", phien);
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, maLhp);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            if (!await doc.ReadAsync()) return null;
            var lop = Doc(doc);
            var daGhep = new List<LopChuyenNganh>();
            await doc.NextResultAsync();
            while (await doc.ReadAsync()) daGhep.Add(DocLopCn(doc));
            return new ChiTietLopHocPhan(lop, daGhep);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    public static async Task<DuLieuLopHocPhan> ChonDuLieu(Phien phien)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, "ChonDuLieu", phien);
        try
        {
            await conn.OpenAsync();
            using var doc = await cmd.ExecuteReaderAsync();
            var monHoc = new List<LuaChonMonHoc>();
            while (await doc.ReadAsync())
                monHoc.Add(new LuaChonMonHoc(doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3), doc.GetString(4)));
            await doc.NextResultAsync();
            var hocKy = new List<LuaChonHocKy>();
            while (await doc.ReadAsync()) hocKy.Add(new LuaChonHocKy(doc.GetString(0), doc.GetString(1)));
            await doc.NextResultAsync();
            var lopCn = new List<LopChuyenNganh>();
            while (await doc.ReadAsync()) lopCn.Add(DocLopCn(doc));
            var boMon = new List<LuaChonBoMonLhp>();
            if (await doc.NextResultAsync())
            {
                while (await doc.ReadAsync())
                    boMon.Add(new LuaChonBoMonLhp(doc.GetString(0), doc.GetString(1), doc.GetString(2)));
            }
            return new DuLieuLopHocPhan(monHoc, hocKy, lopCn, boMon);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    private static void ThemThongTin(SqlCommand cmd, LopHocPhan hp, List<string> maLcn, string duoi)
    {
        Chuoi(cmd, "@TenLop" + duoi, SqlDbType.NVarChar, 200, hp.TenLop);
        cmd.Parameters.Add("@SiSoToiDa" + duoi, SqlDbType.Int).Value = hp.SiSoToiDa;
        Chuoi(cmd, "@TrangThai" + duoi, SqlDbType.NVarChar, 40, hp.TrangThai);
        Chuoi(cmd, "@MaMH" + duoi, SqlDbType.VarChar, 10, hp.MaMH);
        Chuoi(cmd, "@MaHK" + duoi, SqlDbType.VarChar, 10, hp.MaHK);
        cmd.Parameters.Add("@MaLcn" + duoi + "Json", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(maLcn);
    }

    public static async Task Ghi(Phien phien, ChiTietLopHocPhan? cu, LopHocPhan? moi, List<string>? maLcnMoi)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = Lenh(conn, cu == null ? "Them" : moi == null ? "Xoa" : "Sua", phien);
        Chuoi(cmd, "@MaLHP", SqlDbType.VarChar, 15, (cu?.Lop ?? moi!).MaLHP);
        if (cu != null)
        {
            var maCu = new List<string>(cu.DaGhep.Count);
            foreach (var item in cu.DaGhep) maCu.Add(item.MaLCN);
            ThemThongTin(cmd, cu.Lop, maCu, "Cu");
        }
        if (moi != null) ThemThongTin(cmd, moi, maLcnMoi ?? [], "");
        try
        {
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Mã lớp học phần đã tồn tại.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547 && moi == null)
        {
            throw new InvalidOperationException("Lớp học phần đã có phân công hoặc lịch giảng dạy nên chưa thể xóa.", ex);
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            throw new InvalidOperationException("Môn học, học kỳ, lớp chuyên ngành hoặc sĩ số tối đa không hợp lệ.", ex);
        }
        catch (SqlException ex) when (ex.Number is 51004 or 51005 or 51006)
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
