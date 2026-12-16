using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class BllLogicUnitTests
{
    private static readonly Phien AdminPhien = new("ND001", "admin", "Admin");

    private static GiaoVien TaoGvHopLe(
        DateTime? ngaySinh = null,
        string email = "gv01@mta.edu.vn",
        string? sdt = "0912345678") =>
        new("GV001", "Nguyễn Văn Test", ngaySinh ?? new DateTime(1988, 5, 10), "Nam", "TS",
            email, sdt, "Đang giảng dạy", 270, "BM01", "Kỹ thuật phần mềm");

    [Theory]
    [InlineData("khongcoacong")]
    [InlineData("ten@khongtenmien")]
    [InlineData("@mta.edu.vn")]
    [InlineData("co khoang trang@mta.edu.vn")]
    [InlineData("")]
    public async Task GiaoVienBLL_Luu_EmailKhongHopLe_NemArgumentException(string emailSai)
    {
        var gv = TaoGvHopLe(email: emailSai);
        await Assert.ThrowsAsync<ArgumentException>(() => GiaoVienBLL.Luu(AdminPhien, null, gv));
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("0912345678901234")]
    [InlineData("0912abc123")]
    [InlineData("---------")]
    public async Task GiaoVienBLL_Luu_SdtKhongHopLe_NemArgumentException(string sdtSai)
    {
        var gv = TaoGvHopLe(sdt: sdtSai);
        await Assert.ThrowsAsync<ArgumentException>(() => GiaoVienBLL.Luu(AdminPhien, null, gv));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("0912345678", true)]
    [InlineData("+84-24-38681234", true)]
    [InlineData("(024) 3868 123", true)]
    [InlineData("01234567", false)]
    public void GiaoVienBLL_LaSdtHopLe_KiemTraDungDinhDang(string? sdt, bool kyVong)
    {
        bool kq = sdt == null || GiaoVienBLL.LaSdtHopLe(sdt);
        Assert.Equal(kyVong, kq);
    }

    [Fact]
    public async Task GiaoVienBLL_Luu_NgaySinhQuaGiaHoacChuaDu18Tuoi_NemArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            GiaoVienBLL.Luu(AdminPhien, null, TaoGvHopLe(ngaySinh: new DateTime(1919, 12, 31))));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            GiaoVienBLL.Luu(AdminPhien, null, TaoGvHopLe(ngaySinh: DateTime.Today.AddYears(-17))));
    }

    [Theory]
    [InlineData("Admin", true)]
    [InlineData("Trưởng khoa", true)]
    [InlineData("Chủ nhiệm bộ môn", true)]
    [InlineData("Giảng viên", false)]
    [InlineData("Khác", false)]
    public void ThongKeBLL_CoQuyen_ChoAdminTruongKhoaVaChuNhiemBoMon(string vaiTro, bool kyVong)
    {
        var phien = new Phien("ND_T", "user", vaiTro);
        Assert.Equal(kyVong, ThongKeBLL.CoQuyen(phien));
    }

    [Theory]
    [InlineData("Admin", true, false, false, true)]
    [InlineData("Trưởng khoa", true, false, true, false)]
    [InlineData("Chủ nhiệm bộ môn", true, true, false, false)]
    [InlineData("Giảng viên", false, false, false, false)]
    public void PhanCongVaLichBLL_PhanQuyenTheoQuyTrinh3Cap(
        string vaiTro, bool xemPc, bool deXuatPc, bool duyetPc, bool lapLich)
    {
        var phien = new Phien("ND_T", "user", vaiTro);
        Assert.Equal(xemPc, PhieuBBll.ChoPhep(phien.VaiTro,"Doc"));
        Assert.Equal(deXuatPc, PhieuBBll.ChoPhep(phien.VaiTro,"Nop"));
        Assert.Equal(duyetPc, PhieuBBll.ChoPhep(phien.VaiTro,"Duyet"));
        Assert.Equal(lapLich, LichBLL.CoQuyen(phien));
    }

    [Fact]
    public void NguoiDungBLL_KhoaTam_KhoaSau5LanSaiVaMoLaiSau60Giay()
    {
        const string user = "test_lockout_5";
        NguoiDungBLL.XoaKhoaTam(user);
        try
        {
            var t0 = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);
            for (int i = 1; i <= 4; i++)
            {
                Assert.Equal(i, NguoiDungBLL.GhiNhanDangNhapSai(user, t0));
                NguoiDungBLL.KiemTraKhoaTam(user, t0);
            }

            Assert.Equal(5, NguoiDungBLL.GhiNhanDangNhapSai(user, t0));
            var ex = Assert.Throws<InvalidOperationException>(() =>
                NguoiDungBLL.KiemTraKhoaTam(user, t0.AddSeconds(10)));
            Assert.Contains("giây", ex.Message);

            NguoiDungBLL.KiemTraKhoaTam(user, t0.AddSeconds(61));
            Assert.Equal(0, NguoiDungBLL.DemLanSai(user));
        }
        finally
        {
            NguoiDungBLL.XoaKhoaTam(user);
        }
    }

    [Fact]
    public void NguoiDungBLL_XoaKhoaTam_GiaiPhongNgay()
    {
        const string user = "test_lockout_clear";
        NguoiDungBLL.XoaKhoaTam(user);
        try
        {
            var t0 = new DateTime(2026, 11, 30, 13, 0, 0, DateTimeKind.Utc);
            for (int i = 0; i < 5; i++) NguoiDungBLL.GhiNhanDangNhapSai(user, t0);
            Assert.Throws<InvalidOperationException>(() => NguoiDungBLL.KiemTraKhoaTam(user, t0));

            NguoiDungBLL.XoaKhoaTam(user);
            NguoiDungBLL.KiemTraKhoaTam(user, t0);
            Assert.Equal(0, NguoiDungBLL.DemLanSai(user));
        }
        finally
        {
            NguoiDungBLL.XoaKhoaTam(user);
        }
    }

    [Fact]
    public void DuLieu_LayChuoiKetNoi_UuTienBienMoiTruongVaDocAppSettings()
    {
        string? cu = Environment.GetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING");
        try
        {
            const string custom = @"Server=.\CUSTOM_TEST;Database=PhanCongGiangDay_Final_Test;Integrated Security=True;";
            Environment.SetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING", custom);
            Assert.Equal(custom, DuLieu.LayChuoiKetNoi());

            Environment.SetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING", null);
            string macDinh = DuLieu.LayChuoiKetNoi();
            Assert.Contains("PhanCongGiangDay", macDinh);
        }
        finally
        {
            Environment.SetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING", cu);
        }
    }

    [Fact]
    public void DaoTao_DauTuan_TraVeThuHaiTrongTuan()
    {
        var thuHai = new DateTime(2026, 11, 30);
        Assert.Equal(thuHai, DaoTao.DauTuan(new DateTime(2026, 11, 30)));
        Assert.Equal(thuHai, DaoTao.DauTuan(new DateTime(2026, 12, 2)));
        Assert.Equal(thuHai, DaoTao.DauTuan(new DateTime(2026, 12, 6)));
    }
}
