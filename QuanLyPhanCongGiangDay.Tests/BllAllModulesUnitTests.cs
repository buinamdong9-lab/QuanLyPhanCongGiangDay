using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class BllAllModulesUnitTests
{
    private static readonly Phien Admin = new("ND001", "admin", "Admin");
    private static readonly Phien TruongKhoa = new("ND003", "tk", "Trưởng khoa");
    private static readonly Phien GiangVien = new("ND004", "gv", "Giảng viên");

    [Fact]
    public async Task PhanQuyen_Khoa_BoMon_MonHoc_HocKy_Phong_Lcn_Lhp_Pc_Lich_ChanVaiTroKhongPhaiAdmin()
    {
        foreach (var user in new[] { TruongKhoa, GiangVien })
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => KhoaBLL.LayTrang(user, "", 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => BoMonBLL.LayTrang(user, "", null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => GiaoVienBLL.LayTrang(user, "", null, null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => MonHocBLL.LayTrang(user, "", null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => HocKyBLL.LayTrang(user, "", 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => PhongHocBLL.LayTrang(user, "", null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LopChuyenNganhBLL.LayTrang(user, "", null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LopHocPhanBLL.LayTrang(user, "", null, null, null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => PhanCongBLL.LayTrang(user, "", null, null, null, null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LichBLL.LayTrang(user, "", null, null, null, null, null, 1, 50));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => NguoiDungBLL.LayTrangAsync(user, "", null, null, 1, 50));
        }
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => ThongKeBLL.LayDashboard(GiangVien, null));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LichBLL.LayThoiKhoaBieuTuan(new Phien("ND9", "x", "Khách"), DateTime.Today));
    }

    [Fact]
    public async Task KhoaBLL_BoMonBLL_KiemTraDauVaoKhongHopLe()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => KhoaBLL.LayTrang(Admin, "", 0, 50));
        await Assert.ThrowsAsync<ArgumentException>(() => KhoaBLL.LayTrang(Admin, "", 1, 30));
        await Assert.ThrowsAsync<ArgumentException>(() => KhoaBLL.Luu(Admin, null, new Khoa("", "CNTT", null, null)));
        await Assert.ThrowsAsync<ArgumentException>(() => KhoaBLL.Luu(Admin, new Khoa("KH01", "A", null, null), new Khoa("KH02", "A", null, null)));
        await Assert.ThrowsAsync<ArgumentException>(() => KhoaBLL.Luu(Admin, null, new Khoa("KH01", "CNTT", null, "email_sai")));

        await Assert.ThrowsAsync<ArgumentException>(() => BoMonBLL.Luu(Admin, null, new BoMon("BM01", "KTPM", null, null, "", "")));
        await Assert.ThrowsAsync<ArgumentException>(() => BoMonBLL.Luu(Admin, null, new BoMon("BM01", "KTPM", null, "sai", "KH01", "")));
    }

    [Fact]
    public async Task MonHocBLL_HocKyBLL_PhongHocBLL_KiemTraDauVao()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => MonHocBLL.Luu(Admin, null, new MonHoc("MH01", "CNPM", 0, 30, 15, "BM01", "", 45)));
        await Assert.ThrowsAsync<ArgumentException>(() => MonHocBLL.Luu(Admin, null, new MonHoc("MH01", "CNPM", 3, -1, 15, "BM01", "", 14)));

        await Assert.ThrowsAsync<ArgumentException>(() => HocKyBLL.Luu(Admin, null, new HocKy("HK01", "HK1", "2026-2027", new DateTime(2027, 5, 1), new DateTime(2027, 1, 1))));
        await Assert.ThrowsAsync<ArgumentException>(() => HocKyBLL.Luu(Admin, null, new HocKy("HK01", "HK1", "", new DateTime(2027, 1, 1), new DateTime(2027, 5, 1))));

        await Assert.ThrowsAsync<ArgumentException>(() => PhongHocBLL.Luu(Admin, null, new PhongHoc("P01", "Phòng", 0, "H1", "Lý thuyết")));
        await Assert.ThrowsAsync<ArgumentException>(() => PhongHocBLL.Luu(Admin, new PhongHoc("P01", "A", 30, null, null), new PhongHoc("P02", "A", 30, null, null)));
    }

    [Fact]
    public async Task LopChuyenNganhBLL_LopHocPhanBLL_KiemTraSiSoVaGhepTrung()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => LopChuyenNganhBLL.Luu(Admin, null, new LopChuyenNganh("LCN1", "Lớp", "K65", 0, "BM01", "")));
        await Assert.ThrowsAsync<ArgumentException>(() => LopChuyenNganhBLL.Luu(Admin, null, new LopChuyenNganh("LCN1", "Lớp", "", 30, "BM01", "")));

        var lcn1 = new LopChuyenNganh("LCN1", "Lớp 1", "K65", 30, "BM01", "");
        var lcn2 = new LopChuyenNganh("LCN2", "Lớp 2", "K65", 35, "BM01", "");
        var hp = new LopHocPhan("LHP01", "CNPM.01", 60, "Đang mở", "MH01", "", "HK01", "", 0, 0);
        await Assert.ThrowsAsync<ArgumentException>(() => LopHocPhanBLL.Luu(Admin, null, hp, [lcn1, lcn1]));
        await Assert.ThrowsAsync<ArgumentException>(() => LopHocPhanBLL.Luu(Admin, null, hp, [lcn1, lcn2]));
        await Assert.ThrowsAsync<ArgumentException>(() => LopHocPhanBLL.Luu(Admin, null, hp with { TrangThai = "Không hợp lệ" }, [lcn1]));
    }

    [Fact]
    public async Task PhanCongBLL_LichBLL_ThongKeBLL_NguoiDungBLL_KiemTraNghiepVu()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.Giao(Admin, "LHP01", "GV01", "Khách", 15, DateTime.Today));
        await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.Giao(Admin, "LHP01", "GV01", "Giảng chính", 0, DateTime.Today));
        await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.Huy(Admin, new PhanCong(1, "LHP01", "GV01", "A", "TS", "BM", "Giảng chính", 15, DateTime.Today, "Đã hủy", "Đang giảng dạy")));

        await Assert.ThrowsAsync<ArgumentException>(() => LichBLL.Them(Admin, "LHP01", "P01", DateTime.Today, 4, 3, "Bình thường"));
        await Assert.ThrowsAsync<ArgumentException>(() => LichBLL.Them(Admin, "LHP01", "P01", DateTime.Today, 1, 13, "Bình thường"));
        await Assert.ThrowsAsync<ArgumentException>(() => LichBLL.Them(Admin, "LHP01", "P01", DateTime.Today, 1, 3, "SaiTrangThai"));
        await Assert.ThrowsAsync<ArgumentException>(() => LichBLL.Them(Admin, "LHP01", "P01", DateTime.Today, 1, 3, "Bình thường", "GV01", 0));

        await Assert.ThrowsAsync<ArgumentException>(() => ThongKeBLL.LayBaoCaoKhoiLuongGv(Admin, null, null, null, null, 1, 25));
        await Assert.ThrowsAsync<ArgumentException>(() => NguoiDungBLL.DatLaiMatKhauAsync(Admin, "ND02", "123", "123"));
        await Assert.ThrowsAsync<ArgumentException>(() => NguoiDungBLL.DatLaiMatKhauAsync(Admin, "ND02", "123456", "khacnhau"));
    }
}
