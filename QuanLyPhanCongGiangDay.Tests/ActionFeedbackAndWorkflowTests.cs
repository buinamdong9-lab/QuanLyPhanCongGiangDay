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
public sealed class ActionFeedbackAndWorkflowTests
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
    public async Task PhanCongGiangDay_KhiLocChuaPhanCong_SauGiaoVanHienKetQuaOBuoc2VaThongBaoRoRang()
    {
        Phien? admin = LayPhienTheoSql("SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' ORDER BY MaND;");
        if (admin == null) return;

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
    public async Task QuyTrinhPhanCong3Cap_CnbmDeXuat_TruongKhoaDuyetTuChoiDieuChinhHuy_ChinhXac()
    {
        Phien? admin = LayPhienTheoSql("SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' ORDER BY MaND;");
        Phien? cnbm = LayPhienTheoSql("SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE TenDangNhap = 'cnbm.bmmh' AND TrangThai = N'Hoạt động';");
        if (admin == null || cnbm == null) return;

        // Lấy Trưởng khoa cùng khoa với cnbm.bmmh, 1 môn học thuộc BMMH và 1 giảng viên (không phải Trưởng khoa) thuộc BMMH
        var (tk, maMh, maHk, maGvThuong) = LayNguonQuyTrinh3CapBmmh();
        if (tk == null || maMh == null || maHk == null || maGvThuong == null) return;

        string maLhp = "T3" + Guid.NewGuid().ToString("N")[..9].ToUpperInvariant();
        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp, "Lớp test quy trình 3 cấp", 45, "Đang mở", maMh, "", maHk, "", 0, 0), []);

            // 1. CNBM đề xuất -> Chờ duyệt
            var kq1 = await PhanCongBLL.Giao(cnbm, maLhp, maGvThuong, "Giảng chính", 15, DateTime.Today);
            var ct1 = await PhanCongBLL.LayTheoLop(cnbm, maLhp);
            var pc1 = Assert.Single(ct1!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal("Chờ duyệt", pc1.TrangThai);

            // 2. CNBM điều chỉnh đề xuất Chờ duyệt -> Thành công
            await PhanCongBLL.CapNhat(cnbm, pc1, maGvThuong, "Giảng chính", 20, DateTime.Today);
            var ct2 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc2 = Assert.Single(ct2!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal(20, pc2.SoTietPhanCong);

            // 3. Trưởng khoa từ chối kèm lý do -> Từ chối
            await PhanCongBLL.TuChoi(tk, pc2, "Cân đối lại giờ giảng");
            var ct3 = await PhanCongBLL.LayTheoLop(cnbm, maLhp);
            var pc3 = Assert.Single(ct3!.DanhSach, p => p.MaPC == kq1.MaPC);
            Assert.Equal("Từ chối", pc3.TrangThai);
            Assert.Equal("Cân đối lại giờ giảng", pc3.LyDoTuChoi);

            // 4. CNBM gửi đề xuất mới -> Trưởng khoa duyệt -> Đã duyệt
            var kq4 = await PhanCongBLL.Giao(cnbm, maLhp, maGvThuong, "Giảng chính", 30, DateTime.Today);
            var ct4 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc4 = Assert.Single(ct4!.DanhSach, p => p.MaPC == kq4.MaPC);
            await PhanCongBLL.Duyet(tk, pc4);

            var ct5 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc5 = Assert.Single(ct5!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal("Đã duyệt", pc5.TrangThai);

            // 5. CNBM bị chặn sửa/hủy phân công Đã duyệt; Trưởng khoa sửa và hủy trực tiếp thành công
            await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.CapNhat(cnbm, pc5, maGvThuong, "Giảng chính", 25, DateTime.Today));
            await Assert.ThrowsAsync<ArgumentException>(() => PhanCongBLL.Huy(cnbm, pc5));

            await PhanCongBLL.CapNhat(tk, pc5, maGvThuong, "Giảng chính", 25, DateTime.Today);
            var ct6 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc6 = Assert.Single(ct6!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal(25, pc6.SoTietPhanCong);

            await PhanCongBLL.Huy(tk, pc6);
            var ct7 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc7 = Assert.Single(ct7!.DanhSach, p => p.MaPC == kq4.MaPC);
            Assert.Equal("Đã hủy", pc7.TrangThai);

            // 6. Trưởng khoa giao phân công trực tiếp -> Đã duyệt ngay lập tức
            var kq8 = await PhanCongBLL.Giao(tk, maLhp, maGvThuong, "Giảng chính", 30, DateTime.Today);
            var ct8 = await PhanCongBLL.LayTheoLop(tk, maLhp);
            var pc8 = Assert.Single(ct8!.DanhSach, p => p.MaPC == kq8.MaPC);
            Assert.Equal("Đã duyệt", pc8.TrangThai);
        }
        finally
        {
            DonDepLopVaPhanCongTest(maLhp, null);
        }
    }

    [Fact]
    public async Task ThaoTacDanhMuc_KhoaBoMonMonHocGiaoVienLopHocPhanPhongHocKyLcn_ThemSuaXoaVaLocBoMon_ChinhXac()
    {
        Phien? admin = LayPhienTheoSql("SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' ORDER BY MaND;");
        if (admin == null) return;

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
    public async Task ThaoTacLichGiangDay_ThemSuaHuyVaChongTrungPhong_ChinhXac()
    {
        Phien? admin = LayPhienTheoSql("SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động' ORDER BY MaND;");
        if (admin == null) return;

        var (tk, maMh, maHk, maGvThuong) = LayNguonQuyTrinh3CapBmmh();
        if (tk == null || maMh == null || maHk == null || maGvThuong == null) return;

        var (ngayTrongHk, maPhong) = LayNgayVaPhongChoLich(maHk);
        if (maPhong == null) return;

        string maLhp = "TL" + Guid.NewGuid().ToString("N")[..9].ToUpperInvariant();
        string maLhp2 = "TK" + Guid.NewGuid().ToString("N")[..9].ToUpperInvariant();
        try
        {
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp, "Lớp test lịch 1", 30, "Đang mở", maMh, "", maHk, "", 0, 0), []);
            await LopHocPhanBLL.Luu(admin, null, new LopHocPhan(maLhp2, "Lớp test lịch 2", 30, "Đang mở", maMh, "", maHk, "", 0, 0), []);
            var pc1 = await PhanCongBLL.Giao(admin, maLhp, maGvThuong, "Giảng chính", 30, DateTime.Today);
            var pc2 = await PhanCongBLL.Giao(admin, maLhp2, maGvThuong, "Giảng chính", 30, DateTime.Today);

            // 1. Admin thêm buổi học thành công
            int maLich = await LichBLL.Them(admin, maLhp, maPhong, ngayTrongHk, 10, 12, "Bình thường", maGvThuong, pc1.MaPC);
            Assert.True(maLich > 0);

            // 2. Chống trùng phòng / giáo viên khi xếp chồng cùng khung tiết
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                LichBLL.Them(admin, maLhp2, maPhong, ngayTrongHk, 11, 12, "Bình thường", maGvThuong, pc2.MaPC));

            // 3. Trưởng khoa được Sửa buổi học thuộc khoa mình, nhưng bị chặn Thêm mới & Hủy buổi
            var buoiGoc = await LichBLL.LayTheoMa(tk, maLich);
            Assert.NotNull(buoiGoc);
            await LichBLL.Sua(tk, buoiGoc!, maLhp, maPhong, ngayTrongHk, 10, 11, "Đã học", maGvThuong, pc1.MaPC);
            var buoiSauSua = await LichBLL.LayTheoMa(admin, maLich);
            Assert.Equal("Đã học", buoiSauSua!.TrangThai);
            Assert.Equal((byte)11, buoiSauSua.TietKetThuc);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                LichBLL.Them(tk, maLhp, maPhong, ngayTrongHk, 7, 9, "Bình thường", maGvThuong, pc1.MaPC));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LichBLL.Huy(tk, buoiSauSua));

            // 4. Admin hủy buổi học -> Nghỉ
            await LichBLL.Huy(admin, buoiSauSua);
            var buoiSauHuy = await LichBLL.LayTheoMa(admin, maLich);
            Assert.Equal("Nghỉ", buoiSauHuy!.TrangThai);
        }
        finally
        {
            DonDepLopVaPhanCongTest(maLhp, null);
            DonDepLopVaPhanCongTest(maLhp2, null);
        }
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

    private static Phien? LayPhienTheoSql(string sql)
    {
        try
        {
            using var conn = DuLieu.TaoKetNoi();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Phien(r.GetString(0), r.GetString(1), r.GetString(2));
        }
        catch { return null; }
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

    private static (Phien? Tk, string? MaMH, string? MaHK, string? MaGV) LayNguonQuyTrinh3CapBmmh()
    {
        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        Phien? tk = null;
        using (var cmdTk = new SqlCommand("""
            SELECT TOP 1 nd.MaND, nd.TenDangNhap, nd.VaiTro
            FROM dbo.NGUOIDUNG nd
            JOIN dbo.GIAOVIEN gv ON gv.MaGV = nd.MaGV
            JOIN dbo.BOMON bm ON bm.MaBM = gv.MaBM
            WHERE nd.VaiTro = N'Trưởng khoa' AND nd.TrangThai = N'Hoạt động'
              AND bm.MaKhoa = (SELECT TOP 1 MaKhoa FROM dbo.BOMON WHERE MaBM = 'BMMH');
            """, conn))
        using (var r = cmdTk.ExecuteReader())
            if (r.Read()) tk = new Phien(r.GetString(0), r.GetString(1), r.GetString(2));

        string? maMh = null, maHk = null, maGv = null;
        using (var cmd = new SqlCommand("""
            SELECT TOP 1 mh.MaMH, hk.MaHK, gv.MaGV
            FROM dbo.MONHOC mh
            JOIN dbo.GIAOVIEN gv ON gv.MaBM = mh.MaBM AND gv.TrangThai = N'Đang giảng dạy'
            CROSS JOIN (SELECT TOP 1 MaHK FROM dbo.HOCKY ORDER BY NgayBatDau DESC) hk
            WHERE mh.MaBM = 'BMMH'
              AND NOT EXISTS (SELECT 1 FROM dbo.NGUOIDUNG nd WHERE nd.MaGV = gv.MaGV AND nd.TrangThai = N'Hoạt động' AND nd.VaiTro IN (N'Admin', N'Trưởng khoa'))
            ORDER BY mh.MaMH, gv.MaGV;
            """, conn))
        using (var r = cmd.ExecuteReader())
            if (r.Read()) { maMh = r.GetString(0); maHk = r.GetString(1); maGv = r.GetString(2); }

        return (tk, maMh, maHk, maGv);
    }

    private static (DateTime Ngay, string? MaPhong) LayNgayVaPhongChoLich(string maHk)
    {
        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        DateTime ngay = DateTime.Today;
        using (var cmd = new SqlCommand("SELECT NgayKetThuc FROM dbo.HOCKY WHERE MaHK = @hk;", conn))
        {
            cmd.Parameters.AddWithValue("@hk", maHk);
            if (cmd.ExecuteScalar() is DateTime kt) ngay = kt.Date;
        }
        string? maPhong = null;
        using (var cmd = new SqlCommand("""
            SELECT TOP 1 p.MaPhong
            FROM dbo.PHONGHOC p
            WHERE p.SucChua >= 30
              AND NOT EXISTS (
                  SELECT 1 FROM dbo.LICHGIANGDAY l
                  WHERE l.MaPhong = p.MaPhong AND l.NgayHoc = @ngay AND l.TrangThai <> N'Nghỉ'
                    AND l.TietBatDau <= 12 AND 10 <= l.TietKetThuc)
            ORDER BY p.SucChua ASC, p.MaPhong;
            """, conn))
        {
            cmd.Parameters.AddWithValue("@ngay", ngay);
            maPhong = cmd.ExecuteScalar() as string;
        }
        return (ngay, maPhong);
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
