using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class MauTkbBLL
{
    public static Task<DuLieuMauTkbHocVien> LayDuLieuAsync(
        Phien phien, string maHk, string? locLcn = null, string? locGv = null,
        string? locPhong = null, string? locLhp = null, string? locKhoaHoc = null, CancellationToken huy = default)
    {
        if (!LichBLL.CoQuyenXemLich(phien))
            throw new UnauthorizedAccessException("Bạn không có quyền xuất thời khóa biểu theo mẫu Học viện.");

        if (string.IsNullOrWhiteSpace(maHk) || maHk.Trim().Length > 10)
            throw new ArgumentException("Chọn một học kỳ hợp lệ trước khi xuất thời khóa biểu theo mẫu Học viện.");

        if ((locLcn != null && locLcn.Trim().Length > 15) ||
            (locGv != null && locGv.Trim().Length > 10) ||
            (locPhong != null && locPhong.Trim().Length > 10) ||
            (locLhp != null && locLhp.Trim().Length > 15) ||
            (locKhoaHoc != null && locKhoaHoc.Trim().Length > 10))
            throw new ArgumentException("Tham số lọc xuất thời khóa biểu không hợp lệ.");

        return MauTkbDAL.LayDuLieuAsync(
            phien,
            maHk.Trim(),
            ChuanHoa(locLcn),
            ChuanHoa(locGv),
            ChuanHoa(locPhong),
            ChuanHoa(locLhp),
            ChuanHoa(locKhoaHoc),
            huy);
    }

    public static int LaySoKhoa(string? khoaHoc)
    {
        if (string.IsNullOrWhiteSpace(khoaHoc)) return 0;
        int val = 0;
        foreach (char c in khoaHoc)
            if (char.IsDigit(c)) val = val * 10 + (c - '0');
        return val;
    }

    public static bool LaHocKyHai(string? maHk, string? tenHk = null)
    {
        if (!string.IsNullOrWhiteSpace(maHk))
        {
            string m = maHk.Trim();
            if (m.EndsWith("_2", StringComparison.OrdinalIgnoreCase) || m.EndsWith("2", StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return !string.IsNullOrWhiteSpace(tenHk) && tenHk.Contains("Học kỳ 2", StringComparison.OrdinalIgnoreCase);
    }

    public static bool DungKipLaBuoiSang(string? khoaHoc, string? maHk, string? tenHk = null)
    {
        bool khoaChan = LaySoKhoa(khoaHoc) % 2 == 0;
        bool hk2 = LaHocKyHai(maHk, tenHk);
        return khoaChan ? hk2 : !hk2;
    }

    public static string MoTaQuyTacKip(string khoaHoc, string? maHk, string? tenHk = null)
    {
        int so = LaySoKhoa(khoaHoc);
        string chanLe = so % 2 == 0 ? "chẵn" : "lẻ";
        bool dungSang = DungKipLaBuoiSang(khoaHoc, maHk, tenHk);
        string caDung = dungSang ? "Buổi sáng (1–6)" : "Buổi chiều (7–12)";
        string caTrai = dungSang ? "Buổi chiều (7–12)" : "Buổi sáng (1–6)";
        return $"Khóa {khoaHoc} ({chanLe}) · Đúng kíp: {caDung} · Trái kíp: {caTrai}";
    }

    public static List<TrangInMauTkb> TaoDanhSachTrangIn(DuLieuMauTkbHocVien dl, CaMauTkb cheDo)
    {
        var theoKhoa = dl.DanhSachLop
            .OrderBy(l => LaySoKhoa(l.KhoaHoc))
            .ThenBy(l => l.KhoaHoc, StringComparer.OrdinalIgnoreCase)
            .ThenBy(l => l.MaLCN, StringComparer.OrdinalIgnoreCase)
            .GroupBy(l => l.KhoaHoc, StringComparer.OrdinalIgnoreCase);

        var ketQua = new List<TrangInMauTkb>();
        foreach (var nhomKhoa in theoKhoa)
        {
            var dsTrangDung = new List<TrangInMauTkb>();
            var dsTrangTrai = new List<TrangInMauTkb>();

            foreach (var lop in nhomKhoa)
            {
                bool dungLaSang = DungKipLaBuoiSang(lop.KhoaHoc, dl.MaHK, dl.TenHK);
                var buoiSang = lop.BuoiHoc.Where(b => b.TietBatDau <= 6).ToList();
                var buoiChieu = lop.BuoiHoc.Where(b => b.TietKetThuc >= 7).ToList();
                var buoiDung = dungLaSang ? buoiSang : buoiChieu;
                var buoiTrai = dungLaSang ? buoiChieu : buoiSang;

                var maLhpTrai = new HashSet<string>(buoiTrai.Select(b => b.MaLHP), StringComparer.OrdinalIgnoreCase);
                var monTraiMaMh = buoiTrai.Select(b => b.MaMH).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
                var monTrenTrai = lop.MonHoc.Where(m => maLhpTrai.Contains(m.MaLHP)).ToList();
                if (monTrenTrai.Count == 0 && buoiTrai.Count > 0) monTrenTrai = lop.MonHoc;

                switch (cheDo)
                {
                    case CaMauTkb.TachHaiKip:
                        dsTrangDung.Add(new TrangInMauTkb(lop, dungLaSang, true, buoiDung, lop.MonHoc, monTraiMaMh));
                        if (buoiTrai.Count > 0)
                            dsTrangTrai.Add(new TrangInMauTkb(lop, !dungLaSang, false, buoiTrai, monTrenTrai, monTraiMaMh));
                        break;
                    case CaMauTkb.DungKip:
                        dsTrangDung.Add(new TrangInMauTkb(lop, dungLaSang, true, buoiDung, lop.MonHoc, monTraiMaMh));
                        break;
                    case CaMauTkb.TraiKip:
                        if (buoiTrai.Count > 0)
                            dsTrangTrai.Add(new TrangInMauTkb(lop, !dungLaSang, false, buoiTrai, monTrenTrai, monTraiMaMh));
                        break;
                    case CaMauTkb.BuoiSang:
                        dsTrangDung.Add(TaoTrangTheoBuoi(lop, true, dungLaSang, buoiSang, monTraiMaMh, monTrenTrai));
                        break;
                    case CaMauTkb.BuoiChieu:
                        dsTrangDung.Add(TaoTrangTheoBuoi(lop, false, !dungLaSang, buoiChieu, monTraiMaMh, monTrenTrai));
                        break;
                }
            }

            ketQua.AddRange(dsTrangDung);
            ketQua.AddRange(dsTrangTrai);
        }
        return ketQua;
    }

    private static TrangInMauTkb TaoTrangTheoBuoi(
        TrangTkbLop lop, bool laBuoiSang, bool laDungKip, List<BuoiMauTkb> buoiTrongCa,
        List<string> monTraiMaMh, List<MonHocMauTkb> monTrenTrai)
    {
        var monHien = laDungKip ? lop.MonHoc : (monTrenTrai.Count > 0 ? monTrenTrai : lop.MonHoc);
        return new TrangInMauTkb(lop, laBuoiSang, laDungKip, buoiTrongCa, monHien, monTraiMaMh);
    }

    private static string? ChuanHoa(string? giaTri) => string.IsNullOrWhiteSpace(giaTri) ? null : giaTri.Trim();
}
