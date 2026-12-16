using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;
using Xunit.Abstractions;

namespace QuanLyPhanCongGiangDay.Tests;

[CollectionDefinition("PerformanceSerial", DisableParallelization = true)]
public sealed class PerformanceSerialCollection;

[Collection("PerformanceSerial")]
public sealed class PerformanceBenchmarkTests
{
    private static readonly char[] KyTuMojibake = ['\u00BA', '\u00BB', '\u00C4', '\u00C6', '\uFFFD'];
    private readonly ITestOutputHelper _output;

    public PerformanceBenchmarkTests(ITestOutputHelper output) => _output = output;

    [Fact]
    [Trait("Category", "Integration")]
    public void MaHoaUtf8_TapTinSqlMaNguonVaStoredProcedure_KhongCoLoiFontMojibake()
    {
        var utf8Strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        string dbDir = Path.Combine(GuiTestPaths.ProjectDirectory, "Database");
        var sqlFiles = Directory.GetFiles(dbDir, "*.sql", SearchOption.AllDirectories);
        Assert.NotEmpty(sqlFiles);

        foreach (string path in sqlFiles)
        {
            byte[] bytes = File.ReadAllBytes(path);
            bool hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            Assert.True(hasBom, $"Tệp SQL thiếu UTF-8 BOM (dễ gây lỗi font khi chạy sqlcmd/SSMS): {Path.GetFileName(path)}");

            string content = utf8Strict.GetString(bytes, 3, bytes.Length - 3);
            Assert.True(content.IndexOfAny(KyTuMojibake) < 0, $"Tệp SQL chứa ký tự lỗi font Mojibake: {Path.GetFileName(path)}");
        }

        foreach (string csPath in GuiTestPaths.GetAllProjectCsFiles())
        {
            string content = utf8Strict.GetString(File.ReadAllBytes(csPath));
            Assert.True(content.IndexOfAny(KyTuMojibake) < 0, $"Tệp C# chứa ký tự lỗi font Mojibake: {Path.GetFileName(csPath)}");
        }

        _ = LayPhienAdminBatBuoc();

        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        using var cmd = new SqlCommand(
            """
            SELECT OBJECT_NAME(m.object_id)
            FROM sys.sql_modules AS m
            WHERE m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0x00BA) + N'%'
               OR m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0x00BB) + N'%'
               OR m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0x00C4) + N'%'
               OR m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0x00C6) + N'%'
               OR m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0x00A0) + N'%'
               OR m.definition COLLATE Latin1_General_100_BIN2 LIKE N'%' + NCHAR(0xFFFD) + N'%';
            """,
            conn);
        var loiModules = new List<string>();
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
                loiModules.Add(reader.GetString(0));
        }

        Assert.True(loiModules.Count == 0, $"Phát hiện Stored Procedure/View/Trigger bị lỗi font UTF-8 trong SQL Server: {string.Join(", ", loiModules)}");
    }

    [Fact]
    public void ComboBoxVaLuoiTuan_Nap2000MucVa300Buoi_NhanhMuot()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var tkb = new UcThoiKhoaBieu { Size = new Size(1280, 780) };
            MilitaryTheme.ChuanHoaTatCaBang(tkb);
            tkb.CreateControl();
            tkb.PerformLayout();

            var cboGv = tkb.Controls.Find("cboLocGiaoVien", true).OfType<ComboBox>().Single();
            var dgvTuan = tkb.Controls.Find("dgvTuan", true).OfType<DataGridView>().Single();

            var dsGv = Enumerable.Range(1, 2000)
                .Select(i => new LuaChonTkb($"GV{i:D4}", $"Giảng viên Nguyễn Văn Mẫu {i:D4} (GV{i:D4} · Đang giảng dạy)"))
                .ToList();

            DateTime dau = new(2026, 11, 30);
            var dsBuoi = new List<BuoiThoiKhoaBieu>(300);
            for (int i = 0; i < 300; i++)
            {
                int day = i % 6;
                int start = (i % 4) * 3 + 1;
                dsBuoi.Add(new BuoiThoiKhoaBieu(
                    MaLich: i + 1,
                    MaHK: "HK2627_1",
                    MaLHP: $"MTA261.{i:D3}",
                    TenLop: $"MTA261.{i:D3}",
                    TenMH: "Kỹ thuật phần mềm quân sự",
                    MaPhong: $"A{101 + (i % 15)}",
                    TenPhong: $"Phòng A{101 + (i % 15)}",
                    NgayHoc: dau.AddDays(day),
                    Thu: day + 2,
                    TietBatDau: (byte)start,
                    TietKetThuc: (byte)Math.Min(12, start + 2),
                    SoTiet: 3,
                    TrangThai: i % 19 == 0 ? "Thi" : "Bình thường",
                    GiaoVien: "Bùi Văn Thắng (Giảng chính)",
                    LopChuyenNganh: "CNTT-K60"));
            }

            // Làm ấm JIT 1 lượt trước khi bấm giờ
            var oTuan = new Dictionary<(int, int), List<BuoiThoiKhoaBieu>>();
            ComboBoxTimKiemHelper.GanNguonNhanh(cboGv, dsGv, nameof(LuaChonTkb.HienThi), nameof(LuaChonTkb.Ma), 0, hoanNapWin32: true);
            XuatMauTkbHocVien.HienLuoiTuan(dgvTuan, oTuan, dau, dsBuoi.Take(10).ToList());
            oTuan.Clear();

            var sw = Stopwatch.StartNew();
            ComboBoxTimKiemHelper.GanNguonNhanh(cboGv, dsGv, nameof(LuaChonTkb.HienThi), nameof(LuaChonTkb.Ma), 0, hoanNapWin32: true);
            XuatMauTkbHocVien.HienLuoiTuan(dgvTuan, oTuan, dau, dsBuoi);
            sw.Stop();

            _output.WriteLine($"[UI BENCH] Nap 2000 GV + ket xuat 300 buoi dgvTuan: {sw.ElapsedMilliseconds} ms");
            Assert.Equal(12, dgvTuan.Rows.Count);
            Assert.True(sw.ElapsedMilliseconds < 600, $"Kết xuất UI mất {sw.ElapsedMilliseconds}ms (vượt ngưỡng 600ms).");
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    public void TaiDuLieuThucTe_TatCaManHinhChinh_NhanhDuoiNguongChoPhep()
    {
        Phien admin = LayPhienAdminBatBuoc();

        GuiTestPaths.RunOnStaThread(() =>
        {
            var prevCtx = SynchronizationContext.Current;
            var wfCtx = new WindowsFormsSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(wfCtx);
            try
            {
                // Làm ấm JIT cho FrmMain trước khi bấm giờ (tránh cộng dồn tranh chấp GDI+ khi 9 lớp test chạy song song)
                using (var warmupMain = new FrmMain(admin)) { _ = warmupMain.Handle; }

                var swMain = Stopwatch.StartNew();
                using var main = new FrmMain(admin);
                _ = main.Handle;
                swMain.Stop();
                _output.WriteLine($"[LIVE BENCH] Khoi tao FrmMain: {swMain.ElapsedMilliseconds} ms");
                Assert.True(swMain.ElapsedMilliseconds < 1200, $"FrmMain khởi tạo quá chậm: {swMain.ElapsedMilliseconds}ms");

                long msTkb = DoManHinh(new UcThoiKhoaBieu(), uc => uc.MoAsync(admin), uc =>
                {
                    var lblTrangThai = uc.Controls.Find("lblTrangThai", true).OfType<Label>().Single();
                    var lblChiTiet = uc.Controls.Find("lblChiTiet", true).OfType<Label>().Single();
                    var cboHk = uc.Controls.Find("cboLocHocKy", true).OfType<ComboBox>().Single();
                    var cboCaMau = uc.Controls.Find("cboCaMau", true).OfType<ComboBox>().Single();
                    var dgvTuan = uc.Controls.Find("dgvTuan", true).OfType<DataGridView>().Single();

                    Assert.True(lblTrangThai.Text.IndexOfAny(KyTuMojibake) < 0, $"UcThoiKhoaBieu lỗi font: {lblTrangThai.Text}");
                    Assert.DoesNotContain("không hợp lệ", lblTrangThai.Text, StringComparison.OrdinalIgnoreCase);
                    Assert.DoesNotContain("Không tải được", lblTrangThai.Text, StringComparison.OrdinalIgnoreCase);
                    Assert.True(lblChiTiet.Height <= 42, $"Thanh chi tiết đáy TKB bị giãn quá cao ({lblChiTiet.Height}px), dễ che lưới.");
                    Assert.True(cboHk.Items.Count > 1, "UcThoiKhoaBieu chưa nạp được danh sách học kỳ thực tế.");
                    Assert.Equal(5, cboCaMau.Items.Count);
                    Assert.Equal(12, dgvTuan.Rows.Count);
                });
                long msDash = DoManHinh(new UcDashboard(), uc => uc.MoAsync(admin));
                long msTk = DoManHinh(new UcThongKe(), uc => uc.MoAsync(admin));
                long msPc = DoManHinh(new UcPhieuB(), uc => uc.MoAsync(admin), uc =>
                {
                    var dgvLop = uc.Controls.Find("ds", true).OfType<DataGridView>().Single();
                    var dgvPc = uc.Controls.Find("chiTiet", true).OfType<DataGridView>().Single();
                    Assert.True(dgvLop.Columns.Contains("Id"));
                    Assert.True(dgvLop.Columns.Contains("MaBM"));
                    Assert.True(dgvLop.Columns.Contains("TrangThai"));
                    Assert.True(dgvLop.Rows.Count > 0);
                    Assert.NotNull(dgvPc);
                });
                long msLich = DoManHinh(new UcLichGiangDay(), uc => uc.MoAsync(admin), uc =>
                {
                    var lblBao = uc.Controls.Find("lblBao", true).OfType<Label>().Single();
                    var dgvDanhSach = uc.Controls.Find("dgvDanhSach", true).OfType<DataGridView>().Single();

                    Assert.True(lblBao.Text.IndexOfAny(KyTuMojibake) < 0, $"UcLichGiangDay lỗi font: {lblBao.Text}");
                    Assert.True(string.IsNullOrEmpty(lblBao.Text), $"UcLichGiangDay báo lỗi khi tải dữ liệu: {lblBao.Text}");
                    Assert.True(dgvDanhSach.Rows.Count > 0, "UcLichGiangDay chưa nạp được danh sách buổi học thực tế.");
                });
                long msGv = DoManHinh(new UcGiaoVien(), uc => uc.MoAsync(admin), uc =>
                {
                    var dgv = uc.Controls.Find("dgv", true).OfType<DataGridView>().Single();
                    Assert.True(dgv.Columns.Contains("colVaiTro"));
                    var dsGv = dgv.DataSource as List<GiaoVien>;
                    Assert.NotNull(dsGv);
                    Assert.Contains(dsGv, g => g.VaiTro == "Trưởng khoa");
                });
                long msLhp = DoManHinh(new UcLopHocPhan(), uc => uc.MoAsync(admin), uc =>
                {
                    var dgv = uc.Controls.Find("dgv", true).OfType<DataGridView>().Single();
                    var txtPhuTrach = uc.Controls.Find("txtPhuTrach", true).OfType<TextBox>().Single();
                    Assert.True(dgv.Columns.Contains("colBoMon"));
                    Assert.True(dgv.Columns.Contains("colKhoa"));
                    var dsLhp = dgv.DataSource as List<LopHocPhan>;
                    Assert.NotNull(dsLhp);
                    Assert.NotEmpty(dsLhp);
                    Assert.All(dsLhp, x => { Assert.False(string.IsNullOrWhiteSpace(x.TenBM)); Assert.False(string.IsNullOrWhiteSpace(x.TenKhoa)); });
                    Assert.Contains("Bộ môn", txtPhuTrach.Text, StringComparison.OrdinalIgnoreCase);
                });

                _output.WriteLine($"[LIVE BENCH] UcThoiKhoaBieu.MoAsync: {msTkb} ms");
                _output.WriteLine($"[LIVE BENCH] UcDashboard.MoAsync: {msDash} ms");
                _output.WriteLine($"[LIVE BENCH] UcThongKe.MoAsync: {msTk} ms");
                _output.WriteLine($"[LIVE BENCH] UcPhieuB.MoAsync: {msPc} ms");
                _output.WriteLine($"[LIVE BENCH] UcLichGiangDay.MoAsync: {msLich} ms");
                _output.WriteLine($"[LIVE BENCH] UcGiaoVien.MoAsync: {msGv} ms");
                _output.WriteLine($"[LIVE BENCH] UcLopHocPhan.MoAsync: {msLhp} ms");

                Assert.True(msTkb < 900, $"UcThoiKhoaBieu tải quá chậm: {msTkb}ms");
                Assert.True(msDash < 900, $"UcDashboard tải quá chậm: {msDash}ms");
                Assert.True(msTk < 900, $"UcThongKe tải quá chậm: {msTk}ms");
                Assert.True(msPc < 900, $"UcPhieuB tải quá chậm: {msPc}ms");
                Assert.True(msLich < 1300, $"UcLichGiangDay tải quá chậm: {msLich}ms");
                Assert.True(msGv < 900, $"UcGiaoVien tải quá chậm: {msGv}ms");
                Assert.True(msLhp < 900, $"UcLopHocPhan tải quá chậm: {msLhp}ms");
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(prevCtx);
                wfCtx.Dispose();
            }
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ChuNhiemBoMon_CoLopMoVaKhongDuocPhanCongTruongKhoa()
    {
        Phien admin = LayPhienAdminBatBuoc();
        var p=LayPhienTheoTenDangNhapBatBuoc("tbm_tthcm");
        var data=await PhieuBBll.Doc(p);
        Assert.True(data.Tables[2].Rows.Count>=9);
        Assert.All(data.Tables[2].Rows.Cast<System.Data.DataRow>(),r=>Assert.Equal("BMTTHCM",r["MaBM"]));
        Assert.False(PhieuBBll.ChoPhep(p.VaiTro,"TrienKhai"));
        Assert.False(PhieuBBll.ChoPhep(p.VaiTro,"Duyet"));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task TruongKhoa_CoQuyenMoRongTrongPhamViKhoa_VaBiChanKhoaKhac()
    {
        _ = LayPhienAdminBatBuoc();
        Phien tk = LayPhienTheoVaiTroBatBuoc("Trưởng khoa");

        var dsKhoaTk = await BoMonBLL.ChonKhoa(tk);
        Assert.Single(dsKhoaTk);
        string maKhoaTk = dsKhoaTk[0].MaKhoa;

        var trangBm = await BoMonBLL.LayTrang(tk, "", null, 1, 50);
        Assert.NotEmpty(trangBm.DanhSach);
        Assert.All(trangBm.DanhSach, b => Assert.Equal(maKhoaTk, b.MaKhoa));

        var trangGv = await GiaoVienBLL.LayTrang(tk, "", null, null, 1, 50);
        Assert.NotEmpty(trangGv.DanhSach);

        var trangMh = await MonHocBLL.LayTrang(tk, "", null, 1, 50);
        Assert.NotEmpty(trangMh.DanhSach);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>LopHocPhanBLL.LayTrang(tk,"",null,null,null,1,50));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>LichBLL.ChonDuLieu(tk));
        var data=await PhieuBBll.Doc(tk);
        Assert.All(data.Tables[0].Rows.Cast<System.Data.DataRow>(),r=>Assert.Contains(trangBm.DanhSach,b=>b.MaBM==(string)r["MaBM"]));
        var lopMo=new {MaLHP="50AC"};
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => BoMonBLL.LayTrang(tk, "", "KHOA_KHAC", 1, 50));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => BoMonBLL.Luu(tk, null, new BoMon("BM_TEST", "Bộ môn thử", null, null, maKhoaTk, "")));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => BoMonBLL.Xoa(tk, trangBm.DanhSach[0]));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => LichBLL.Them(tk, lopMo.MaLHP, "A101", DateTime.Today, 1, 3, "Bình thường"));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => KhoaBLL.LayTrang(tk, "", 1, 50));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => NguoiDungBLL.LayTrangAsync(tk, "", null, null, 1, 50));
    }

    private static long DoManHinh<T>(T screen, Func<T, Task> moAsync, Action<T>? kiemTraSauTai = null) where T : UserControl
    {
        using (screen)
        {
            screen.Size = new Size(1220, 760);
            MilitaryTheme.ChuanHoaTatCaBang(screen);
            screen.CreateControl();
            screen.PerformLayout();

            var sw = Stopwatch.StartNew();
            Task task = moAsync(screen);
            while (!task.IsCompleted)
            {
                Application.DoEvents();
                Thread.Sleep(1);
            }
            task.GetAwaiter().GetResult();
            sw.Stop();

            KiemTraKhongLoiFont(screen);
            kiemTraSauTai?.Invoke(screen);
            return sw.ElapsedMilliseconds;
        }
    }

    private static void KiemTraKhongLoiFont(Control root)
    {
        foreach (Control c in root.Controls)
        {
            if (!string.IsNullOrEmpty(c.Text))
                Assert.True(c.Text.IndexOfAny(KyTuMojibake) < 0, $"Control '{c.Name}' chứa chuỗi lỗi font Mojibake: {c.Text}");
            KiemTraKhongLoiFont(c);
        }
    }

    private static Phien LayPhienAdminBatBuoc()
    {
        SqlConnection conn1 = DuLieu.TaoKetNoi();
        SqlConnection conn2 = DuLieu.TaoKetNoi();
        try
        {
            // Mô phỏng đúng luồng thực tế Program.Main() làm ấm sẵn 2 kết nối trong pool khi mở màn hình Đăng nhập
            conn1.Open();
            conn2.Open();
        }
        catch (Exception ex)
        {
            conn1.Dispose();
            conn2.Dispose();
            throw new InvalidOperationException(
                $"Không thể kết nối SQL Server để chạy kiểm thử tích hợp/hiệu năng ({ex.Message}). Hãy bảo đảm SQL Server đang chạy và chuỗi kết nối hợp lệ.",
                ex);
        }

        using (conn1)
        using (conn2)
        using (var cmd = new SqlCommand(
            "SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = N'Admin' AND TrangThai = N'Hoạt động';", conn1))
        using (var r = cmd.ExecuteReader())
        {
            Assert.True(r.Read(), "SQL Server đang kết nối nhưng không có tài khoản Admin hoạt động trong dbo.NGUOIDUNG.");
            return new Phien(r.GetString(0), r.GetString(1), r.GetString(2));
        }
    }

    private static Phien LayPhienTheoTenDangNhapBatBuoc(string tenDangNhap)
    {
        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        using var cmd = new SqlCommand(
            "SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE TenDangNhap = @u AND TrangThai = N'Hoạt động';",
            conn);
        cmd.Parameters.AddWithValue("@u", tenDangNhap);
        using var r = cmd.ExecuteReader();
        Assert.True(r.Read(), $"Không tìm thấy tài khoản hoạt động '{tenDangNhap}' trong dbo.NGUOIDUNG.");
        return new Phien(r.GetString(0), r.GetString(1), r.GetString(2));
    }

    private static Phien LayPhienTheoVaiTroBatBuoc(string vaiTro)
    {
        using var conn = DuLieu.TaoKetNoi();
        conn.Open();
        using var cmd = new SqlCommand(
            "SELECT TOP 1 MaND, TenDangNhap, VaiTro FROM dbo.NGUOIDUNG WHERE VaiTro = @vt AND TrangThai = N'Hoạt động' AND MaGV IS NOT NULL ORDER BY MaND;",
            conn);
        cmd.Parameters.AddWithValue("@vt", vaiTro);
        using var r = cmd.ExecuteReader();
        Assert.True(r.Read(), $"Không tìm thấy tài khoản vai trò '{vaiTro}' đang hoạt động có gắn MaGV trong dbo.NGUOIDUNG.");
        return new Phien(r.GetString(0), r.GetString(1), r.GetString(2));
    }
}
