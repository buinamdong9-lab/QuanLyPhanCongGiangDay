using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

[Collection("PerformanceSerial")]
public sealed partial class ActionFeedbackAndWorkflowTests
{
    private static readonly string[] ManHinhThaoTac =
    [
        "UcPhanCongGiangDay.cs",
        "UcLopHocPhan.cs",
        "UcLichGiangDay.cs",
        "UcGiaoVien.cs",
        "UcBoMon.cs",
        "UcMonHoc.cs",
        "UcNguoiDung.cs",
        "UcKhoa.cs",
        "UcHocKy.cs",
        "UcPhongHoc.cs",
        "UcLopChuyenNganh.cs"
    ];

    [Fact]
    public void TatCaManHinhThaoTac_DeuSuDungChuanPhanHoiKetQua_VaChonLaiDongSauLuu()
    {
        var errors = new List<string>();
        foreach (string file in ManHinhThaoTac)
        {
            string path = Path.Combine(GuiTestPaths.GuiDirectory, file);
            Assert.True(File.Exists(path), $"Không tìm thấy tệp màn hình {file}.");
            string src = File.ReadAllText(path);

            if (!src.Contains("UxDesktopHelper.BaoKetQuaThaoTac(", StringComparison.Ordinal))
                errors.Add($"{file}: thiếu gọi UxDesktopHelper.BaoKetQuaThaoTac(...) sau thao tác lưu/xóa/xử lý.");

            if (file is not ("UcPhanCongGiangDay.cs" or "UcLichGiangDay.cs")
                && !src.Contains("UxDesktopHelper.ChonDongTheoMa(", StringComparison.Ordinal))
                errors.Add($"{file}: thiếu gọi UxDesktopHelper.ChonDongTheoMa(...) để giữ sáng bản ghi vừa lưu.");
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void BieuTuongUngDungMta_DaNhungVaoExeVaGanChoTatCaForm()
    {
        string icoPath = Path.Combine(GuiTestPaths.ProjectDirectory, "Resources", "MTA_Logo.ico");
        Assert.True(File.Exists(icoPath), "Thiếu tệp biểu tượng ứng dụng Resources/MTA_Logo.ico.");

        byte[] icoBytes = File.ReadAllBytes(icoPath);
        Assert.True(icoBytes.Length > 22, "Tệp MTA_Logo.ico không hợp lệ.");
        Assert.Equal(1, BitConverter.ToUInt16(icoBytes, 2)); // Type = 1 (ICO)
        ushort frameCount = BitConverter.ToUInt16(icoBytes, 4);
        Assert.True(frameCount >= 5, $"MTA_Logo.ico cần nhiều kích thước DPI (>= 5), thực tế: {frameCount}.");

        string csprojPath = Path.Combine(GuiTestPaths.ProjectDirectory, "QuanLyPhanCongGiangDay.csproj");
        string csproj = File.ReadAllText(csprojPath);
        Assert.Contains("<ApplicationIcon>Resources\\MTA_Logo.ico</ApplicationIcon>", csproj, StringComparison.Ordinal);

        Icon? appIcon = AntdMilitaryDesignSystem.LayBieuTuongUngDung();
        Assert.NotNull(appIcon);

        GuiTestPaths.RunOnStaThread(() =>
        {
            Form[] forms =
            [
                new Form1(),
                new FrmMain(),
                new FrmDoiMatKhau(),
                new FrmPhanCongGiaoVien(),
                new FrmThemLichGiangDay()
            ];
            foreach (var form in forms)
            {
                using (form)
                {
                    Assert.True(form.ShowIcon, $"{form.GetType().Name} phải bật ShowIcon = true.");
                    Assert.Same(appIcon, form.Icon);
                }
            }

            // Xác nhận đóng các form không giải phóng nhầm icon dùng chung
            Assert.NotEqual(IntPtr.Zero, appIcon!.Handle);
        });
    }

    [Fact]
    public void UxDesktopHelper_BaoKetQuaThaoTacVaChonDongTheoMa_HienThiMauXanhVaGhiChuNgoaiBoLoc()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            bool cu = UxDesktopHelper.TatHopThoaiChoTest;
            UxDesktopHelper.TatHopThoaiChoTest = true;
            try
            {
                using var host = new Form();
                using var lbl = new Label();
                using var dgv = new DataGridView { AutoGenerateColumns = false };
                dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "c0", DataPropertyName = "Ma" });
                dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "c1", DataPropertyName = "Ten" });
                host.Controls.Add(lbl);
                host.Controls.Add(dgv);
                _ = host.Handle;
                _ = dgv.Handle;

                dgv.Rows.Add("M001", "Dòng 1");
                dgv.Rows.Add("M002", "Dòng 2");

                Assert.True(UxDesktopHelper.ChonDongTheoMa(dgv, "M002"));
                Assert.Equal("M002", dgv.CurrentRow?.Cells[0].Value?.ToString());
                Assert.False(UxDesktopHelper.ChonDongTheoMa(dgv, "M999"));

                UxDesktopHelper.BaoKetQuaThaoTac(
                    host,
                    lbl,
                    "Giao phân công thành công",
                    "Đã giao #999 cho LHP01.",
                    "Chi tiết kết quả #999.",
                    hienHopThoai: true,
                    timThaySauTai: false,
                    ghiChuNgoaiBoLoc: "Lớp đã chuyển sang \"Đủ tiết\" nên rời khỏi bộ lọc \"Chưa phân công\".");

                Assert.Equal(UxDesktopHelper.MauThanhCong, lbl.ForeColor);
                Assert.StartsWith("✔ ", lbl.Text, StringComparison.Ordinal);
                Assert.Contains("Đủ tiết", lbl.Text, StringComparison.Ordinal);
                Assert.NotNull(UxDesktopHelper.ThongBaoHopThoaiCuoi);
                Assert.Contains("Giao phân công thành công", UxDesktopHelper.ThongBaoHopThoaiCuoi, StringComparison.Ordinal);
                Assert.Contains("Lưu ý:", UxDesktopHelper.ThongBaoHopThoaiCuoi, StringComparison.Ordinal);
            }
            finally
            {
                UxDesktopHelper.TatHopThoaiChoTest = cu;
            }
        });
    }

    [Fact]
    public void LayPhienAdminBatBuoc_KhiChuoiKetNoiSqlLoi_PhaiNemLoiVaKhongDatAo()
    {
        string? chuoiCu = Environment.GetEnvironmentVariable("MTA_TMS_CONNECTION_STRING");
        try
        {
            Environment.SetEnvironmentVariable(
                "MTA_TMS_CONNECTION_STRING",
                @"Server=.\KHONG_TON_TAI_SQL_TEST;Database=PhanCongGiangDay;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1;Pooling=False");

            var ex = Assert.Throws<InvalidOperationException>(() => LayPhienAdminBatBuoc());
            Assert.Contains("Không thể kết nối SQL Server", ex.Message, StringComparison.Ordinal);
            Assert.NotNull(ex.InnerException);
        }
        finally
        {
            Environment.SetEnvironmentVariable("MTA_TMS_CONNECTION_STRING", chuoiCu);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PhanCongGiangDay_KhiLocChuaPhanCong_SauGiaoVanHienKetQuaOBuoc2VaThongBaoRoRang()
    {
        Phien admin = LayPhienAdminBatBuoc();

        var (maMh, maHk, maGv, soTietYc) = LayNguonThaoTacChoTest();
        string maLhp = "T" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
        int? maPcTao = null;

        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp, "Lớp test phản hồi PC", 50, "Đang mở", maMh, "", maHk, "", 0, 0), []);

            GuiTestPaths.RunOnStaThread(() =>
            {
                bool cu = UxDesktopHelper.TatHopThoaiChoTest;
                UxDesktopHelper.TatHopThoaiChoTest = true;
                var prevCtx = SynchronizationContext.Current;
                var wfCtx = new WindowsFormsSynchronizationContext();
                SynchronizationContext.SetSynchronizationContext(wfCtx);
                try
                {
                    using var uc = new UcPhanCongGiangDay { Size = new Size(1220, 820) };
                    MilitaryTheme.ChuanHoaTatCaBang(uc);
                    uc.CreateControl();
                    uc.PerformLayout();

                    ChayTask(uc.MoAsync(admin));

                    var txtTim = uc.Controls.Find("txtTim", true).OfType<TextBox>().Single();
                    var cboLocTt = uc.Controls.Find("cboLocTrangThai", true).OfType<ComboBox>().Single();
                    var btnTim = uc.Controls.Find("btnTim", true).OfType<Button>().Single();
                    var dgvLop = uc.Controls.Find("dgvLop", true).OfType<DataGridView>().Single();
                    var dgvPc = uc.Controls.Find("dgvPhanCong", true).OfType<DataGridView>().Single();
                    var lblTienDo = uc.Controls.Find("lblTienDo", true).OfType<Label>().Single();
                    var prgTienDo = uc.Controls.Find("prgTienDo", true).OfType<ProgressBar>().Single();
                    var lblBao = uc.Controls.Find("lblBao", true).OfType<Label>().Single();

                    txtTim.Text = maLhp;
                    cboLocTt.SelectedItem = "Chưa phân công";
                    btnTim.PerformClick();
                    DoiRanh(uc);

                    Assert.Equal(1, dgvLop.Rows.Count);
                    Assert.Equal(maLhp, dgvLop.Rows[0].Cells[0].Value?.ToString());

                    // Thực hiện giao đủ số tiết để lớp chuyển từ "Chưa phân công" -> "Đủ tiết" (rời khỏi bộ lọc hiện tại)
                    var kqTask = PhanCongBLL.Giao(admin, maLhp, maGv, "Giảng chính", soTietYc, DateTime.Today);
                    ChayTask(kqTask);
                    var kq = kqTask.GetAwaiter().GetResult();
                    maPcTao = kq.MaPC;

                    // Gọi lại TaiLop + HienThongBaoThanhCong đúng như luồng sau khi đóng FrmPhanCongGiaoVien
                    var taiLop = typeof(UcPhanCongGiangDay).GetMethod("TaiLop", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    var tReload = (Task<bool>)taiLop.Invoke(uc, [1L, maLhp, (int?)kq.MaPC])!;
                    ChayTask(tReload);
                    bool timThayTrongLuoi = tReload.GetAwaiter().GetResult();

                    var hienTb = typeof(UcPhanCongGiangDay).GetMethod("HienThongBaoThanhCong", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    hienTb.Invoke(uc, ["Giao phân công thành công", $"Đã giao phân công #{kq.MaPC} cho {maLhp}.", $"Đã giao phân công #{kq.MaPC} cho {maLhp}.", timThayTrongLuoi]);

                    // Xác nhận: Bước 1 không còn lớp này vì đã rời bộ lọc "Chưa phân công",
                    // NHƯNG Bước 2 VẪN hiển thị đầy đủ kết quả vừa phân công + tiến độ 100% + thông báo xanh rõ ràng!
                    Assert.False(timThayTrongLuoi);
                    Assert.Equal(0, dgvLop.Rows.Count);
                    Assert.Equal(1, dgvPc.Rows.Count);
                    var dongPc = Assert.IsType<PhanCong>(dgvPc.Rows[0].DataBoundItem);
                    Assert.Equal(kq.MaPC, dongPc.MaPC);
                    Assert.Equal("Đã duyệt", dongPc.TrangThai);
                    Assert.Contains(maLhp, lblTienDo.Text, StringComparison.Ordinal);
                    Assert.Contains("Đủ tiết", lblTienDo.Text, StringComparison.Ordinal);
                    Assert.Equal(100, prgTienDo.Value);
                    Assert.Equal(UxDesktopHelper.MauThanhCong, lblBao.ForeColor);
                    Assert.StartsWith("✔ ", lblBao.Text, StringComparison.Ordinal);
                    Assert.Contains("Chưa phân công", UxDesktopHelper.ThongBaoHopThoaiCuoi ?? "", StringComparison.Ordinal);
                    Assert.Contains("Bước 2", UxDesktopHelper.ThongBaoHopThoaiCuoi ?? "", StringComparison.Ordinal);
                }
                finally
                {
                    UxDesktopHelper.TatHopThoaiChoTest = cu;
                    SynchronizationContext.SetSynchronizationContext(prevCtx);
                    wfCtx.Dispose();
                }
            });
        }
        finally
        {
            DonDepLopVaPhanCongTest(maLhp, maPcTao);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task QuyTrinhPhanCong3Cap_CnbmDeXuat_TruongKhoaDuyetTuChoiDieuChinhHuy_ChinhXac()
    {
        Phien admin = LayPhienAdminBatBuoc();

        var env = await TaoMoiTruong3CapCoLapAsync(admin);
        string maLhp = "T3" + env.Tag + "A";
        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp, "Lớp test quy trình 3 cấp", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);

            // 1. CNBM đề xuất -> Chờ duyệt
            var kq1 = await PhanCongBLL.Giao(env.Cnbm, maLhp, env.MaGv1, "Giảng chính", 15, DateTime.Today);
            var ct1 = await PhanCongBLL.LayTheoLop(env.Cnbm, maLhp);
            var pc1 = Assert.Single(ct1!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal("Chờ duyệt", pc1.TrangThai);

            // 2. CNBM điều chỉnh đề xuất Chờ duyệt -> Thành công
            await PhanCongBLL.CapNhat(env.Cnbm, pc1, env.MaGv1, "Giảng chính", 20, DateTime.Today);
            var ct2 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc2 = Assert.Single(ct2!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal(20, pc2.SoTietPhanCong);

            // 3. Trưởng khoa từ chối kèm lý do -> Từ chối
            await PhanCongBLL.TuChoi(env.TruongKhoa, pc2, "Cân đối lại giờ giảng");
            var ct3 = await PhanCongBLL.LayTheoLop(env.Cnbm, maLhp);
            var pc3 = Assert.Single(ct3!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal("Từ chối", pc3.TrangThai);
            Assert.Equal("Cân đối lại giờ giảng", pc3.LyDoTuChoi);

            // 4. CNBM gửi đề xuất mới -> Trưởng khoa duyệt -> Đã duyệt
            var kq4 = await PhanCongBLL.Giao(env.Cnbm, maLhp, env.MaGv1, "Giảng chính", 30, DateTime.Today);
            var ct4 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc4 = Assert.Single(ct4!.DanhSach, p => p.MaPC == kq4.MaPC);
            await PhanCongBLL.Duyet(env.TruongKhoa, pc4);

            var ct5 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc5 = Assert.Single(ct5!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal("Đã duyệt", pc5.TrangThai);

            // 5. CNBM bị chặn sửa/hủy phân công Đã duyệt; Trưởng khoa sửa và hủy trực tiếp thành công
            await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.CapNhat(env.Cnbm, pc5, env.MaGv1, "Giảng chính", 25, DateTime.Today));
            await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.Huy(env.Cnbm, pc5));

            await PhanCongBLL.CapNhat(env.TruongKhoa, pc5, env.MaGv1, "Giảng chính", 25, DateTime.Today);
            var ct6 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc6 = Assert.Single(ct6!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal(25, pc6.SoTietPhanCong);

            await PhanCongBLL.Huy(env.TruongKhoa, pc6);
            var ct7 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc7 = Assert.Single(ct7!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal("Đã hủy", pc7.TrangThai);

            // 6. Trưởng khoa giao phân công trực tiếp -> Đã duyệt ngay lập tức
            var kq8 = await PhanCongBLL.Giao(env.TruongKhoa, maLhp, env.MaGv1, "Giảng chính", 30, DateTime.Today);
            var ct8 = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhp);
            var pc8 = Assert.Single(ct8!.DanhSach, p => p.MaPC == kq8.MaPC);
            Assert.Equal("Đã duyệt", pc8.TrangThai);
        }
        finally
        {
            DonDepMoiTruong3Cap(env);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PhanCong_TrungGioKhiDuyetHoacGiaoVaoLopDaCoLichChung_PhaiBiChan()
    {
        Phien admin = LayPhienAdminBatBuoc();

        var env = await TaoMoiTruong3CapCoLapAsync(admin);
        string maLhpA = "TC" + env.Tag + "A";
        string maLhpB = "TC" + env.Tag + "B";
        DateTime ngayTrung = new(2029, 10, 15);

        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhpA, "Lớp A có lịch chung", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhpB, "Lớp B trùng giờ GV2", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);

            // Lớp A: GV1 giảng chính (15 tiết) + buổi lịch CHUNG (MaPC = null), tiết 4-6 tại phòng A
            await PhanCongBLL.Giao(admin, maLhpA, env.MaGv1, "Giảng chính", 15, DateTime.Today);
            int maLichChungA = await LichBLL.Them(admin, maLhpA, env.MaPhongA, ngayTrung, 4, 6, "Bình thường", null, null);
            Assert.True(maLichChungA > 0);

            // Lớp B: GV2 giảng chính (15 tiết) + buổi lịch riêng tiết 5-7 tại phòng B (chồng tiết 5-6 với Lớp A)
            var pcB = await PhanCongBLL.Giao(admin, maLhpB, env.MaGv2, "Giảng chính", 15, DateTime.Today);
            int maLichB = await LichBLL.Them(admin, maLhpB, env.MaPhongB, ngayTrung, 5, 7, "Bình thường", env.MaGv2, pcB.MaPC);
            Assert.True(maLichB > 0);

            // 1. Luồng giao trực tiếp (sp_PhanCongGiangDay): Trưởng khoa giao trực tiếp GV2 vào Lớp A PHẢI bị chặn (SQL 51005)
            var exGiao = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                PhanCongBLL.Giao(env.TruongKhoa, maLhpA, env.MaGv2, "Trợ giảng", 15, DateTime.Today));
            Assert.Contains("trùng", exGiao.Message, StringComparison.OrdinalIgnoreCase);

            // 2. Luồng điều chỉnh (sp_CapNhatPhanCong): GV3 rảnh được giao thành công, nhưng đổi GV3 -> GV2 PHẢI bị chặn (SQL 51005)
            var kqGv3 = await PhanCongBLL.Giao(admin, maLhpA, env.MaGv3, "Giảng chính", 15, DateTime.Today);
            var ctGv3 = await PhanCongBLL.LayTheoLop(admin, maLhpA);
            var pcGv3 = Assert.Single(ctGv3!.DanhSach, p => p.MaPC == kqGv3.MaPC);
            Assert.Equal("Đã duyệt", pcGv3.TrangThai);

            var exCapNhat = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                PhanCongBLL.CapNhat(admin, pcGv3, env.MaGv2, "Giảng chính", 15, DateTime.Today));
            Assert.Contains("trùng", exCapNhat.Message, StringComparison.OrdinalIgnoreCase);

            // 3. Luồng duyệt (sp_PhanCong_Duyet): CNBM đề xuất GV2 vào Lớp A -> Trưởng khoa duyệt PHẢI bị chặn (SQL 51005)
            var kqDeXuat = await PhanCongBLL.Giao(env.Cnbm, maLhpA, env.MaGv2, "Trợ giảng", 15, DateTime.Today);
            var ctDeXuat = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhpA);
            var pcDeXuat = Assert.Single(ctDeXuat!.DanhSach, p => p.MaPC == kqDeXuat.MaPC);
            Assert.Equal("Chờ duyệt", pcDeXuat.TrangThai);

            var exDuyet = await Assert.ThrowsAsync<InvalidOperationException>(() => PhanCongBLL.Duyet(env.TruongKhoa, pcDeXuat));
            Assert.Contains("trùng", exDuyet.Message, StringComparison.OrdinalIgnoreCase);

            var ctSauChan = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhpA);
            Assert.Equal("Chờ duyệt", Assert.Single(ctSauChan!.DanhSach, p => p.MaPC == kqDeXuat.MaPC).TrangThai);

            // 4. Đối chứng dương tính: khi hủy buổi trùng của Lớp B sang "Nghỉ", duyệt GV2 vào Lớp A PHẢI thành công
            var buoiB = await LichBLL.LayTheoMa(admin, maLichB);
            Assert.NotNull(buoiB);
            await LichBLL.Huy(admin, buoiB!);

            await PhanCongBLL.Duyet(env.TruongKhoa, pcDeXuat);
            var ctSauDuyet = await PhanCongBLL.LayTheoLop(env.TruongKhoa, maLhpA);
            Assert.Equal("Đã duyệt", Assert.Single(ctSauDuyet!.DanhSach, p => p.MaPC == kqDeXuat.MaPC).TrangThai);
        }
        finally
        {
            DonDepMoiTruong3Cap(env);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task PhanCongVaLich_HaiPhienDongThoiDuyetVaXepLich_ChiMotPhienThanhCongVaKhongTrungGio()
    {
        Phien admin = LayPhienAdminBatBuoc();
        var env = await TaoMoiTruong3CapCoLapAsync(admin);

        try
        {
            // Kịch bản A (5 vòng đồng bộ trên cùng lớp):
            // Phiên 1 (Trưởng khoa) duyệt GV2 vào LhpA ĐỒNG THỜI Phiên 2 (Admin) xếp lịch chung (MaPC=NULL, tiết 4-6) cho LhpA,
            // trong khi GV2 đã dạy LhpB (tiết 5-7) cùng ngày. Cả hai tranh khóa LOPHOCPHAN -> GIAOVIEN: chỉ đúng 1 phiên được thành công.
            for (int i = 0; i < 5; i++)
            {
                DateTime ngay = new DateTime(2029, 10, 1).AddDays(i);
                string lhpA = $"CA{env.Tag}{i}A";
                string lhpB = $"CA{env.Tag}{i}B";

                await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(lhpA, $"Lớp đồng thời A{i}", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
                await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(lhpB, $"Lớp đồng thời B{i}", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);

                await PhanCongBLL.Giao(admin, lhpA, env.MaGv1, "Giảng chính", 15, DateTime.Today);
                var pcB = await PhanCongBLL.Giao(admin, lhpB, env.MaGv2, "Giảng chính", 15, DateTime.Today);
                await LichBLL.Them(admin, lhpB, env.MaPhongB, ngay, 5, 7, "Bình thường", env.MaGv2, pcB.MaPC);

                var kqDeXuat = await PhanCongBLL.Giao(env.Cnbm, lhpA, env.MaGv2, "Trợ giảng", 15, DateTime.Today);
                var pcDeXuat = Assert.Single((await PhanCongBLL.LayTheoLop(env.TruongKhoa, lhpA))!.DanhSach, p => p.MaPC == kqDeXuat.MaPC);

                var (loiDuyet, loiLich) = await ChayHaiPhienDongThoiAsync(
                    () => PhanCongBLL.Duyet(env.TruongKhoa, pcDeXuat),
                    async () => _ = await LichBLL.Them(admin, lhpA, env.MaPhongA, ngay, 4, 6, "Bình thường", null, null));

                KiemTraKetQuaDongThoi($"Kịch bản A vòng {i + 1}", loiDuyet, loiLich);
            }

            // Kịch bản B (3 vòng đồng bộ khác lớp, cùng giáo viên GV2):
            // LhpC đã có lịch chung tiết 4-6; LhpD đã duyệt GV2 nhưng chưa có lịch.
            // Phiên 1 duyệt GV2 vào LhpC ĐỒNG THỜI Phiên 2 xếp lịch tiết 5-7 cho GV2 ở LhpD.
            // Cả hai cùng khóa GIAOVIEN(GV2) bằng (UPDLOCK, HOLDLOCK): không deadlock và chỉ đúng 1 phiên thành công.
            for (int i = 0; i < 3; i++)
            {
                DateTime ngay = new DateTime(2029, 11, 1).AddDays(i);
                string lhpC = $"CB{env.Tag}{i}C";
                string lhpD = $"CB{env.Tag}{i}D";

                await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(lhpC, $"Lớp đồng thời C{i}", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
                await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(lhpD, $"Lớp đồng thời D{i}", 45, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);

                await PhanCongBLL.Giao(admin, lhpC, env.MaGv1, "Giảng chính", 15, DateTime.Today);
                await LichBLL.Them(admin, lhpC, env.MaPhongA, ngay, 4, 6, "Bình thường", null, null);
                var pcD = await PhanCongBLL.Giao(admin, lhpD, env.MaGv2, "Giảng chính", 15, DateTime.Today);

                var kqDeXuatC = await PhanCongBLL.Giao(env.Cnbm, lhpC, env.MaGv2, "Trợ giảng", 15, DateTime.Today);
                var pcDeXuatC = Assert.Single((await PhanCongBLL.LayTheoLop(env.TruongKhoa, lhpC))!.DanhSach, p => p.MaPC == kqDeXuatC.MaPC);

                var (loiDuyet, loiLich) = await ChayHaiPhienDongThoiAsync(
                    () => PhanCongBLL.Duyet(env.TruongKhoa, pcDeXuatC),
                    async () => _ = await LichBLL.Them(admin, lhpD, env.MaPhongB, ngay, 5, 7, "Bình thường", env.MaGv2, pcD.MaPC));

                KiemTraKetQuaDongThoi($"Kịch bản B vòng {i + 1}", loiDuyet, loiLich);
            }

            // Kiểm chứng hậu điều kiện ngay trên dữ liệu đã commit trong SQL Server: 0 cặp buổi trùng giờ của GV2
            using var conn = DuLieu.TaoKetNoi();
            await conn.OpenAsync();
            using var cmdCheck = new SqlCommand("""
                SELECT COUNT(*)
                FROM dbo.LICHGIANGDAY AS l1
                JOIN dbo.LOPHOCPHAN AS hp1 ON hp1.MaLHP = l1.MaLHP
                JOIN dbo.LICHGIANGDAY AS l2
                  ON l2.MaLich > l1.MaLich
                 AND l2.MaLHP <> l1.MaLHP
                 AND l2.NgayHoc = l1.NgayHoc
                 AND l2.TrangThai <> N'Nghỉ'
                 AND l1.TietBatDau <= l2.TietKetThuc
                 AND l2.TietBatDau <= l1.TietKetThuc
                WHERE hp1.MaHK = @hk
                  AND l1.TrangThai <> N'Nghỉ'
                  AND EXISTS (
                      SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc1
                      WHERE pc1.MaGV = @gv AND pc1.TrangThai = N'Đã duyệt'
                        AND ((l1.MaPC IS NOT NULL AND pc1.MaPC = l1.MaPC) OR (l1.MaPC IS NULL AND pc1.MaLHP = l1.MaLHP)))
                  AND EXISTS (
                      SELECT 1 FROM dbo.PHANCONGGIANGDAY AS pc2
                      WHERE pc2.MaGV = @gv AND pc2.TrangThai = N'Đã duyệt'
                        AND ((l2.MaPC IS NOT NULL AND pc2.MaPC = l2.MaPC) OR (l2.MaPC IS NULL AND pc2.MaLHP = l2.MaLHP)));
                """, conn);
            cmdCheck.Parameters.AddWithValue("@hk", env.MaHk);
            cmdCheck.Parameters.AddWithValue("@gv", env.MaGv2);
            int soCapTrung = Convert.ToInt32(await cmdCheck.ExecuteScalarAsync());
            Assert.Equal(0, soCapTrung);
        }
        finally
        {
            DonDepMoiTruong3Cap(env);
        }
    }

    private static async Task<(Exception? Loi1, Exception? Loi2)> ChayHaiPhienDongThoiAsync(
        Func<Task> tacVu1, Func<Task> tacVu2)
    {
        using var sanSang = new CountdownEvent(2);
        using var batDau = new ManualResetEventSlim(false);

        Task<Exception?> t1 = Task.Run(async () =>
        {
            sanSang.Signal();
            batDau.Wait();
            try { await tacVu1(); return null; }
            catch (Exception ex) { return ex; }
        });

        Task<Exception?> t2 = Task.Run(async () =>
        {
            sanSang.Signal();
            batDau.Wait();
            try { await tacVu2(); return null; }
            catch (Exception ex) { return ex; }
        });

        Assert.True(sanSang.Wait(TimeSpan.FromSeconds(5)), "Hai luồng kiểm thử đồng thời không sẵn sàng kịp thời.");
        batDau.Set();
        Exception?[] kq = await Task.WhenAll(t1, t2);
        return (kq[0], kq[1]);
    }

    private static void KiemTraKetQuaDongThoi(string nhan, Exception? loiDuyet, Exception? loiLich)
    {
        int soThanhCong = (loiDuyet == null ? 1 : 0) + (loiLich == null ? 1 : 0);
        Assert.True(
            soThanhCong == 1,
            $"{nhan}: kỳ vọng đúng 1 phiên thành công và 1 phiên bị chặn trùng giờ, thực tế thành công={soThanhCong}. " +
            $"LoiDuyet={loiDuyet?.GetType().Name}: {loiDuyet?.Message} | LoiLich={loiLich?.GetType().Name}: {loiLich?.Message}");

        Exception loiChan = loiDuyet ?? loiLich!;
        Assert.IsType<InvalidOperationException>(loiChan);
        Assert.Contains("trùng", loiChan.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ThaoTacDanhMuc_KhoaBoMonMonHocGiaoVienLopHocPhanPhongHocKyLcn_ThemSuaXoaVaLocBoMon_ChinhXac()
    {
        Phien admin = LayPhienAdminBatBuoc();

        string tag = Guid.NewGuid().ToString("N")[..5].ToUpperInvariant();
        string maKhoa = "TK" + tag;
        string maBm = "TBM" + tag;
        string maMh = "TMH" + tag;
        string maGv = "TGV" + tag;
        string maHk = "THK" + tag;
        string maPhong = "TPH" + tag;
        string maLcn = "TLC" + tag;
        string maLhp = "TLHP" + tag;

        try
        {
            // Khoa: Thêm -> Sửa
            var khMoi = new Khoa(maKhoa, "Khoa Test " + tag, "0243111222", $"kh{tag.ToLowerInvariant()}@mta.edu.vn");
            await KhoaBLL.Luu(admin, null, khMoi);
            var khTrang = await KhoaBLL.LayTrang(admin, maKhoa, 1, 20);
            var khGoc = Assert.Single(khTrang.DanhSach, x => x.MaKhoa == maKhoa);
            await KhoaBLL.Luu(admin, khGoc, khGoc with { TenKhoa = "Khoa Test Đã Sửa " + tag });

            // Bộ môn: Thêm -> Sửa
            var bmMoi = new BoMon(maBm, "Bộ môn Test " + tag, "0243222333", $"bm{tag.ToLowerInvariant()}@mta.edu.vn", maKhoa, "");
            await BoMonBLL.Luu(admin, null, bmMoi);
            var bmTrang = await BoMonBLL.LayTrang(admin, maBm, maKhoa, 1, 20);
            var bmGoc = Assert.Single(bmTrang.DanhSach, x => x.MaBM == maBm);
            await BoMonBLL.Luu(admin, bmGoc, bmGoc with { TenBM = "Bộ môn Test Đã Sửa " + tag });

            // Môn học: Thêm -> Sửa
            var mhMoi = new MonHoc(maMh, "Môn Test " + tag, 3, 30, 15, maBm, "", 45);
            await MonHocBLL.Luu(admin, null, mhMoi);
            var mhTrang = await MonHocBLL.LayTrang(admin, maMh, maBm, 1, 20);
            var mhGoc = Assert.Single(mhTrang.DanhSach, x => x.MaMH == maMh);
            await MonHocBLL.Luu(admin, mhGoc, mhGoc with { TenMH = "Môn Test Đã Sửa " + tag });

            // Giáo viên: Thêm -> Sửa
            var gvMoi = new GiaoVien(maGv, "Giảng viên Test " + tag, new DateTime(1990, 5, 10), "Nam", "Thạc sĩ",
                $"gv{tag.ToLowerInvariant()}@mta.edu.vn", "0912345678", "Đang giảng dạy", 270, maBm, "");
            await GiaoVienBLL.Luu(admin, null, gvMoi);
            var gvTrang = await GiaoVienBLL.LayTrang(admin, maGv, maBm, "Đang giảng dạy", 1, 20);
            var gvGoc = Assert.Single(gvTrang.DanhSach, x => x.MaGV == maGv);
            await GiaoVienBLL.Luu(admin, gvGoc, gvGoc with { TrangThai = "Tạm nghỉ" });

            // Học kỳ & Phòng học & Lớp chuyên ngành: Thêm -> Sửa
            var hkMoi = new HocKy(maHk, "Học kỳ Test " + tag, "2028-2029", new DateTime(2028, 9, 1), new DateTime(2028, 12, 31));
            await HocKyBLL.Luu(admin, null, hkMoi);
            var hkGoc = Assert.Single((await HocKyBLL.LayTrang(admin, maHk, 1, 20)).DanhSach, x => x.MaHK == maHk);
            await HocKyBLL.Luu(admin, hkGoc, hkGoc with { TenHK = "Học kỳ Test Sửa " + tag });

            var phMoi = new PhongHoc(maPhong, "Phòng Test " + tag, 60, "T1", "Lý thuyết");
            await PhongHocBLL.Luu(admin, null, phMoi);
            var phGoc = Assert.Single((await PhongHocBLL.LayTrang(admin, maPhong, null, 1, 20)).DanhSach, x => x.MaPhong == maPhong);
            await PhongHocBLL.Luu(admin, phGoc, phGoc with { SucChua = 70 });

            var lcnMoi = new LopChuyenNganh(maLcn, "Lớp CN Test " + tag, "K66", 35, maBm, "");
            await LopChuyenNganhBLL.Luu(admin, null, lcnMoi);
            var lcnGoc = Assert.Single((await LopChuyenNganhBLL.LayTrang(admin, maLcn, maBm, 1, 20)).DanhSach, x => x.MaLCN == maLcn);
            await LopChuyenNganhBLL.Luu(admin, lcnGoc, lcnGoc with { SiSo = 40 });
            lcnGoc = Assert.Single((await LopChuyenNganhBLL.LayTrang(admin, maLcn, maBm, 1, 20)).DanhSach, x => x.MaLCN == maLcn);

            // Lớp học phần: Thêm kèm ghép LCN -> kiểm tra hiển thị Bộ môn & Khoa + lọc theo MaBM -> Sửa -> Xóa
            var lhpMoi = new LopHocPhan(maLhp, "Lớp HP Test " + tag, 50, "Đang mở", maMh, "", maHk, "", 0, 0);
            await LopHocPhanBLL.Luu(admin, null, lhpMoi, [lcnGoc]);

            var lhpTrang = await LopHocPhanBLL.LayTrang(admin, maLhp, maHk, null, "Đang mở", 1, 20, maBm);
            var lhpTim = Assert.Single(lhpTrang.DanhSach, x => x.MaLHP == maLhp);
            Assert.Equal(maBm, lhpTim.MaBM);
            Assert.Contains("Bộ môn Test Đã Sửa", lhpTim.TenBM, StringComparison.Ordinal);
            Assert.Contains("Khoa Test Đã Sửa", lhpTim.TenKhoa, StringComparison.Ordinal);
            Assert.Equal(40, lhpTim.TongSiSoGhep);

            var lhpCt = await LopHocPhanBLL.LayTheoMa(admin, maLhp);
            Assert.NotNull(lhpCt);
            await LopHocPhanBLL.Luu(admin, lhpCt, lhpCt!.Lop with { TrangThai = "Đã đóng" }, lhpCt.DaGhep);

            // Xóa sạch theo thứ tự ngược khóa ngoại qua chính BLL
            var lhpCuoi = await LopHocPhanBLL.LayTheoMa(admin, maLhp);
            await LopHocPhanBLL.Xoa(admin, lhpCuoi!);
            await LopChuyenNganhBLL.Xoa(admin, lcnGoc);
            await PhongHocBLL.Xoa(admin, Assert.Single((await PhongHocBLL.LayTrang(admin, maPhong, null, 1, 20)).DanhSach, x => x.MaPhong == maPhong));
            await HocKyBLL.Xoa(admin, Assert.Single((await HocKyBLL.LayTrang(admin, maHk, 1, 20)).DanhSach, x => x.MaHK == maHk));
            await GiaoVienBLL.Xoa(admin, Assert.Single((await GiaoVienBLL.LayTrang(admin, maGv, maBm, null, 1, 20)).DanhSach, x => x.MaGV == maGv));
            await MonHocBLL.Xoa(admin, Assert.Single((await MonHocBLL.LayTrang(admin, maMh, maBm, 1, 20)).DanhSach, x => x.MaMH == maMh));
            await BoMonBLL.Xoa(admin, Assert.Single((await BoMonBLL.LayTrang(admin, maBm, maKhoa, 1, 20)).DanhSach, x => x.MaBM == maBm));
            await KhoaBLL.Xoa(admin, Assert.Single((await KhoaBLL.LayTrang(admin, maKhoa, 1, 20)).DanhSach, x => x.MaKhoa == maKhoa));
        }
        finally
        {
            DonDepDanhMucTest(maLhp, maLcn, maPhong, maHk, maGv, maMh, maBm, maKhoa);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ThaoTacLichGiangDay_ThemSuaHuyVaChongTrungPhong_ChinhXac()
    {
        Phien admin = LayPhienAdminBatBuoc();

        var env = await TaoMoiTruong3CapCoLapAsync(admin);
        DateTime ngayTrongHk = new(2029, 10, 20);
        string maLhp = "TL" + env.Tag + "A";
        string maLhp2 = "TL" + env.Tag + "B";
        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp, "Lớp test lịch 1", 30, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp2, "Lớp test lịch 2", 30, "Đang mở", env.MaMh, "", env.MaHk, "", 0, 0), []);
            var pc1 = await PhanCongBLL.Giao(admin, maLhp, env.MaGv1, "Giảng chính", 30, DateTime.Today);
            var pc2 = await PhanCongBLL.Giao(admin, maLhp2, env.MaGv1, "Giảng chính", 30, DateTime.Today);

            // 1. Admin thêm buổi học thành công
            int maLich = await LichBLL.Them(admin, maLhp, env.MaPhongA, ngayTrongHk, 10, 12, "Bình thường", env.MaGv1, pc1.MaPC);
            Assert.True(maLich > 0);

            // 2. Chống trùng phòng / giáo viên khi xếp chồng cùng khung tiết
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                LichBLL.Them(admin, maLhp2, env.MaPhongA, ngayTrongHk, 11, 12, "Bình thường", env.MaGv1, pc2.MaPC));

            // 3. Trưởng khoa được Sửa buổi học thuộc khoa mình, nhưng bị chặn Thêm mới & Hủy buổi
            var buoiGoc = await LichBLL.LayTheoMa(env.TruongKhoa, maLich);
            Assert.NotNull(buoiGoc);
            await LichBLL.Sua(env.TruongKhoa, buoiGoc!, maLhp, env.MaPhongA, ngayTrongHk, 10, 11, "Đã học", env.MaGv1, pc1.MaPC);
            var buoiSauSua = await LichBLL.LayTheoMa(admin, maLich);
            Assert.Equal("Đã học", buoiSauSua!.TrangThai);
            Assert.Equal((byte)11, buoiSauSua.TietKetThuc);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                LichBLL.Them(env.TruongKhoa, maLhp, env.MaPhongA, ngayTrongHk, 7, 9, "Bình thường", env.MaGv1, pc1.MaPC));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LichBLL.Huy(env.TruongKhoa, buoiSauSua));

            // 4. Admin hủy buổi học -> Nghỉ
            await LichBLL.Huy(admin, buoiSauSua);
            var buoiSauHuy = await LichBLL.LayTheoMa(admin, maLich);
            Assert.Equal("Nghỉ", buoiSauHuy!.TrangThai);
        }
        finally
        {
            DonDepMoiTruong3Cap(env);
        }
    }

    [Fact]
    public void ThoiKhoaBieu_TaiLaiSauLoiKetNoi_NapDuBayBoLocVaLocDungPhong()
    {
        var admin = LayPhienAdminBatBuoc();
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var form = new Form();
            using var uc = new UcThoiKhoaBieu();
            form.Controls.Add(uc);
            form.Show();
            var ngay = (DateTimePicker)uc.Controls.Find("dtpNgay", true).Single();
            ngay.Value = new DateTime(2026, 12, 3);
            var cu = Environment.GetEnvironmentVariable("MTA_TMS_CONNECTION_STRING");
            try
            {
                Environment.SetEnvironmentVariable("MTA_TMS_CONNECTION_STRING", "InvalidKeyword=1");
                ChayTask(uc.MoAsync(admin));
            }
            finally { Environment.SetEnvironmentVariable("MTA_TMS_CONNECTION_STRING", cu); }
            var phong = (ComboBox)uc.Controls.Find("cboLocPhong", true).Single();
            Assert.Empty(phong.Items.Cast<object>());
            var apDung = (Button)uc.Controls.Find("btnApDung", true).Single();
            apDung.PerformClick();
            ChoTaiLich(uc);
            foreach (var ten in new[] { "cboLocHocKy", "cboLocKhoaHoc", "cboLocGiaoVien", "cboLocPhong",
                "cboLocLhp", "cboLocLcn", "cboCaMau" })
            {
                var cbo = (ComboBox)uc.Controls.Find(ten, true).Single();
                Assert.True(cbo.Items.Count > 0 && cbo.Text.Length > 0, ten);
            }
            phong.SelectedValue = "C301";
            Assert.Equal("C301", phong.SelectedValue);
            apDung.PerformClick();
            ChoTaiLich(uc);
            uc.XemDanhSach(true);
            var bang = (DataGridView)uc.Controls.Find("dgvLich", true).Single();
            var lich = Assert.IsType<List<BuoiThoiKhoaBieu>>(bang.DataSource);
            Assert.NotEmpty(lich);
            Assert.All(lich, b => Assert.Equal("C301", b.MaPhong));
        });
    }

    private static void ChoTaiLich(UcThoiKhoaBieu uc)
    {
        var gio = System.Diagnostics.Stopwatch.StartNew();
        while (uc.UseWaitCursor && gio.Elapsed < TimeSpan.FromSeconds(40))
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }
        Assert.False(uc.UseWaitCursor);
    }

    private static void ChayTask(Task task)
    {
        while (!task.IsCompleted)
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }
        task.GetAwaiter().GetResult();
    }

    private static void DoiRanh(UcPhanCongGiangDay uc)
    {
        var fBan = typeof(UcPhanCongGiangDay).GetField("_ban", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < 5000)
        {
            Application.DoEvents();
            if (!(bool)fBan.GetValue(uc)!)
            {
                Thread.Sleep(30);
                Application.DoEvents();
                if (!(bool)fBan.GetValue(uc)!) break;
            }
            Thread.Sleep(5);
        }
    }

    private sealed record MoiTruong3Cap(
        string Tag,
        string MaKhoa,
        string MaBm,
        string MaMh,
        string MaHk,
        string MaPhongA,
        string MaPhongB,
        string MaGvTk,
        string MaGvCnbm,
        string MaGv1,
        string MaGv2,
        string MaGv3,
        Phien TruongKhoa,
        Phien Cnbm);

    private static Phien LayPhienAdminBatBuoc()
    {
        SqlConnection conn = DuLieu.TaoKetNoi();
        try
        {
            conn.Open();
        }
        catch (Exception ex)
        {
            conn.Dispose();
            throw new InvalidOperationException(
                $"Không thể kết nối SQL Server để chạy kiểm thử tích hợp ({ex.Message}). Hãy bảo đảm SQL Server đang chạy và chuỗi kết nối hợp lệ.",
                ex);
        }

        using (conn)
        using (var cmd = new SqlCommand(
            "SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' ORDER BY MaND;",
            conn))
        using (var r = cmd.ExecuteReader())
        {
            Assert.True(r.Read(), "SQL Server đang kết nối nhưng không có tài khoản Admin hoạt động trong dbo.NGUOIDUNG.");
            return new Phien(r.GetString(0), r.GetString(1), r.GetString(2));
        }
    }

    private static async Task<MoiTruong3Cap> TaoMoiTruong3CapCoLapAsync(Phien admin)
    {
        const string hashMacDinh = "$2a$11$mtCgmhx4AyL3zHyi4r2YK.LUTbC76Q6IITvw.qfPpZ06nEfH9Rsh6";
        string tag = Guid.NewGuid().ToString("N")[..5].ToUpperInvariant();
        string lower = tag.ToLowerInvariant();
        string maKhoa = "K3" + tag;
        string maBm = "BM3" + tag;
        string maMh = "MH3" + tag;
        string maHk = "HK3" + tag;
        string maPhongA = "P3A" + tag;
        string maPhongB = "P3B" + tag;
        string maGvTk = "GT" + tag;
        string maGvCnbm = "GC" + tag;
        string maGv1 = "G1" + tag;
        string maGv2 = "G2" + tag;
        string maGv3 = "G3" + tag;
        string maNdTk = "NT" + tag;
        string maNdCnbm = "NC" + tag;
        string userTk = "tk." + lower;
        string userCnbm = "cnbm." + lower;

        await KhoaBLL.Luu(admin, null, new Khoa(maKhoa, "Khoa Test 3C " + tag, "0243000111", $"k3{lower}@mta.edu.vn"));
        await BoMonBLL.Luu(admin, null, new BoMon(maBm, "Bộ môn Test 3C " + tag, "0243000222", $"bm3{lower}@mta.edu.vn", maKhoa, ""));
        await MonHocBLL.Luu(admin, null, new MonHoc(maMh, "Môn Test 3C " + tag, 3, 30, 15, maBm, "", 45));
        await HocKyBLL.Luu(admin, null, new HocKy(maHk, "Học kỳ 3C " + tag, "2029-2030", new DateTime(2029, 9, 1), new DateTime(2029, 12, 31)));
        await PhongHocBLL.Luu(admin, null, new PhongHoc(maPhongA, "Phòng 3C A " + tag, 60, "T3", "Lý thuyết"));
        await PhongHocBLL.Luu(admin, null, new PhongHoc(maPhongB, "Phòng 3C B " + tag, 60, "T3", "Lý thuyết"));

        await GiaoVienBLL.Luu(admin, null, new GiaoVien(maGvTk, "Trưởng khoa Test " + tag, new DateTime(1980, 1, 10), "Nam", "Tiến sĩ", $"gt{lower}@mta.edu.vn", "0911000001", "Đang giảng dạy", 270, maBm, ""));
        await GiaoVienBLL.Luu(admin, null, new GiaoVien(maGvCnbm, "CNBM Test " + tag, new DateTime(1983, 2, 12), "Nữ", "Tiến sĩ", $"gc{lower}@mta.edu.vn", "0911000002", "Đang giảng dạy", 270, maBm, ""));
        await GiaoVienBLL.Luu(admin, null, new GiaoVien(maGv1, "Giảng viên 1 Test " + tag, new DateTime(1988, 3, 15), "Nam", "Thạc sĩ", $"g1{lower}@mta.edu.vn", "0911000003", "Đang giảng dạy", 300, maBm, ""));
        await GiaoVienBLL.Luu(admin, null, new GiaoVien(maGv2, "Giảng viên 2 Test " + tag, new DateTime(1990, 4, 20), "Nữ", "Thạc sĩ", $"g2{lower}@mta.edu.vn", "0911000004", "Đang giảng dạy", 300, maBm, ""));
        await GiaoVienBLL.Luu(admin, null, new GiaoVien(maGv3, "Giảng viên 3 Test " + tag, new DateTime(1991, 5, 25), "Nam", "Thạc sĩ", $"g3{lower}@mta.edu.vn", "0911000005", "Đang giảng dạy", 300, maBm, ""));

        using (var conn = DuLieu.TaoKetNoi())
        {
            await conn.OpenAsync();
            using var cmd = new SqlCommand("""
                INSERT INTO dbo.NGUOIDUNG (MaND, TenDangNhap, MatKhau, VaiTro, TrangThai, NgayTao, MaGV)
                VALUES
                    (@ndTk,   @uTk,   @hash, N'Trưởng khoa',      N'Hoạt động', GETDATE(), @gvTk),
                    (@ndCnbm, @uCnbm, @hash, N'Chủ nhiệm bộ môn', N'Hoạt động', GETDATE(), @gvCnbm);
                """, conn);
            cmd.Parameters.AddWithValue("@ndTk", maNdTk);
            cmd.Parameters.AddWithValue("@uTk", userTk);
            cmd.Parameters.AddWithValue("@ndCnbm", maNdCnbm);
            cmd.Parameters.AddWithValue("@uCnbm", userCnbm);
            cmd.Parameters.AddWithValue("@hash", hashMacDinh);
            cmd.Parameters.AddWithValue("@gvTk", maGvTk);
            cmd.Parameters.AddWithValue("@gvCnbm", maGvCnbm);
            await cmd.ExecuteNonQueryAsync();
        }

        return new MoiTruong3Cap(
            tag, maKhoa, maBm, maMh, maHk, maPhongA, maPhongB,
            maGvTk, maGvCnbm, maGv1, maGv2, maGv3,
            new Phien(maNdTk, userTk, "Trưởng khoa"),
            new Phien(maNdCnbm, userCnbm, "Chủ nhiệm bộ môn"));
    }

    private static void DonDepMoiTruong3Cap(MoiTruong3Cap env)
    {
        try
        {
            using var conn = DuLieu.TaoKetNoi();
            conn.Open();
            using var cmd = new SqlCommand("""
                DELETE FROM dbo.LICHGIANGDAY
                WHERE MaPhong IN (@pa, @pb)
                   OR MaLHP IN (SELECT MaLHP FROM dbo.LOPHOCPHAN WHERE MaMH = @mh OR MaHK = @hk);
                DELETE FROM dbo.PHANCONGGIANGDAY
                WHERE MaLHP IN (SELECT MaLHP FROM dbo.LOPHOCPHAN WHERE MaMH = @mh OR MaHK = @hk)
                   OR MaGV IN (@gvTk, @gvCnbm, @gv1, @gv2, @gv3);
                DELETE FROM dbo.LHP_LCN
                WHERE MaLHP IN (SELECT MaLHP FROM dbo.LOPHOCPHAN WHERE MaMH = @mh OR MaHK = @hk);
                DELETE FROM dbo.LOPHOCPHAN WHERE MaMH = @mh OR MaHK = @hk;
                IF OBJECT_ID('dbo.NHATKYHETHONG', 'U') IS NOT NULL
                    DELETE FROM dbo.NHATKYHETHONG WHERE MaND IN (@ndTk, @ndCnbm);
                DELETE FROM dbo.NGUOIDUNG WHERE MaND IN (@ndTk, @ndCnbm);
                DELETE FROM dbo.GIAOVIEN WHERE MaBM = @bm;
                DELETE FROM dbo.MONHOC WHERE MaBM = @bm;
                DELETE FROM dbo.BOMON WHERE MaKhoa = @kh;
                DELETE FROM dbo.KHOA WHERE MaKhoa = @kh;
                DELETE FROM dbo.HOCKY WHERE MaHK = @hk;
                DELETE FROM dbo.PHONGHOC WHERE MaPhong IN (@pa, @pb);
                """, conn);
            cmd.Parameters.AddWithValue("@pa", env.MaPhongA);
            cmd.Parameters.AddWithValue("@pb", env.MaPhongB);
            cmd.Parameters.AddWithValue("@mh", env.MaMh);
            cmd.Parameters.AddWithValue("@hk", env.MaHk);
            cmd.Parameters.AddWithValue("@gvTk", env.MaGvTk);
            cmd.Parameters.AddWithValue("@gvCnbm", env.MaGvCnbm);
            cmd.Parameters.AddWithValue("@gv1", env.MaGv1);
            cmd.Parameters.AddWithValue("@gv2", env.MaGv2);
            cmd.Parameters.AddWithValue("@gv3", env.MaGv3);
            cmd.Parameters.AddWithValue("@ndTk", env.TruongKhoa.MaND);
            cmd.Parameters.AddWithValue("@ndCnbm", env.Cnbm.MaND);
            cmd.Parameters.AddWithValue("@bm", env.MaBm);
            cmd.Parameters.AddWithValue("@kh", env.MaKhoa);
            cmd.ExecuteNonQuery();
        }
        catch { }
    }

    private static (string MaMH, string MaHK, string MaGV, int SoTietYc) LayNguonThaoTacChoTest()
    {
        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        using var cmd = new SqlCommand("""
            SELECT TOP 1 mh.MaMH, hk.MaHK, gv.MaGV, ISNULL(mh.TongSoTiet, mh.SoTietLT + mh.SoTietTH)
            FROM dbo.MONHOC mh
            JOIN dbo.GIAOVIEN gv ON gv.MaBM = mh.MaBM AND gv.TrangThai = N'Đang giảng dạy'
            CROSS JOIN (SELECT TOP 1 MaHK FROM dbo.HOCKY ORDER BY NgayBatDau DESC) hk
            ORDER BY mh.MaMH, gv.MaGV;
            """, conn);
        using var r = cmd.ExecuteReader();
        Assert.True(r.Read());
        return (r.GetString(0), r.GetString(1), r.GetString(2), r.GetInt32(3));
    }

    private static void DonDepLopVaPhanCongTest(string maLhp, int? maPc)
    {
        try
        {
            using var conn = DuLieu.TaoKetNoi();
            conn.Open();
            using var cmd = new SqlCommand("""
                DELETE FROM dbo.LICHGIANGDAY WHERE MaLHP = @lhp;
                DELETE FROM dbo.PHANCONGGIANGDAY WHERE MaLHP = @lhp OR (@pc IS NOT NULL AND MaPC = @pc);
                DELETE FROM dbo.LHP_LCN WHERE MaLHP = @lhp;
                DELETE FROM dbo.LOPHOCPHAN WHERE MaLHP = @lhp;
                """, conn);
            cmd.Parameters.AddWithValue("@lhp", maLhp);
            cmd.Parameters.AddWithValue("@pc", (object?)maPc ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
        catch { }
    }

    private static void DonDepDanhMucTest(
        string maLhp, string maLcn, string maPhong, string maHk, string maGv, string maMh, string maBm, string maKhoa)
    {
        try
        {
            using var conn = DuLieu.TaoKetNoi();
            conn.Open();
            using var cmd = new SqlCommand("""
                DELETE FROM dbo.LHP_LCN WHERE MaLHP = @lhp OR MaLCN = @lcn;
                DELETE FROM dbo.LOPHOCPHAN WHERE MaLHP = @lhp;
                DELETE FROM dbo.LOPCHUYENNGANH WHERE MaLCN = @lcn;
                DELETE FROM dbo.PHONGHOC WHERE MaPhong = @ph;
                DELETE FROM dbo.HOCKY WHERE MaHK = @hk;
                DELETE FROM dbo.GIAOVIEN WHERE MaGV = @gv;
                DELETE FROM dbo.MONHOC WHERE MaMH = @mh;
                DELETE FROM dbo.BOMON WHERE MaBM = @bm;
                DELETE FROM dbo.KHOA WHERE MaKhoa = @kh;
                """, conn);
            cmd.Parameters.AddWithValue("@lhp", maLhp);
            cmd.Parameters.AddWithValue("@lcn", maLcn);
            cmd.Parameters.AddWithValue("@ph", maPhong);
            cmd.Parameters.AddWithValue("@hk", maHk);
            cmd.Parameters.AddWithValue("@gv", maGv);
            cmd.Parameters.AddWithValue("@mh", maMh);
            cmd.Parameters.AddWithValue("@bm", maBm);
            cmd.Parameters.AddWithValue("@kh", maKhoa);
            cmd.ExecuteNonQuery();
        }
        catch { }
    }
}
