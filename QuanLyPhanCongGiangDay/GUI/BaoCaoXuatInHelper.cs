using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class BaoCaoXuatInHelper
{
    public static string? XuatHoacInPhieuPhanCong(
        IWin32Window owner, List<ChiTietPhieuPc> danhSach,
        string tenHk, string tenKhoa, string? tenBm, string maHk, string maKhoa,
        bool laPhieuKhoaGuiBm, bool xuatExcel)
    {
        if (danhSach.Count == 0)
            throw new InvalidOperationException("Phiếu chưa có dữ liệu môn học / phân công để xuất hoặc in.");

        string[] cot;
        var rows = new List<IReadOnlyList<object?>>(danhSach.Count);
        int stt = 1;
        if (laPhieuKhoaGuiBm)
        {
            cot = ["STT", "Mã môn", "Tên môn học", "Số TC", "Tiết LT", "Tiết TH", "Số tiết giao", "Ghi chú"];
            foreach (var x in danhSach)
                rows.Add([stt++, x.MaMH, x.TenMH, x.SoTinChi, x.SoTietLT, x.SoTietTH, x.SoTietMon, x.GhiChu]);
        }
        else
        {
            cot = ["STT", "Bộ môn", "Mã môn", "Tên môn học", "Tiết môn", "Mã GV", "Giảng viên", "Học vị", "Vai trò", "Tiết PC", "Ghi chú"];
            foreach (var x in danhSach)
                rows.Add([stt++, x.TenBM, x.MaMH, x.TenMH, x.SoTietMon, x.MaGV, x.HoTenGV, x.HocVi, x.VaiTro, x.SoTietPhanCong, x.GhiChu]);
        }

        string tieuDe = string.IsNullOrEmpty(tenBm)
            ? $"PHIẾU PHÂN CÔNG GIẢNG DẠY CẤP KHOA · {tenKhoa.ToUpperInvariant()}"
            : (laPhieuKhoaGuiBm ? $"PHIẾU GIAO MÔN HỌC VỀ BỘ MÔN · {tenBm.ToUpperInvariant()}" : $"PHIẾU PHÂN CÔNG GIẢNG DẠY · {tenBm.ToUpperInvariant()}");
        string phuDe = $"Học kỳ: {tenHk} · Khoa: {tenKhoa}" + (string.IsNullOrEmpty(tenBm) ? " (Tổng hợp toàn Khoa gửi Phòng Đào tạo)" : $" · Bộ môn: {tenBm}") + $" · Ngày xuất: {DateTime.Now:dd/MM/yyyy}";
        string[] chuKy = string.IsNullOrEmpty(tenBm)
            ? ["TRƯỞNG KHOA", "PHÒNG ĐÀO TẠO"]
            : (laPhieuKhoaGuiBm ? ["TRƯỞNG KHOA", "CHỦ NHIỆM BỘ MÔN"] : ["CHỦ NHIỆM BỘ MÔN", "TRƯỞNG KHOA", "PHÒNG ĐÀO TẠO"]);

        if (!xuatExcel)
        {
            InBaoCaoHelper.XemTruocVaIn(owner, tieuDe, phuDe, cot, rows, ngang: true, chuKy: chuKy);
            return null;
        }
        string tenFile = string.IsNullOrEmpty(tenBm) ? $"PhieuPhanCong_{maKhoa}_{maHk}.xlsx" : $"PhieuPhanCong_{maKhoa}_{maHk}_BM.xlsx";
        using var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = tenFile, Title = "Xuất Phiếu phân công Excel" };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        XuatBaoCaoExcel.XuatBang(dlg.FileName, "PhieuPhanCong", tieuDe, phuDe, cot, rows);
        return dlg.FileName;
    }

    public static string? XuatHoacInThoiKhoaBieu(
        IWin32Window owner, List<BuoiThoiKhoaBieu> danhSach, DateTime dauTuan, string moTaLoc, bool xuatExcel)
    {
        if (danhSach.Count == 0) throw new InvalidOperationException("Chưa có buổi học nào khớp bộ lọc để xuất hoặc in.");
        string[] cot = ["Ngày học", "Thứ", "Từ tiết", "Đến tiết", "Số tiết", "Mã LHP", "Môn học", "Phòng", "Trạng thái", "Người dạy", "Lớp CN"];
        var rows = new List<IReadOnlyList<object?>>(danhSach.Count);
        foreach (var b in danhSach)
            rows.Add([b.NgayHoc, b.Thu == 8 ? "CN" : $"Thứ {b.Thu}", (int)b.TietBatDau, (int)b.TietKetThuc, b.SoTiet, b.MaLHP, b.TenMH, b.MaPhong, b.TrangThai, b.GiaoVien, b.LopChuyenNganh]);
        string tieuDe = "THỜI KHÓA BIỂU GIẢNG DẠY";
        string phuDe = $"Tuần {dauTuan:dd/MM/yyyy} – {dauTuan.AddDays(6):dd/MM/yyyy}" + (string.IsNullOrEmpty(moTaLoc) ? "" : $" · {moTaLoc}");
        return ThucHienXuatHoacIn(owner, $"TKB_{dauTuan:yyyyMMdd}.xlsx", "ThoiKhoaBieu", tieuDe, phuDe, cot, rows, xuatExcel);
    }

    public static async Task<string?> XuatHoacInThongKeAsync(
        IWin32Window owner, Phien phien, string loai, string? hk, string? khoa, string? bm, string? gv, bool xuatExcel, CancellationToken token)
    {
        (string tenFile, string tenSheet, string tieuDe, string[] cot, List<IReadOnlyList<object?>> rows) = loai switch
        {
            "TongHopHocKy" => await TaiTongHopHocKy(phien, hk, token),
            "DoiChieuDinhMuc" => await TaiDoiChieuDinhMuc(phien, gv, hk, token),
            "LopThieuTiet" => await TaiTatCaTrang("BaoCao_LopThieuTiet.xlsx", "LopThieuTiet", "BÁO CÁO LỚP THIẾU TIẾT",
                ["Mã LHP", "Tên lớp", "Môn học", "Bộ môn", "Học kỳ", "Tiết YC", "Tiết GC", "Tiết TG", "Còn thiếu", "Trạng thái"],
                t => ThongKeBLL.LayBaoCaoLopThieuTiet(phien, hk, khoa, bm, gv, t, 100, token),
                x => [x.MaLHP, x.TenLop, x.TenMH, x.TenBM, x.TenHK, x.SoTietYeuCau, x.TietGiangChinh, x.TietTroGiang, x.SoTietConLai, x.TrangThaiPhanCong]),
            "SuDungPhong" => await TaiTatCaTrang("BaoCao_SuDungPhong.xlsx", "SuDungPhong", "BÁO CÁO SỬ DỤNG PHÒNG HỌC",
                ["Mã phòng", "Tên phòng", "Tòa nhà", "Sức chứa", "Buổi hoạt động", "Tổng tiết lịch", "Buổi nghỉ"],
                t => ThongKeBLL.LayBaoCaoSuDungPhong(phien, hk, khoa, bm, gv, t, 100, token),
                x => [x.MaPhong, x.TenPhong, x.Toa, x.SucChua, x.SoBuoiHoatDong, x.TongSoTietLich, x.SoBuoiNghi]),
            "GiaoVienTheoMon" => await TaiTatCaTrang("BaoCao_GiaoVienTheoMon.xlsx", "GvTheoMon", "BÁO CÁO GIÁO VIÊN THEO MÔN HỌC",
                ["Mã môn", "Tên môn học", "Bộ môn", "Số lớp", "Số GV", "Tiết GC", "Tiết TG", "Giáo viên phân công"],
                t => ThongKeBLL.LayBaoCaoGvTheoMon(phien, hk, khoa, bm, gv, t, 100, token),
                x => [x.MaMH, x.TenMH, x.TenBM, x.SoLop, x.SoGiaoVien, x.TietGiangChinh, x.TietTroGiang, x.DanhSachGiaoVien]),
            _ => await TaiTatCaTrang("BaoCao_KhoiLuongGV.xlsx", "KhoiLuongGV", "BÁO CÁO KHỐI LƯỢNG GIÁO VIÊN",
                ["Mã GV", "Họ tên", "Học vị", "Bộ môn", "Trạng thái", "Số lớp", "Tiết GC", "Tiết TG", "Tổng tiết", "Định mức"],
                t => ThongKeBLL.LayBaoCaoKhoiLuongGv(phien, hk, khoa, bm, gv, t, 100, token),
                x => [x.MaGV, x.HoTen, x.HocVi, x.TenBM, x.TrangThai, x.SoLop, x.TietGiangChinh, x.TietTroGiang, x.TongTiet, x.DinhMucTiet])
        };
        if (rows.Count == 0) throw new InvalidOperationException("Không có dữ liệu phù hợp bộ lọc để xuất hoặc in.");
        string phuDe = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} · Bộ lọc HK: {hk ?? "Tất cả"} · Khoa: {khoa ?? "Tất cả"}";
        return ThucHienXuatHoacIn(owner, tenFile, tenSheet, tieuDe, phuDe, cot, rows, xuatExcel);
    }

    private static string? ThucHienXuatHoacIn(
        IWin32Window owner, string tenFile, string tenSheet, string tieuDe, string phuDe,
        IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> rows, bool xuatExcel)
    {
        if (!xuatExcel)
        {
            InBaoCaoHelper.XemTruocVaIn(owner, tieuDe, phuDe, cot, rows, ngang: true);
            return null;
        }
        using var dlg = new SaveFileDialog { Filter = "Excel Workbook (*.xlsx)|*.xlsx", FileName = tenFile, Title = "Xuất báo cáo Excel" };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return null;
        XuatBaoCaoExcel.XuatBang(dlg.FileName, tenSheet, tieuDe, phuDe, cot, rows);
        return dlg.FileName;
    }

    private static async Task<(string, string, string, string[], List<IReadOnlyList<object?>>)> TaiTongHopHocKy(Phien phien, string? hk, CancellationToken token)
    {
        var ds = await ThongKeBLL.LayTongHopHocKy(phien, hk, token);
        string[] cot = ["Mã HK", "Học kỳ", "Năm học", "Số lớp", "Lớp chưa PC", "Số GV", "Tiết GC", "Tiết TG", "Buổi có lịch"];
        var rows = ds.Select(x => (IReadOnlyList<object?>)[x.MaHK, x.TenHK, x.NamHoc, x.SoLop, x.LopChuaPhanCong, x.SoGiaoVien, x.TietGiangChinh, x.TietTroGiang, x.SoBuoiCoLich]).ToList();
        return ("BaoCao_TongHopHocKy.xlsx", "TongHopHocKy", "BÁO CÁO TỔNG HỢP HỌC KỲ", cot, rows);
    }

    private static async Task<(string, string, string, string[], List<IReadOnlyList<object?>>)> TaiDoiChieuDinhMuc(Phien phien, string? gv, string? hk, CancellationToken token)
    {
        if (gv == null || hk == null) throw new ArgumentException("Chọn một học kỳ và một giáo viên trước khi xuất hoặc in đối chiếu định mức.");
        var d = await ThongKeBLL.LayDoiChieuDinhMuc(phien, gv, hk, token);
        string[] cot = ["Mã GV", "Họ tên", "Mã HK", "Số lớp", "Tiết GC", "Tiết TG", "Tổng tiết", "Định mức", "Chênh lệch"];
        var rows = d == null ? [] : new List<IReadOnlyList<object?>> { new object?[] { d.MaGV, d.HoTen, d.MaHK, d.SoLop, d.TietGiangChinh, d.TietTroGiang, d.TongTiet, d.DinhMucTiet, d.ChenhLechDinhMuc } };
        return ("BaoCao_DoiChieuDinhMuc.xlsx", "DoiChieuDinhMuc", "ĐỐI CHIẾU ĐỊNH MỨC GIÁO VIÊN", cot, rows);
    }

    private static async Task<(string, string, string, string[], List<IReadOnlyList<object?>>)> TaiTatCaTrang<T>(
        string tenFile, string tenSheet, string tieuDe, string[] cot,
        Func<long, Task<TrangBaoCao<T>>> layTrang, Func<T, object?[]> chuyenDong)
    {
        var rows = new List<IReadOnlyList<object?>>();
        long trang = 1, cuoi;
        do
        {
            var kq = await layTrang(trang);
            cuoi = kq.Tong == 0 ? 1 : (kq.Tong - 1) / 100 + 1;
            foreach (var item in kq.DanhSach) rows.Add(chuyenDong(item));
            trang++;
        } while (trang <= cuoi);
        return (tenFile, tenSheet, tieuDe, cot, rows);
    }
}
