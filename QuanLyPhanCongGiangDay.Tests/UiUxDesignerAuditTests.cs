using System.Diagnostics;
using System.Reflection;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class UiUxDesignerAuditTests
{
    private static List<Control> CreateAll19Screens()
    {
        var list = new List<Control>();
        var asm = typeof(FrmMain).Assembly;
        foreach (var type in asm.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                     && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
            .OrderBy(t => t.Name, StringComparer.Ordinal))
        {
            list.Add((Control)Activator.CreateInstance(type)!);
        }
        return list;
    }

    private static void PreparePreview(Control root)
    {
        MilitaryTheme.ChuanHoaTatCaBang(root);
        root.CreateControl();
        root.PerformLayout();
    }

    private static IEnumerable<Control> WalkVisible(Control root, bool skipHiddenUserControls = false)
    {
        foreach (Control c in root.Controls)
        {
            if (skipHiddenUserControls && c is UserControl && !c.Visible) continue;
            if (!c.Visible || c is ScrollBar) continue;
            yield return c;
            foreach (var child in WalkVisible(c, skipHiddenUserControls))
                yield return child;
        }
    }

    [Fact]
    public void TatCaComboBoxTimKiem_PhaiHoTroGoTimNhanh_VaKhongTranChuKhiMoDanhSach()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll19Screens();
            try
            {
                var errors = new List<string>();
                int searchableCount = 0;

                foreach (var screen in screens)
                {
                    PreparePreview(screen);
                    foreach (var cbo in WalkVisible(screen, screen is FrmMain).OfType<ComboBox>())
                    {
                        if (ComboBoxTimKiemHelper.LaComboBoxTimKiem(cbo))
                        {
                            searchableCount++;
                            if (cbo.DropDownStyle != ComboBoxStyle.DropDown)
                                errors.Add($"{screen.GetType().Name}.{cbo.Name}: phải bật DropDownStyle.DropDown để gõ tìm kiếm.");
                            if (cbo.IntegralHeight)
                                errors.Add($"{screen.GetType().Name}.{cbo.Name}: IntegralHeight phải = false để hiển thị đều 12 dòng.");
                            if (cbo.MaxDropDownItems < 10)
                                errors.Add($"{screen.GetType().Name}.{cbo.Name}: MaxDropDownItems quá ít ({cbo.MaxDropDownItems}).");

                            var sample = new List<LuaChonTkb>
                            {
                                new("", "Tất cả mục"),
                                new("GV0987", "Bùi Xuân Cường (GV0987 · Đang giảng dạy)")
                            };
                            cbo.DataSource = null;
                            cbo.DisplayMember = "";
                            cbo.ValueMember = "";
                            cbo.DisplayMember = nameof(LuaChonTkb.HienThi);
                            cbo.ValueMember = nameof(LuaChonTkb.Ma);
                            cbo.DataSource = sample;
                            ComboBoxTimKiemHelper.CapNhatDoRongDanhSach(cbo);

                            int need = TextRenderer.MeasureText(sample[1].HienThi, cbo.Font).Width + SystemInformation.VerticalScrollBarWidth;
                            if (cbo.DropDownWidth < Math.Min(need, 560))
                                errors.Add($"{screen.GetType().Name}.{cbo.Name}: DropDownWidth ({cbo.DropDownWidth}) vẫn hẹp hơn text mẫu ({need}).");
                        }
                        else if (cbo.Items.Count > 0)
                        {
                            ComboBoxTimKiemHelper.CapNhatDoRongDanhSach(cbo);
                            foreach (object? item in cbo.Items)
                            {
                                string txt = item?.ToString() ?? "";
                                int w = TextRenderer.MeasureText(txt, cbo.Font).Width + SystemInformation.VerticalScrollBarWidth;
                                if (cbo.DropDownWidth < Math.Min(w, 560))
                                    errors.Add($"{screen.GetType().Name}.{cbo.Name}: mục '{txt}' bị tràn ngang ({w} > {cbo.DropDownWidth}).");
                            }
                        }
                    }
                }

                Assert.True(searchableCount >= 18, $"Kỳ vọng >= 18 ComboBox tìm kiếm, thực tế: {searchableCount}");
                Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            }
            finally
            {
                foreach (var s in screens) s.Dispose();
            }
        });
    }

    [Fact]
    public void ComboBoxTimKiem_Loc1000GiaoVienKhongDau_NhanhVaAnToan()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            using var tkb = new UcThoiKhoaBieu();
            PreparePreview(tkb);
            var cbo = tkb.Controls.Find("cboLocGiaoVien", true).OfType<ComboBox>().Single();

            var ds = new List<LuaChonTkb>(1001) { new("", "Tất cả giáo viên") };
            for (int i = 1; i <= 1000; i++)
            {
                string ten = i switch
                {
                    500 => $"Bùi Xuân Cường (GV{i:0000})",
                    987 => $"Nguyễn Hoàng Phương Anh (GV{i:0000} · Đang giảng dạy)",
                    _ => $"Trần Văn Giảng Viên Thứ {i:0000} (GV{i:0000})"
                };
                ds.Add(new LuaChonTkb($"GV{i:0000}", ten));
            }

            cbo.DisplayMember = nameof(LuaChonTkb.HienThi);
            cbo.ValueMember = nameof(LuaChonTkb.Ma);
            cbo.DataSource = ds;
            cbo.SelectedIndex = 0;

            var sw = Stopwatch.StartNew();
            ComboBoxTimKiemHelper.ApDungLoc(cbo, "xuan cuong");
            sw.Stop();
            Assert.True(sw.ElapsedMilliseconds < 250, $"Lọc 1000 GV mất {sw.ElapsedMilliseconds}ms (quá 250ms).");
            var kq1 = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
            Assert.Single(kq1);
            Assert.Contains("Bùi Xuân Cường", kq1[0].ToString());

            ComboBoxTimKiemHelper.ApDungLoc(cbo, "gv0987");
            var kq2 = ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo);
            Assert.Single(kq2);
            int expectedW = TextRenderer.MeasureText(ds[987].HienThi, cbo.Font).Width + SystemInformation.VerticalScrollBarWidth;
            Assert.True(cbo.DropDownWidth >= Math.Min(expectedW, 560));

            ComboBoxTimKiemHelper.HoanTatChon(cbo);
            Assert.Equal("GV0987", cbo.SelectedValue);
            Assert.Equal(1001, cbo.Items.Count);

            ComboBoxTimKiemHelper.ApDungLoc(cbo, "chuoi khong ton tai xyz");
            Assert.Empty(ComboBoxTimKiemHelper.LayKetQuaGoiY(cbo));
            ComboBoxTimKiemHelper.HoanTatChon(cbo);
            Assert.Equal("GV0987", cbo.SelectedValue);
        });
    }

    [Fact]
    public void TatCaManHinh_NutVaNhan_KhongBiCatChu_VaDatChuanKichThuocBam()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll19Screens();
            try
            {
                var errors = new List<string>();
                foreach (var screen in screens)
                {
                    PreparePreview(screen);
                    foreach (var c in WalkVisible(screen, screen is FrmMain))
                    {
                        if (c is Button or TextBox or ComboBox or NumericUpDown or DateTimePicker)
                        {
                            if (c.Height < 24)
                                errors.Add($"{screen.GetType().Name}.{c.Name} ({c.GetType().Name}, {c.Parent?.Name}, {c.Font.Size}): chiều cao {c.Height}px < 24px (khó thao tác).");
                        }

                        if (c is Button btn && !string.IsNullOrWhiteSpace(btn.Text))
                        {
                            int textW = TextRenderer.MeasureText(btn.Text, btn.Font).Width;
                            if (btn.Width < textW + 6)
                                errors.Add($"{screen.GetType().Name}.{btn.Name} ('{btn.Text}'): nút rộng {btn.Width}px < chữ {textW + 6}px.");
                        }

                        if (c is DataGridView dgv)
                        {
                            if (dgv.ColumnHeadersHeight < 28)
                                errors.Add($"{screen.GetType().Name}.{dgv.Name}: tiêu đề cột cao {dgv.ColumnHeadersHeight}px < 28px.");
                            foreach (DataGridViewColumn col in dgv.Columns)
                            {
                                if (col.MinimumWidth < 50)
                                    errors.Add($"{screen.GetType().Name}.{dgv.Name}.{col.Name}: MinimumWidth={col.MinimumWidth} < 50.");
                            }
                        }
                    }
                }
                Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            }
            finally
            {
                foreach (var s in screens) s.Dispose();
            }
        });
    }

    [Fact]
    public void BangMauMilitaryTheme_VaManHinh_DatChuanTuongPhanWCAG()
    {
        var pairs = new (string Ten, Color Fg, Color Bg, double MinRatio)[]
        {
            ("Primary trên nền", MilitaryTheme.Primary, MilitaryTheme.Nen, 4.5),
            ("Primary trên trắng", MilitaryTheme.Primary, Color.White, 4.5),
            ("Primary trên Selection", MilitaryTheme.Primary, MilitaryTheme.Selection, 4.5),
            ("Trắng trên Secondary", Color.White, MilitaryTheme.Secondary, 4.5),
            ("Trắng trên Primary", Color.White, MilitaryTheme.Primary, 4.5),
            ("Trắng trên Danger", Color.White, MilitaryTheme.Danger, 4.5),
            ("MutedText trên MutedSurface", MilitaryTheme.MutedText, MilitaryTheme.MutedSurface, 2.2)
        };

        var errors = new List<string>();
        foreach (var (ten, fg, bg, minRatio) in pairs)
        {
            double ratio = TinhTyLeTuongPhan(fg, bg);
            if (ratio < minRatio)
                errors.Add($"{ten}: tỷ lệ tương phản {ratio:0.00}:1 < {minRatio:0.0}:1.");
        }

        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll19Screens();
            try
            {
                foreach (var screen in screens)
                {
                    PreparePreview(screen);
                    foreach (var lbl in WalkVisible(screen, screen is FrmMain).OfType<Label>())
                    {
                        if (string.IsNullOrWhiteSpace(lbl.Text)) continue;
                        Color bg = LayMauNenHieuDung(lbl);
                        double min = (lbl.Font.Bold && lbl.Font.Size >= 14f) || lbl.Font.Size >= 18f ? 3.0 : 4.5;
                        double ratio = TinhTyLeTuongPhan(lbl.ForeColor, bg);
                        if (ratio < min)
                            errors.Add($"{screen.GetType().Name}.{lbl.Name} ('{lbl.Text}'): tương phản {ratio:0.00}:1 < {min:0.0}:1.");
                    }
                }
            }
            finally
            {
                foreach (var s in screens) s.Dispose();
            }
        });

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void TatCaManHinh_NhatQuanFontChuVaPhanCapTieuDe()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll19Screens();
            try
            {
                var errors = new List<string>();
                foreach (var screen in screens)
                {
                    PreparePreview(screen);
                    foreach (var c in WalkVisible(screen, screen is FrmMain))
                    {
                        if (!string.Equals(c.Font.FontFamily.Name, "Segoe UI", StringComparison.OrdinalIgnoreCase))
                            errors.Add($"{screen.GetType().Name}.{c.Name}: dùng font '{c.Font.FontFamily.Name}' thay vì Segoe UI.");
                    }

                    if (screen is UserControl)
                    {
                        bool hasHeading = WalkVisible(screen).OfType<Label>()
                            .Any(l => l.Font.Bold && l.Font.Size >= 14f && !string.IsNullOrWhiteSpace(l.Text));
                        if (!hasHeading)
                            errors.Add($"{screen.GetType().Name}: thiếu tiêu đề chính đậm >= 14pt.");
                    }
                }
                Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            }
            finally
            {
                foreach (var s in screens) s.Dispose();
            }
        });
    }

    private static Color LayMauNenHieuDung(Control c)
    {
        for (Control? cur = c; cur != null; cur = cur.Parent)
        {
            if (cur.BackColor != Color.Transparent && cur.BackColor.A == 255)
                return cur.BackColor;
        }
        return SystemColors.Control;
    }

    private static double TinhTyLeTuongPhan(Color a, Color b)
    {
        double l1 = DoSangTuongDoi(a);
        double l2 = DoSangTuongDoi(b);
        return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
    }

    private static double DoSangTuongDoi(Color c)
    {
        static double Kenh(byte v)
        {
            double s = v / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Kenh(c.R) + 0.7152 * Kenh(c.G) + 0.0722 * Kenh(c.B);
    }
}
