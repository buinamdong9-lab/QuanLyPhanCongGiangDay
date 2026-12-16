using System.Reflection;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed partial class ActionFeedbackAndWorkflowTests
{
    [Fact]
    public async Task ThongKe_BaBaoCao_HienDungSoTietCuaHocKyVaGiaoVien()
    {
        var admin = LayPhienAdminBatBuoc();
        var env = await TaoMoiTruong3CapCoLapAsync(admin);
        try
        {
            string lop = "BC" + env.Tag;
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(lop, "Lớp báo cáo", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
            await TaoPhieuB(env,admin,[lop],true);

            GuiTestPaths.RunOnStaThread(() =>
            {
                using var form = new Form();
                using var uc = new UcThongKe();
                form.Controls.Add(uc);
                form.Show();
                ChayTask(uc.MoAsync(admin));
                ChayTask(uc.DoiBaoCaoAsync("KhoiLuongGV"));
                ChonBoLocBaoCao(uc, "cboLocHocKy", env.MaHk);
                ChonBoLocBaoCao(uc, "cboLocGiaoVien", env.MaGv1);
                var grid = (DataGridView)uc.Controls.Find("dgvBaoCao", true).Single();

                ChayTask(uc.DoiBaoCaoAsync("TongHopHocKy"));
                var tong = Assert.IsType<TongHopHocKy>(Assert.Single(grid.Rows.Cast<DataGridViewRow>()).DataBoundItem);
                Assert.Equal(env.MaHk, tong.MaHK);
                Assert.Equal((1L, 2, 45L, 6L), (tong.SoLop, tong.SoGiaoVien, tong.TietGiangChinh, tong.TietTroGiang));

                ChayTask(uc.DoiBaoCaoAsync("DoiChieuDinhMuc"));
                var dm = Assert.IsType<DoiChieuDinhMuc>(Assert.Single(grid.Rows.Cast<DataGridViewRow>()).DataBoundItem);
                Assert.Equal((env.MaGv1, env.MaHk, 45, 255), (dm.MaGV, dm.MaHK, dm.TongTiet, dm.ChenhLechDinhMuc));

                ChayTask(uc.DoiBaoCaoAsync("KhoiLuongGV"));
                var dong = Assert.IsType<BaoCaoKhoiLuongGv>(Assert.Single(grid.Rows.Cast<DataGridViewRow>()).DataBoundItem);
                Assert.Equal((env.MaGv1, 1, 45, 0), (dong.MaGV, dong.SoLop, dong.TietGiangChinh, dong.TietTroGiang));
            });
        }
        finally { DonDepMoiTruong3Cap(env); }
    }

    private static void ChonBoLocBaoCao(UcThongKe uc, string ten, string ma)
    {
        var cbo = (ComboBox)uc.Controls.Find(ten, true).Single();
        // Mở danh sách để nạp cả các mục mà ComboBox trì hoãn khởi tạo.
        typeof(ComboBox).GetMethod("OnDropDown", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(cbo, [EventArgs.Empty]);
        cbo.SelectedValue = ma;
        Assert.Equal(ma, cbo.SelectedValue);
    }

    [Fact]
    public void ThongKe_ChonHocKyBTrongKhiADangTai_KetQuaADenMuonKhongGhiDeB()
    {
        var admin = LayPhienAdminBatBuoc();
        GuiTestPaths.RunOnStaThread(() =>
        {
            var choA = new TaskCompletionSource<List<TongHopHocKy>>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var form = new Form();
            using var uc = new UcThongKe((_, ma, _) =>
                ma == "A" ? choA.Task : Task.FromResult<List<TongHopHocKy>>([DongHocKy("B")]));
            form.Controls.Add(uc);
            form.Show();
            ChayTask(uc.MoAsync(admin));
            var cbo = (ComboBox)uc.Controls.Find("cboLocHocKy", true).Single();
            ComboBoxTimKiemHelper.GanNguonNhanh(cbo, new List<LuaChonHocKy> { new("A", "Kỳ A"), new("B", "Kỳ B") },
                nameof(LuaChonHocKy.HienThi), nameof(LuaChonHocKy.MaHK), 0);
            var grid = (DataGridView)uc.Controls.Find("dgvBaoCao", true).Single();
            var truoc = uc.DoiBaoCaoAsync("TongHopHocKy");
            Assert.False(truoc.IsCompleted);
            cbo.SelectedValue = "B";
            ChayTask(uc.TaiTatCaAsync(false, true));
            Assert.Equal("B", Assert.IsType<TongHopHocKy>(grid.Rows[0].DataBoundItem).MaHK);
            choA.SetResult([DongHocKy("A")]);
            ChayTask(truoc);
            Assert.Equal("B", Assert.IsType<TongHopHocKy>(grid.Rows[0].DataBoundItem).MaHK);
        });
    }

    private static TongHopHocKy DongHocKy(string ma) => new(ma, ma, "2029-2030", 1, 0, 1, 45, 0, 0);
}
