namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record LopHocPhan(
    string MaLHP,
    string TenLop,
    int SiSoToiDa,
    string TrangThai,
    string MaMH,
    string TenMH,
    string MaHK,
    string TenHK,
    int TongSiSoGhep,
    int SoLopGhep,
    string MaBM = "",
    string TenBM = "",
    string MaKhoa = "",
    string TenKhoa = "");

internal sealed record TrangLopHocPhan(List<LopHocPhan> DanhSach, long Tong, long Trang);
internal sealed record ChiTietLopHocPhan(LopHocPhan Lop, List<LopChuyenNganh> DaGhep);

internal sealed record LuaChonMonHoc(
    string MaMH,
    string TenMH,
    string MaBM = "",
    string TenBM = "",
    string TenKhoa = "")
{
    public string HienThi => string.IsNullOrEmpty(TenBM) ? TenMH : $"{TenMH} · {TenBM}";
}

internal sealed record LuaChonBoMonLhp(string MaBM, string TenBM, string TenKhoa = "")
{
    public string HienThi => string.IsNullOrEmpty(TenKhoa) ? TenBM : $"{TenBM} ({TenKhoa})";
}

internal sealed record LuaChonHocKy(string MaHK, string HienThi);

internal sealed record DuLieuLopHocPhan(
    List<LuaChonMonHoc> MonHoc,
    List<LuaChonHocKy> HocKy,
    List<LopChuyenNganh> LopChuyenNganh,
    List<LuaChonBoMonLhp>? BoMon = null);
