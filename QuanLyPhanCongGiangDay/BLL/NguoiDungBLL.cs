using System.Collections.Concurrent;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.BLL;

internal static class NguoiDungBLL
{
    internal const int GioiHanDangNhapSai = 5;
    internal static readonly TimeSpan ThoiGianKhoaTam = TimeSpan.FromSeconds(60);
    private static readonly ConcurrentDictionary<string, (int SoLanSai, DateTime? KhoaDen)> _trangThaiDangNhap = new(StringComparer.OrdinalIgnoreCase);

    public static bool CoQuyenQuanLy(Phien phien) => phien.VaiTro == "Admin";
    public static bool CoQuyenDoiMatKhau(Phien phien) => phien.VaiTro is "Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn" or "Giảng viên";
    public static void LamAmKetNoiNgam() => DuLieu.LamAmKetNoiNgam();

    private static void KiemTraQuanLy(Phien phien)
    {
        if (!CoQuyenQuanLy(phien)) throw new UnauthorizedAccessException("Bạn không có quyền quản lý tài khoản người dùng.");
    }

    private static void KiemTraDoiMatKhau(Phien phien)
    {
        if (!CoQuyenDoiMatKhau(phien)) throw new UnauthorizedAccessException("Tài khoản không có quyền đổi mật khẩu.");
    }

    private static bool LaBCryptHopLe(string bam) =>
        bam.Length == 60 && (bam.StartsWith("$2a$") || bam.StartsWith("$2b$") || bam.StartsWith("$2y$"));

    private static void KiemTraMatKhauMoi(string mk, string xacNhan)
    {
        if (string.IsNullOrEmpty(mk) || mk.Length < 6 || mk.Length > 100)
            throw new ArgumentException("Mật khẩu mới phải có từ 6 đến 100 ký tự.");
        if (mk != xacNhan)
            throw new ArgumentException("Xác nhận mật khẩu mới không khớp.");
    }

    private static bool CoKhoangTrang(string giaTri)
    {
        foreach (char c in giaTri) if (char.IsWhiteSpace(c)) return true;
        return false;
    }

    internal static void KiemTraKhoaTam(string tenDangNhap, DateTime? bayGio = null)
    {
        if (!_trangThaiDangNhap.TryGetValue(tenDangNhap, out var st) || !st.KhoaDen.HasValue) return;
        DateTime now = bayGio ?? DateTime.UtcNow;
        if (now < st.KhoaDen.Value)
        {
            int giay = Math.Max(1, (int)Math.Ceiling((st.KhoaDen.Value - now).TotalSeconds));
            throw new InvalidOperationException($"Tài khoản tạm thời bị khóa do đăng nhập sai nhiều lần. Vui lòng thử lại sau {giay} giây.");
        }
        _trangThaiDangNhap.TryRemove(tenDangNhap, out _);
    }

    internal static int GhiNhanDangNhapSai(string tenDangNhap, DateTime? bayGio = null)
    {
        DateTime now = bayGio ?? DateTime.UtcNow;
        var moi = _trangThaiDangNhap.AddOrUpdate(
            tenDangNhap,
            _ => (1, null),
            (_, cu) =>
            {
                int so = cu.KhoaDen.HasValue && now >= cu.KhoaDen.Value ? 1 : cu.SoLanSai + 1;
                return so >= GioiHanDangNhapSai ? (so, now.Add(ThoiGianKhoaTam)) : (so, null);
            });
        return moi.SoLanSai;
    }

    internal static void XoaKhoaTam(string tenDangNhap) => _trangThaiDangNhap.TryRemove(tenDangNhap, out _);
    internal static int DemLanSai(string tenDangNhap) => _trangThaiDangNhap.TryGetValue(tenDangNhap, out var st) ? st.SoLanSai : 0;

    public static async Task<Phien?> DangNhapAsync(string tenDangNhap, string matKhau)
    {
        tenDangNhap = tenDangNhap.Trim();
        if (tenDangNhap.Length is 0 or > 50 || matKhau.Length == 0) return null;
        KiemTraKhoaTam(tenDangNhap);
        var tt = await NguoiDungDAL.TimDangNhapAsync(tenDangNhap);
        if (tt == null || tt.TrangThai != "Hoạt động" || !CoQuyenDoiMatKhau(tt.Phien))
        {
            GhiNhanDangNhapSai(tenDangNhap);
            return null;
        }
        if (!LaBCryptHopLe(tt.MatKhauBam)) throw new DinhDangMatKhauException();
        bool dung;
        try { dung = await Task.Run(() => BCrypt.Net.BCrypt.Verify(matKhau, tt.MatKhauBam)); }
        catch (BCrypt.Net.SaltParseException) { throw new DinhDangMatKhauException(); }
        if (!dung)
        {
            GhiNhanDangNhapSai(tenDangNhap);
            return null;
        }
        XoaKhoaTam(tenDangNhap);
        _ = NhatKyBLL.GhiAnToanAsync(tt.Phien, "Đăng nhập", "Tài khoản", tt.Phien.MaND, $"Đăng nhập hệ thống ({tt.Phien.VaiTro}).");
        return tt.Phien;
    }

    public static Task<List<LuaChonGvTaiKhoan>> ChonGiaoVienAsync(Phien phien)
    {
        KiemTraQuanLy(phien);
        return NguoiDungDAL.ChonGiaoVienAsync(phien);
    }

    public static Task<TrangNguoiDung> LayTrangAsync(
        Phien phien, string tim, string? locVaiTro, string? locTrangThai, long trang, int co)
    {
        KiemTraQuanLy(phien);
        if (tim.Length > 100 ||
            (locVaiTro != null && locVaiTro is not ("Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn" or "Giảng viên")) ||
            (locTrangThai != null && locTrangThai is not ("Hoạt động" or "Bị khóa")) ||
            trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
        return NguoiDungDAL.LayTrangAsync(phien, tim.Trim(), locVaiTro, locTrangThai, trang, co);
    }

    public static Task<NguoiDung?> LayTheoMaAsync(Phien phien, string maCanLay)
    {
        KiemTraQuanLy(phien);
        if (string.IsNullOrWhiteSpace(maCanLay) || maCanLay.Length > 10)
            throw new ArgumentException("Mã người dùng không hợp lệ.");
        return NguoiDungDAL.LayTheoMaAsync(phien, maCanLay.Trim());
    }

    public static async Task ThemAsync(
        Phien phien, string maMoi, string tenDangNhap, string vaiTro, string trangThai,
        string? maGv, string matKhau, string xacNhan)
    {
        KiemTraQuanLy(phien);
        maMoi = maMoi.Trim();
        tenDangNhap = tenDangNhap.Trim();
        maGv = string.IsNullOrWhiteSpace(maGv) ? null : maGv.Trim();
        if (maMoi.Length is 0 or > 10 || CoKhoangTrang(maMoi))
            throw new ArgumentException("Nhập mã người dùng (1–10 ký tự, không chứa khoảng trắng).");
        if (tenDangNhap.Length is < 3 or > 50 || CoKhoangTrang(tenDangNhap))
            throw new ArgumentException("Tên đăng nhập phải từ 3–50 ký tự và không chứa khoảng trắng.");
        if (vaiTro is not ("Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn" or "Giảng viên"))
            throw new ArgumentException("Vai trò người dùng không hợp lệ.");
        if (trangThai is not ("Hoạt động" or "Bị khóa"))
            throw new ArgumentException("Trạng thái tài khoản không hợp lệ.");
        if (maGv != null && maGv.Length > 10)
            throw new ArgumentException("Mã giáo viên liên kết không hợp lệ.");
        KiemTraMatKhauMoi(matKhau, xacNhan);
        string bam = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(matKhau, 11));
        await NguoiDungDAL.ThemAsync(phien, maMoi, tenDangNhap, vaiTro, trangThai, maGv, bam);
        await NhatKyBLL.GhiAnToanAsync(phien, "Thêm tài khoản", "Người dùng", maMoi, $"{tenDangNhap} ({vaiTro}).");
    }

    public static async Task SuaAsync(Phien phien, NguoiDung cu, string vaiTro, string? maGv)
    {
        KiemTraQuanLy(phien);
        if (vaiTro is not ("Admin" or "Trưởng khoa" or "Chủ nhiệm bộ môn" or "Giảng viên"))
            throw new ArgumentException("Vai trò người dùng không hợp lệ.");
        maGv = string.IsNullOrWhiteSpace(maGv) ? null : maGv.Trim();
        if (maGv != null && maGv.Length > 10)
            throw new ArgumentException("Mã giáo viên liên kết không hợp lệ.");
        if (cu.MaND == phien.MaND && vaiTro != "Admin")
            throw new ArgumentException("Không thể tự hạ quyền Admin của tài khoản đang đăng nhập.");
        await NguoiDungDAL.SuaAsync(phien, cu, vaiTro, maGv);
        await NhatKyBLL.GhiAnToanAsync(phien, "Cập nhật tài khoản", "Người dùng", cu.MaND, $"{cu.VaiTro} -> {vaiTro}.");
    }

    public static async Task DoiTrangThaiAsync(Phien phien, NguoiDung cu, string trangThaiMoi)
    {
        KiemTraQuanLy(phien);
        if (trangThaiMoi is not ("Hoạt động" or "Bị khóa"))
            throw new ArgumentException("Trạng thái tài khoản không hợp lệ.");
        if (cu.TrangThai == trangThaiMoi)
            throw new ArgumentException("Tài khoản đang ở trạng thái này.");
        if (cu.MaND == phien.MaND && trangThaiMoi == "Bị khóa")
            throw new ArgumentException("Không thể tự khóa tài khoản đang đăng nhập.");
        await NguoiDungDAL.DoiTrangThaiAsync(phien, cu, trangThaiMoi);
        await NhatKyBLL.GhiAnToanAsync(phien, "Đổi trạng thái", "Người dùng", cu.MaND, $"{cu.TrangThai} -> {trangThaiMoi}.");
    }

    public static async Task DatLaiMatKhauAsync(Phien phien, string maSua, string matKhauMoi, string xacNhan)
    {
        KiemTraQuanLy(phien);
        maSua = maSua.Trim();
        if (maSua.Length is 0 or > 10) throw new ArgumentException("Chọn tài khoản cần đặt lại mật khẩu.");
        KiemTraMatKhauMoi(matKhauMoi, xacNhan);
        string bam = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(matKhauMoi, 11));
        await NguoiDungDAL.DatLaiMatKhauAsync(phien, maSua, bam);
        await NhatKyBLL.GhiAnToanAsync(phien, "Đặt lại mật khẩu", "Người dùng", maSua);
    }

    public static async Task DoiMatKhauAsync(Phien phien, string mkCu, string mkMoi, string xacNhan)
    {
        KiemTraDoiMatKhau(phien);
        if (string.IsNullOrEmpty(mkCu))
            throw new ArgumentException("Vui lòng nhập mật khẩu hiện tại.");
        KiemTraMatKhauMoi(mkMoi, xacNhan);
        if (mkMoi == mkCu)
            throw new ArgumentException("Mật khẩu mới phải khác mật khẩu hiện tại.");
        string hashCu = await NguoiDungDAL.LayHashCaNhanAsync(phien);
        if (!LaBCryptHopLe(hashCu)) throw new DinhDangMatKhauException();
        bool dung;
        try { dung = await Task.Run(() => BCrypt.Net.BCrypt.Verify(mkCu, hashCu)); }
        catch (BCrypt.Net.SaltParseException) { throw new DinhDangMatKhauException(); }
        if (!dung) throw new ArgumentException("Mật khẩu hiện tại không đúng.");
        string hashMoi = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(mkMoi, 11));
        await NguoiDungDAL.DoiMatKhauAsync(phien, hashCu, hashMoi);
        await NhatKyBLL.GhiAnToanAsync(phien, "Đổi mật khẩu", "Tài khoản", phien.MaND);
    }

    public static async Task<int> ChuanHoaMatKhauCuAsync(Phien phien, string matKhauTam, string xacNhan)
    {
        KiemTraQuanLy(phien);
        KiemTraMatKhauMoi(matKhauTam, xacNhan);
        var ds = await NguoiDungDAL.LayDanhSachCanDatLaiAsync(phien);
        if (ds.Count == 0) return 0;
        string bam = await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(matKhauTam, 11));
        foreach (var (maNd, _) in ds)
            await NguoiDungDAL.DatLaiMatKhauAsync(phien, maNd, bam);
        await NhatKyBLL.GhiAnToanAsync(phien, "Chuẩn hóa mật khẩu cũ", "Người dùng", null, $"Đã đặt lại {ds.Count} tài khoản.");
        return ds.Count;
    }
}
