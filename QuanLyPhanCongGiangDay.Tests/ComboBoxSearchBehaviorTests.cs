using System.Diagnostics;
using System.Runtime.InteropServices;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

/// <summary>
/// Bộ kiểm thử mô phỏng thao tác gõ phím & chọn gợi ý thực tế của người dùng trên Win32 ComboBox
/// (sử dụng WM_CHAR trực tiếp vào Edit HWND của ComboBox + KeyDown / Click gợi ý / Escape / Leave).
/// </summary>
[Collection("PerformanceSerial")]
public sealed class ComboBoxSearchBehaviorTests
{
    private const uint WM_CHAR = 0x0102;
    private const uint WM_KEYDOWN = 0x0100;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string? lpszClass, string? lpszWindow);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    private static List<LuaChonBoMonPc> TaoDanhSachBoMonMau() =>
    [
        new("", "Tất cả bộ môn", ""),
        new("BM01", "An toàn hệ điều hành & Phần mềm", "K01"),
        new("BM02", "An toàn thực phẩm & Kiểm định", "K02"),
        new("BM03", "Bảo đảm kỹ thuật tác chiến", "K03"),
        new("BM04", "Bảo mật mạng & Mã hóa", "K01"),
        new("BM05", "Cầu đường & Giao thông quân sự", "K04"),
        new("BM06", "Chỉ huy tham mưu kỹ thuật", "K03"),
        new("BM07", "Chiến thuật quân sự & Bắn súng", "K03"),
        new("BM08", "Cơ học kỹ thuật", "K05"),
        new("BM09", "Cơ sở thiết kế máy", "K05"),
        new("BM10", "Công nghệ bảo quản & Chế biến thực phẩm", "K02"),
        new("BM11", "Công nghệ chế tạo máy", "K05")
    ];

    private static Form TaoFormThuNghiem(UserControl uc)
    {
        var host = new Form
        {
            Size = new Size(1220, 760),
            StartPosition = FormStartPosition.Manual,
            Location = new Point(40, 40),
            ShowInTaskbar = false,
            Opacity = 0.01
        };
        uc.Dock = DockStyle.Fill;
        host.Controls.Add(uc);
        host.Show();
        host.PerformLayout();
        Application.DoEvents();
        return host;
    }

    private static IntPtr LayEditHandle(ComboBox cbo)
    {
        _ = cbo.Handle;
        IntPtr edit = FindWindowEx(cbo.Handle, IntPtr.Zero, "Edit", null);
        Assert.NotEqual(IntPtr.Zero, edit);
        return edit;
    }

    private static void GoTungKyTuThucTe(ComboBox cbo, string chuoi, bool xoaTruoc = true)
    {
        IntPtr edit = LayEditHandle(cbo);
        cbo.Focus();
        Application.DoEvents();

        if (xoaTruoc)
        {
            cbo.SelectAll();
            SendMessage(edit, WM_CHAR, (IntPtr)'\b', IntPtr.Zero);
            Application.DoEvents();
        }

        string daGo = xoaTruoc ? "" : cbo.Text;
        foreach (char ch in chuoi)
        {
            SendMessage(edit, WM_CHAR, (IntPtr)ch, IntPtr.Zero);
            Application.DoEvents();
            daGo += ch;

            // Đảm bảo ký tự vừa gõ KHÔNG bị Win32 tự bôi đen hay ghi đè bởi item khác
            Assert.Equal(daGo, cbo.Text);
            Assert.Equal(0, cbo.SelectionLength);
            Assert.Equal(daGo.Length, cbo.SelectionStart);
        }
    }

    private static void NhanPhimDieuHuong(ComboBox cbo, Keys key)
    {
        var msg = Message.Create(cbo.Handle, (int)WM_KEYDOWN, (IntPtr)key, IntPtr.Zero);
        if (!cbo.PreProcessMessage(ref msg))
            SendMessage(cbo.Handle, WM_KEYDOWN, (IntPtr)key, IntPtr.Zero);
        Application.DoEvents();
    }

    [Fact]
    public void GoTungKyTu_KhongBiBoiDenDeChu_VaHienGoiYLocChinhXac()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var uc = new UcPhanCongGiangDay();
            using var host = TaoFormThuNghiem(uc);
            try
            {
                var cbo = uc.Controls.Find("cboLocBoMon", true).OfType<ComboBox>().Single();
                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, TaoDanhSachBoMonMau(), chonIndex: 0);

                // Tái hiện đúng tình huống người dùng gõ "hanh phan mem" trên cboLocBoMon
                GoTungKyTuThucTe(cbo, "hanh phan mem");

                Assert.False(cbo.DroppedDown, "Không được để Win32 dropdown gốc mở đè danh sách chưa lọc.");
                Assert.True(ComboBoxTimKiemHelper.DangMoGoiY(cbo), "Popup gợi ý tìm kiếm phải tự mở ngay khi gõ.");

                var goiY = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Single(goiY);
                Assert.Equal("BM01", ((LuaChonBoMonPc)goiY[0]).MaBM);
                Assert.Equal(0, ComboBoxTimKiemHelper.LayChiSoGoiYDangChon(cbo));
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void GoTiengVietCoDauVaDaoTuKhoa_XepHangGoiYThongMinh()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var uc = new UcPhanCongGiangDay();
            using var host = TaoFormThuNghiem(uc);
            try
            {
                var cbo = uc.Controls.Find("cboLocBoMon", true).OfType<ComboBox>().Single();
                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, TaoDanhSachBoMonMau(), chonIndex: 0);

                // Gõ có dấu ở giữa chuỗi
                GoTungKyTuThucTe(cbo, "Phần mềm");
                var goiY1 = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Single(goiY1);
                Assert.Equal("BM01", ((LuaChonBoMonPc)goiY1[0]).MaBM);

                // Gõ đảo thứ tự từ khóa không dấu
                GoTungKyTuThucTe(cbo, "ma hoa mang");
                var goiY2 = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Single(goiY2);
                Assert.Equal("BM04", ((LuaChonBoMonPc)goiY2[0]).MaBM);

                // Gõ từ khóa khớp nhiều mục -> không bị lẫn "Tất cả bộ môn"
                GoTungKyTuThucTe(cbo, "an toan");
                var goiY3 = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Equal(2, goiY3.Count);
                Assert.DoesNotContain(goiY3, x => ((LuaChonBoMonPc)x).MaBM == "");
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void MoDropdownBangChuotTruocRoiMoiGo_ChuyenSangPopupGoiYLocMuotMa()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var uc = new UcPhanCongGiangDay();
            using var host = TaoFormThuNghiem(uc);
            try
            {
                var cbo = uc.Controls.Find("cboLocBoMon", true).OfType<ComboBox>().Single();
                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, TaoDanhSachBoMonMau(), chonIndex: 0);

                cbo.Focus();
                cbo.DroppedDown = true;
                Application.DoEvents();

                GoTungKyTuThucTe(cbo, "bao mat");

                Assert.False(cbo.DroppedDown);
                Assert.True(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                var goiY = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Single(goiY);
                Assert.Equal("BM04", ((LuaChonBoMonPc)goiY[0]).MaBM);
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void DieuHuongMuiTenLenXuong_EnterChotChon_EscapeHuyVaKhoiPhuc()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var uc = new UcPhanCongGiangDay();
            using var host = TaoFormThuNghiem(uc);
            try
            {
                var cbo = uc.Controls.Find("cboLocBoMon", true).OfType<ComboBox>().Single();
                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, TaoDanhSachBoMonMau(), chonIndex: 0);

                int soLanDoiChon = 0;
                cbo.SelectedIndexChanged += (_, _) => soLanDoiChon++;

                // Gõ "an toan" -> có 2 gợi ý: BM01 (index 0) và BM02 (index 1)
                GoTungKyTuThucTe(cbo, "an toan");
                Assert.Equal(0, soLanDoiChon); // Không được bắn SelectedIndexChanged giữa chừng khi đang gõ
                Assert.Equal(0, ComboBoxTimKiemHelper.LayChiSoGoiYDangChon(cbo));

                // Nhấn Down -> trỏ sang index 1 (BM02), chữ đang gõ vẫn giữ nguyên
                NhanPhimDieuHuong(cbo, Keys.Down);
                Assert.Equal(1, ComboBoxTimKiemHelper.LayChiSoGoiYDangChon(cbo));
                Assert.Equal("an toan", cbo.Text);

                // Nhấn Enter -> chọn BM02, đóng popup, bắn SelectedIndexChanged đúng 1 lần
                NhanPhimDieuHuong(cbo, Keys.Enter);
                Assert.False(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Equal("BM02", cbo.SelectedValue);
                Assert.Equal("An toàn thực phẩm & Kiểm định", cbo.Text);
                Assert.Equal(1, soLanDoiChon);

                // Gõ thử "bao mat" rồi nhấn Escape -> hủy tìm kiếm, khôi phục lại BM02
                GoTungKyTuThucTe(cbo, "bao mat");
                Assert.True(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                NhanPhimDieuHuong(cbo, Keys.Escape);
                Assert.False(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Equal("BM02", cbo.SelectedValue);
                Assert.Equal("An toàn thực phẩm & Kiểm định", cbo.Text);
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void ClickChonGoiY_VaKhongCoKetQua_HienThongBaoRoRangVaAnToan()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var uc = new UcPhanCongGiangDay();
            using var host = TaoFormThuNghiem(uc);
            try
            {
                var cbo = uc.Controls.Find("cboLocBoMon", true).OfType<ComboBox>().Single();
                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, TaoDanhSachBoMonMau(), chonIndex: 0);

                // Gõ "co " -> khớp "Cơ học kỹ thuật", "Cơ sở thiết kế máy"
                GoTungKyTuThucTe(cbo, "co ");
                var goiY = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.True(goiY.Count >= 2);

                // Click chọn gợi ý thứ 2
                var mucKyVong = (LuaChonBoMonPc)goiY[1];
                ComboBoxTimKiemHelper.ChonGoiYTheoChiSo(cbo, 1);
                Assert.False(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Equal(mucKyVong.MaBM, cbo.SelectedValue);
                Assert.Equal(mucKyVong.TenBM, cbo.Text);

                // Gõ chuỗi không tồn tại -> popup vẫn hiện thông báo rõ ràng
                GoTungKyTuThucTe(cbo, "khong ton tai xyz");
                Assert.True(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Empty(ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo));
                Assert.Contains("Không tìm thấy", ComboBoxTimKiemHelper.LayThongBaoGoiY(cbo));

                // Nhấn Enter khi không có kết quả -> khôi phục an toàn mục trước đó
                NhanPhimDieuHuong(cbo, Keys.Enter);
                Assert.False(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Equal(mucKyVong.MaBM, cbo.SelectedValue);
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void DanhSach1500GiaoVien_HoanNapWin32_GoTimNhanhVaChonChinhXac()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var tkb = new UcThoiKhoaBieu();
            using var host = TaoFormThuNghiem(tkb);
            try
            {
                var cbo = tkb.Controls.Find("cboLocGiaoVien", true).OfType<ComboBox>().Single();
                var ds = new List<LuaChonTkb>(1501) { new("", "Tất cả giáo viên") };
                for (int i = 1; i <= 1500; i++)
                {
                    string ten = i == 1234
                        ? "Bùi Văn Thắng (GV1234 · Đang giảng dạy)"
                        : $"Nguyễn Văn Giảng Viên {i:D4} (GV{i:D4})";
                    ds.Add(new LuaChonTkb($"GV{i:D4}", ten));
                }

                ComboBoxTimKiemHelper.GanNguonNhanh(cbo, ds, nameof(LuaChonTkb.HienThi), nameof(LuaChonTkb.Ma), 0, hoanNapWin32: true);
                Assert.Single(cbo.Items); // Win32 chỉ giữ 1 mục lúc mở form cho nhanh

                var sw = Stopwatch.StartNew();
                GoTungKyTuThucTe(cbo, "thang 1234");
                sw.Stop();

                Assert.True(sw.ElapsedMilliseconds < 400, $"Gõ tìm kiếm trên 1.500 GV mất {sw.ElapsedMilliseconds}ms.");
                Assert.True(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                var goiY = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
                Assert.Single(goiY);
                Assert.Equal("GV1234", ((LuaChonTkb)goiY[0]).Ma);

                // Nhấn Enter -> đồng bộ danh sách gốc và chọn đúng GV1234
                NhanPhimDieuHuong(cbo, Keys.Enter);
                Assert.False(ComboBoxTimKiemHelper.DangMoGoiY(cbo));
                Assert.Equal("GV1234", cbo.SelectedValue);
                Assert.Equal(1501, cbo.Items.Count);
            }
            finally
            {
                host.Close();
            }
        });
    }
}
