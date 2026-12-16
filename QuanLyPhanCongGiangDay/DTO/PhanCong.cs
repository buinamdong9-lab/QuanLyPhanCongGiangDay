namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record LopPhanCong(
    string MaLHP,
    string TenLop,
    string MaMH,
    string TenMH,
    string MaBM,
    string TenBM,
    string MaKhoa,
    string MaHK,
    string TenHK,
    string TrangThaiLop,
    int SoTietYeuCau,
    int TietGiangChinh,
    int TietTroGiang,
    int SoTietConLai,
    int SoGiaoVien,
    string TrangThaiPhanCong);

internal sealed record GiaoVienPhanCong(
    string MaGV,
    string HoTen,
    string HocVi,
    string MaBM,
    string TenBM,
    string TrangThai,
    int DinhMucTiet,
    int TongTietHK,
    string ChucVu = "Giảng viên")
{
    public string TaiGiangDay => DinhMucTiet > 0 ? $"{TongTietHK}/{DinhMucTiet}" : TongTietHK.ToString();
}

internal sealed record PhanCong(
    int MaPC,
    string MaLHP,
    string MaGV,
    string HoTen,
    string HocVi,
    string TenBM,
    string VaiTro,
    int SoTietPhanCong,
    DateTime NgayPhanCong,
    string TrangThai,
    string TrangThaiGV,
    string NguoiDeXuat = "",
    string NguoiDuyet = "",
    DateTime? NgayDuyet = null,
    string LyDoTuChoi = "");

internal sealed record TrangLopPhanCong(List<LopPhanCong> DanhSach, long Tong, long Trang);
internal sealed record TrangGiaoVienPhanCong(List<GiaoVienPhanCong> DanhSach, long Tong, long Trang);
internal sealed record ChiTietPhanCongLop(LopPhanCong Lop, List<PhanCong> DanhSach);
internal sealed record LuaChonKhoaPc(string MaKhoa, string TenKhoa);
internal sealed record LuaChonBoMonPc(string MaBM, string TenBM, string MaKhoa);
internal sealed record DuLieuPhanCong(List<LuaChonHocKy> HocKy, List<LuaChonKhoaPc> Khoa, List<LuaChonBoMonPc> BoMon);
internal sealed record KetQuaPhanCong(int MaPC, int TietGiangChinh, int TietTroGiang, int SoTietConLai);
