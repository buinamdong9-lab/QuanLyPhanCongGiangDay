namespace QuanLyPhanCongGiangDay.DTO;

internal sealed record MonHoc(string MaMH, string TenMH, byte SoTinChi, int SoTietLT, int SoTietTH, string MaBM, string TenBM, int TongSoTiet);
internal sealed record TrangMonHoc(List<MonHoc> DanhSach, long Tong, long Trang);
internal sealed record LuaChonBoMon(string MaBM, string TenBM);
