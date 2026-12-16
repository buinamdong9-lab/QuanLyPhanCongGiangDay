namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record LichGiangDay(
    int MaLich,
    string MaLHP,
    string TenLop,
    string TenMH,
    string MaHK,
    string TenHK,
    string MaPhong,
    string TenPhong,
    int SucChua,
    DateTime NgayHoc,
    byte TietBatDau,
    byte TietKetThuc,
    int SoTiet,
    int Thu,
    string TrangThai,
    int SiSoApDung,
    string GiaoVienPhanCong,
    int? MaPC = null);

internal sealed record TrangLichGiangDay(List<LichGiangDay> DanhSach, long Tong, long Trang);

internal sealed record LuaChonHocKyLich(string MaHK, string TenHienThi, DateTime NgayBatDau, DateTime NgayKetThuc);

internal sealed record LuaChonLopLich(
    string MaLHP,
    string TenLop,
    string MaMH,
    string TenMH,
    string MaHK,
    DateTime NgayBatDau,
    DateTime NgayKetThuc,
    string TrangThai,
    int SiSoApDung,
    string GiaoVienPhanCong)
{
    public string HienThi => $"{MaLHP} · {TenLop}";
}

internal sealed record LuaChonPhongLich(string MaPhong, string TenPhong, int SucChua, string Toa)
{
    public string HienThi => $"{MaPhong} · {TenPhong} ({SucChua} chỗ)";
}

internal sealed record LuaChonGvLich(int? MaPC, string MaLHP, string MaGV, string HienThi);

internal sealed record DuLieuLich(
    List<LuaChonHocKyLich> HocKy,
    List<LuaChonLopLich> LopHocPhan,
    List<LuaChonPhongLich> PhongHoc,
    List<LuaChonGvLich> GiaoVienPhanCong);

internal sealed record BuoiThoiKhoaBieu(
    int MaLich,
    DateTime NgayHoc,
    byte TietBatDau,
    byte TietKetThuc,
    int SoTiet,
    int Thu,
    string MaLHP,
    string TenLop,
    string TenMH,
    string MaHK,
    string MaPhong,
    string TenPhong,
    string TrangThai,
    string GiaoVien,
    string LopChuyenNganh);

internal sealed record LuaChonTkb(string Ma, string HienThi, string? KhoaHoc = null);

internal sealed record DuLieuThoiKhoaBieu(
    string? MaGvNguoiDung,
    List<LuaChonHocKyLich> HocKy,
    List<LuaChonTkb> GiaoVien,
    List<LuaChonTkb> PhongHoc,
    List<LuaChonTkb> LopHocPhan,
    List<LuaChonTkb> LopChuyenNganh,
    List<LuaChonTkb> KhoaHoc);
