namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record PhieuPhanCong(
    int MaPhieu,
    string MaHK,
    string TenHK,
    string MaKhoa,
    string TenKhoa,
    string MaBM,
    string TenBM,
    string TrangThai,
    DateTime? HanNop,
    string GhiChu,
    DateTime NgayTao,
    int SoMonHoc,
    int SoDongDaGanGV,
    int TongTietMon,
    int TongTietDaPC)
{
    public string TienDoBoMon => $"{SoDongDaGanGV}/{SoMonHoc} môn";
    public string TienDoTiet => $"{TongTietDaPC}/{TongTietMon}";
    public string HanNopHienThi => HanNop.HasValue ? HanNop.Value.ToString("dd/MM/yyyy") : "";
}

internal sealed record ChiTietPhieuPc(
    int MaCT,
    int MaPhieu,
    string MaBM,
    string TenBM,
    string MaMH,
    string TenMH,
    int SoTinChi,
    int SoTietLT,
    int SoTietTH,
    int SoTietMon,
    string MaGV,
    string HoTenGV,
    string HocVi,
    string VaiTro,
    int SoTietPhanCong,
    string GhiChu)
{
    public string GiaoVienHienThi => string.IsNullOrEmpty(MaGV)
        ? "Chưa phân công"
        : string.IsNullOrEmpty(HocVi) ? $"{HoTenGV} ({MaGV})" : $"{HocVi} {HoTenGV} ({MaGV})";
}

internal sealed record MonHocPhieuItem(
    string MaMH,
    string TenMH,
    int SoTinChi,
    int SoTietLT,
    int SoTietTH,
    int TongSoTiet,
    string MaBM);

internal sealed record GiaoVienPhieuItem(
    string MaGV,
    string HoTen,
    string HocVi,
    string MaBM,
    string TrangThai)
{
    public string HienThi => string.IsNullOrEmpty(HocVi) ? $"{HoTen} ({MaGV})" : $"{HocVi} {HoTen} ({MaGV})";
}

internal sealed record DuLieuPhieuPhanCong(
    List<LuaChonHocKy> HocKy,
    List<LuaChonKhoaPc> Khoa,
    List<LuaChonBoMonPc> BoMon,
    List<MonHocPhieuItem> MonHoc,
    List<GiaoVienPhieuItem> GiaoVien);

internal sealed record MonGiaoKhoa(string MaMH, int SoTietMon);

internal sealed record KetQuaPhanCongMon(int MaCT, int DinhMucTiet, int TongTietHK, string? CanhBaoDinhMuc = null);
