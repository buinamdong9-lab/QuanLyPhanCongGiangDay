namespace QuanLyPhanCongGiangDay.DTO;

internal enum CaMauTkb
{
    TachHaiKip = 0,
    DungKip = 1,
    TraiKip = 2,
    BuoiSang = 3,
    BuoiChieu = 4
}

internal sealed record MonHocMauTkb(
    string MaLHP,
    string MaMH,
    string TenMH,
    int SoTinChi,
    int SoTietLT,
    int SoTietTH,
    int TongSoTiet,
    string Phong,
    string LopGhep,
    string GiaoVien);

internal sealed record BuoiMauTkb(
    int MaLich,
    DateTime NgayHoc,
    byte TietBatDau,
    byte TietKetThuc,
    int Thu,
    string MaLHP,
    string MaMH,
    string MaPhong,
    string LoaiPhong,
    string TrangThai);

internal sealed record TrangTkbLop(
    string MaLCN,
    string TenLCN,
    string KhoaHoc,
    int SiSo,
    List<MonHocMauTkb> MonHoc,
    List<BuoiMauTkb> BuoiHoc);

internal sealed record DuLieuMauTkbHocVien(
    string MaHK,
    string TenHK,
    string NamHoc,
    DateTime NgayBatDau,
    DateTime NgayKetThuc,
    List<TrangTkbLop> DanhSachLop);

internal sealed record TrangInMauTkb(
    TrangTkbLop Lop,
    bool LaBuoiSang,
    bool LaDungKip,
    List<BuoiMauTkb> BuoiTrenTrang,
    List<MonHocMauTkb> MonHocTrenTrang,
    List<string> MonTraiKip);
