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
    int SoLopGhep);

internal sealed record TrangLopHocPhan(List<LopHocPhan> DanhSach, long Tong, long Trang);
internal sealed record ChiTietLopHocPhan(LopHocPhan Lop, List<LopChuyenNganh> DaGhep);
internal sealed record LuaChonMonHoc(string MaMH, string TenMH);
internal sealed record LuaChonHocKy(string MaHK, string HienThi);
internal sealed record DuLieuLopHocPhan(List<LuaChonMonHoc> MonHoc, List<LuaChonHocKy> HocKy, List<LopChuyenNganh> LopChuyenNganh);
