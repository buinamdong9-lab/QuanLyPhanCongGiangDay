namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record NhatKyHeThong(
    long MaNK,
    DateTime ThoiGian,
    string MaND,
    string TenDangNhap,
    string HanhDong,
    string DoiTuong,
    string MaDoiTuong,
    string ChiTiet)
{
    public string ThoiGianHienThi => ThoiGian.ToString("dd/MM/yyyy HH:mm:ss");
}

internal sealed record TrangNhatKy(List<NhatKyHeThong> DanhSach, long Tong, long Trang);

internal sealed record GoiYGiaoVien(
    string MaGV,
    string HoTen,
    string HocVi,
    string TenBM,
    bool CungBoMon,
    int TongTietHK,
    int DinhMucTiet,
    int ConDinhMuc,
    string LyDo);

internal sealed record GoiYKhungLich(
    string MaPhong,
    string TenPhong,
    int SucChua,
    byte TietBatDau,
    byte TietKetThuc,
    string LyDo);

internal sealed record KetQuaImport(int ThanhCong, List<string> Loi);
