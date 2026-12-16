using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class ThongKeDAL
{
    private static async Task<T> DocSqlAsync<T>(
        SqlConnection conn, SqlCommand cmd, Func<SqlDataReader, CancellationToken, Task<T>> docDuLieu, CancellationToken huy)
    {
        try
        {
            await conn.OpenAsync(huy);
            using var doc = await cmd.ExecuteReaderAsync(huy);
            return await docDuLieu(doc, huy);
        }
        catch (SqlException ex) { throw LoiSql.ChuyenDoi(ex); }
    }

    internal static async Task<DoiChieuDinhMuc?> LayDoiChieuDinhMuc(Phien phien, string gv, string hk, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_ThongKe_DoiChieuDinhMucGV", phien);
        cmd.ThemChuoi("@MaGV", SqlDbType.VarChar, 10, gv);
        cmd.ThemChuoi("@MaHK", SqlDbType.VarChar, 10, hk);
        return await DocSqlAsync(conn, cmd, async (r, ct) => !await r.ReadAsync(ct) ? null
            : new DoiChieuDinhMuc(r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3),
                r.GetInt32(4), r.GetInt32(5), r.GetInt32(6), r.GetInt32(7), r.GetInt32(8)), huy);
    }

    internal static async Task<List<TongHopHocKy>> LayTongHopHocKy(Phien phien, string? maHK, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_BaoCao_TongHopHocKy", phien);
        cmd.ThemChuoi("@MaHK", SqlDbType.VarChar, 10, maHK);
        return await DocSqlAsync(conn, cmd, async (doc, ct) =>
        {
            var danhSach = new List<TongHopHocKy>();
            while (await doc.ReadAsync(ct))
                danhSach.Add(new TongHopHocKy(doc.GetString(0), doc.GetString(1), doc.GetString(2),
                    doc.GetInt64(3), doc.GetInt64(4), doc.GetInt32(5), doc.GetInt64(6), doc.GetInt64(7), doc.GetInt64(8)));
            return danhSach;
        }, huy);
    }

    private static void ThemBoLoc(SqlCommand cmd, string? locHk, string? locKhoa, string? locBm, string? locGv)
    {
        cmd.ThemChuoi("@LocHK", SqlDbType.VarChar, 10, locHk);
        cmd.ThemChuoi("@LocKhoa", SqlDbType.VarChar, 10, locKhoa);
        cmd.ThemChuoi("@LocBM", SqlDbType.VarChar, 20, locBm);
        cmd.ThemChuoi("@LocGV", SqlDbType.VarChar, 10, locGv);
    }

    public static async Task<DuLieuDashboard> LayDashboard(
        Phien phien, string? locHk, CancellationToken huy = default)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_Dashboard_TongQuan", phien);
        cmd.ThemChuoi("@LocHK", SqlDbType.VarChar, 10, locHk);
        return await DocSqlAsync(conn, cmd, async (doc, ct) =>
        {
            var kpi = await doc.ReadAsync(ct)
                ? new DashboardKpi(
                    doc.GetInt32(0), doc.GetInt32(1), doc.GetInt32(2), doc.GetInt32(3),
                    doc.GetInt32(4), doc.GetInt32(5), doc.GetInt32(6), doc.GetInt32(7),
                    doc.GetInt32(8), doc.GetInt32(9), doc.GetInt32(10))
                : new DashboardKpi(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            await doc.NextResultAsync(ct);
            var boMon = new List<TienDoBoMon>();
            while (await doc.ReadAsync(ct))
            {
                boMon.Add(new TienDoBoMon(
                    doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetInt32(3),
                    doc.GetInt32(4), doc.GetInt32(5), doc.GetInt32(6), doc.GetInt32(7),
                    doc.GetInt32(8), doc.GetInt32(9), doc.GetInt32(10), doc.GetDecimal(11)));
            }
            await doc.NextResultAsync(ct);
            var canhBao = new List<LopCanhBao>();
            while (await doc.ReadAsync(ct))
            {
                canhBao.Add(new LopCanhBao(
                    doc.GetString(0), doc.GetString(1), doc.GetString(2), doc.GetString(3),
                    doc.GetString(4), doc.GetInt32(5), doc.GetInt32(6), doc.GetInt32(7), doc.GetString(8)));
            }
            return new DuLieuDashboard(kpi, boMon, canhBao);
        }, huy);
    }

    public static async Task<ThongKeGioDayKq> LayThongKeGioDay(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv, CancellationToken huy = default)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_ThongKeGioDay", phien);
        ThemBoLoc(cmd, locHk, locKhoa, locBm, locGv);
        return await DocSqlAsync(conn, cmd, async (doc, ct) =>
        {
            var kpi = await doc.ReadAsync(ct)
                ? new ThongKeKpi(
                    doc.GetInt32(0), doc.GetInt32(1), doc.GetInt32(2),
                    doc.GetInt32(3), doc.GetInt32(4), doc.GetDecimal(5))
                : new ThongKeKpi(0, 0, 0, 0, 0, 0m);
            await doc.NextResultAsync(ct);
            var nhom = new List<KhoiLuongNhom>();
            while (await doc.ReadAsync(ct))
            {
                nhom.Add(new KhoiLuongNhom(
                    doc.GetString(0), doc.GetString(1), doc.GetInt32(2),
                    doc.GetInt32(3), doc.GetInt32(4), doc.GetInt32(5)));
            }
            return new ThongKeGioDayKq(kpi, nhom);
        }, huy);
    }

    public static async Task<DuLieuLocThongKe> ChonDuLieu(Phien phien, CancellationToken huy = default)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_ThongKe_ChonDuLieu", phien);
        return await DocSqlAsync(conn, cmd, async (doc, ct) =>
        {
            var hk = new List<LuaChonHocKy>();
            while (await doc.ReadAsync(ct)) hk.Add(new LuaChonHocKy(doc.GetString(0), doc.GetString(1)));
            await doc.NextResultAsync(ct);
            var khoa = new List<LuaChonKhoaPc>();
            while (await doc.ReadAsync(ct)) khoa.Add(new LuaChonKhoaPc(doc.GetString(0), doc.GetString(1)));
            await doc.NextResultAsync(ct);
            var bm = new List<LuaChonBoMonPc>();
            while (await doc.ReadAsync(ct)) bm.Add(new LuaChonBoMonPc(doc.GetString(0), doc.GetString(1), doc.GetString(2)));
            await doc.NextResultAsync(ct);
            var gv = new List<LuaChonTkb>();
            while (await doc.ReadAsync(ct)) gv.Add(new LuaChonTkb(doc.GetString(0), doc.GetString(1)));
            return new DuLieuLocThongKe(hk, khoa, bm, gv);
        }, huy);
    }

    private static async Task<TrangBaoCao<T>> LayTrangBaoCao<T>(
        Phien phien, string loaiBaoCao, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, Func<SqlDataReader, T> docDong, CancellationToken huy)
    {
        using var conn = DuLieu.TaoKetNoi();
        using var cmd = DuLieu.TaoLenh(conn, "dbo.sp_ThongKe_LayTrang", phien);
        cmd.ThemChuoi("@LoaiBaoCao", SqlDbType.VarChar, 30, loaiBaoCao);
        ThemBoLoc(cmd, locHk, locKhoa, locBm, locGv);
        cmd.Parameters.Add("@Trang", SqlDbType.BigInt).Value = trang;
        cmd.Parameters.Add("@CoTrang", SqlDbType.Int).Value = co;
        return await DocSqlAsync(conn, cmd, async (doc, ct) =>
        {
            await doc.ReadAsync(ct);
            var kq = new TrangBaoCao<T>(new List<T>(), doc.GetInt64(0), doc.GetInt64(1));
            await doc.NextResultAsync(ct);
            while (await doc.ReadAsync(ct)) kq.DanhSach.Add(docDong(doc));
            return kq;
        }, huy);
    }

    public static Task<TrangBaoCao<BaoCaoKhoiLuongGv>> LayBaoCaoKhoiLuongGv(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
        => LayTrangBaoCao(phien, "KhoiLuongGV", locHk, locKhoa, locBm, locGv, trang, co,
            d => new BaoCaoKhoiLuongGv(
                d.GetString(0), d.GetString(1), d.GetString(2), d.GetString(3), d.GetString(4),
                d.GetInt32(5), d.GetInt32(6), d.GetInt32(7), d.GetInt32(8), d.GetInt32(9)),
            huy);

    public static Task<TrangBaoCao<BaoCaoLopThieuTiet>> LayBaoCaoLopThieuTiet(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
        => LayTrangBaoCao(phien, "LopThieuTiet", locHk, locKhoa, locBm, locGv, trang, co,
            d => new BaoCaoLopThieuTiet(
                d.GetString(0), d.GetString(1), d.GetString(2), d.GetString(3), d.GetString(4),
                d.GetInt32(5), d.GetInt32(6), d.GetInt32(7), d.GetInt32(8), d.GetString(9)),
            huy);

    public static Task<TrangBaoCao<BaoCaoSuDungPhong>> LayBaoCaoSuDungPhong(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
        => LayTrangBaoCao(phien, "SuDungPhong", locHk, locKhoa, locBm, locGv, trang, co,
            d => new BaoCaoSuDungPhong(
                d.GetString(0), d.GetString(1), d.GetString(2), d.GetInt32(3),
                d.GetInt32(4), d.GetInt32(5), d.GetInt32(6)),
            huy);

    public static Task<TrangBaoCao<BaoCaoGvTheoMon>> LayBaoCaoGvTheoMon(
        Phien phien, string? locHk, string? locKhoa, string? locBm, string? locGv,
        long trang, int co, CancellationToken huy = default)
        => LayTrangBaoCao(phien, "GiaoVienTheoMon", locHk, locKhoa, locBm, locGv, trang, co,
            d => new BaoCaoGvTheoMon(
                d.GetString(0), d.GetString(1), d.GetString(2), d.GetInt32(3),
                d.GetInt32(4), d.GetInt32(5), d.GetInt32(6), d.GetString(7)),
            huy);
}
