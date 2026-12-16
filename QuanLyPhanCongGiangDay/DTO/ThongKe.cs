namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record DoiChieuDinhMuc(string MaGV, string HoTen, string MaHK, int DinhMucTiet,
    int SoLop, int TietGiangChinh, int TietTroGiang, int TongTiet, int ChenhLechDinhMuc);

internal sealed record TongHopHocKy(string MaHK, string TenHK, string NamHoc, long SoLop,
    long LopChuaPhanCong, int SoGiaoVien, long TietGiangChinh, long TietTroGiang, long SoBuoiCoLich);

internal sealed record DashboardKpi(
    int TongGiaoVien, int GiaoVienDangDay, int TongMonHoc, int TongLopHocPhan,
    int LopChuaPhanCong, int LopThieuTiet, int LopDuTiet, int LopVuotTiet,
    int TongTietYeuCau, int TongTietGiangChinh, int TongTietTroGiang);

internal sealed record TienDoBoMon(
    string MaBM, string TenBM, string TenKhoa, int SoLop,
    int ChuaPhanCong, int ThieuTiet, int DuTiet, int VuotTiet,
    int TietYeuCau, int TietGiangChinh, int TietTroGiang, decimal TyLePhanCong);

internal sealed record LopCanhBao(
    string MaLHP, string TenLop, string TenMH, string TenBM, string TenHK,
    int SoTietYeuCau, int TietGiangChinh, int SoTietConLai, string TrangThaiPhanCong);

internal sealed record DuLieuDashboard(
    DashboardKpi Kpi, List<TienDoBoMon> TienDoTheoBoMon, List<LopCanhBao> LopThieuPhanCong);

internal sealed record ThongKeKpi(
    int TongGiaoVien, int SoGiaoVienCoPhanCong,
    int TongTietGiangChinh, int TongTietTroGiang, int TongTiet, decimal TietTrungBinh);

internal sealed record KhoiLuongNhom(
    string Ma, string Ten, int SoGiaoVien, int TietGiangChinh, int TietTroGiang, int TongTiet);

internal sealed record ThongKeGioDayKq(ThongKeKpi Kpi, List<KhoiLuongNhom> TheoBoMon);

internal sealed record BaoCaoKhoiLuongGv(
    string MaGV, string HoTen, string HocVi, string TenBM, string TrangThai,
    int SoLop, int TietGiangChinh, int TietTroGiang, int TongTiet, int DinhMucTiet);

internal sealed record BaoCaoLopThieuTiet(
    string MaLHP, string TenLop, string TenMH, string TenBM, string TenHK,
    int SoTietYeuCau, int TietGiangChinh, int TietTroGiang, int SoTietConLai, string TrangThaiPhanCong);

internal sealed record BaoCaoSuDungPhong(
    string MaPhong, string TenPhong, string Toa, int SucChua,
    int SoBuoiHoatDong, int TongSoTietLich, int SoBuoiNghi);

internal sealed record BaoCaoGvTheoMon(
    string MaMH, string TenMH, string TenBM, int SoLop, int SoGiaoVien,
    int TietGiangChinh, int TietTroGiang, string DanhSachGiaoVien);

internal sealed record TrangBaoCao<T>(List<T> DanhSach, long Tong, long Trang);
internal sealed record DuLieuLocThongKe(
    List<LuaChonHocKy> HocKy, List<LuaChonKhoaPc> Khoa,
    List<LuaChonBoMonPc> BoMon, List<LuaChonTkb> GiaoVien);
