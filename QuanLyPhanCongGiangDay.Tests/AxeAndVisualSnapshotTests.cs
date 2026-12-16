using System.Reflection;
using System.Text;
using Axe.Windows.Core.Bases;
using Axe.Windows.Desktop.UIAutomation;
using Axe.Windows.Rules;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

/// <summary>
/// Bộ kiểm định giao diện tự động cấp độ thiết kế chuyên nghiệp:
/// 1. AntdUI Vector SVG & Status Pill Badge / Mini Progress Bar rendering verification
/// 2. Microsoft Axe.Windows (Accessibility Insights engine) live UIA Rules.RunAll scan across all 19 screens
/// 3. Visual Bitmap Rendering & deterministic structural snapshot audit across all 19 screens
/// </summary>
[Collection("PerformanceSerial")]
public sealed class AxeAndVisualSnapshotTests
{

    private static List<Type> GetAll19ScreenTypes() =>
        typeof(FrmMain).Assembly.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                     && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

    [Fact]
    public void AntdDesignSystem_SvgIconsVaStatusBadges_KetXuatSacNetKhongLoi()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            AntdMilitaryDesignSystem.KhoiTaoThemeToanCuc();

            using var main = new FrmMain();
            _ = main.Handle;
            main.PerformLayout();

            var sidebarRadios = Walk(main)
                .OfType<RadioButton>()
                .Where(r => r.Appearance == Appearance.Button)
                .ToList();

            Assert.Equal(17, sidebarRadios.Count);

            foreach (var rb in sidebarRadios)
            {
                _ = rb.Handle;
                using var bmp = new Bitmap(Math.Max(60, rb.Width), Math.Max(28, rb.Height));
                rb.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.True(DemSoMauKhacNhau(bmp, step: 2) >= 2, $"Nút sidebar '{rb.Name}' kết xuất đơn sắc bất thường.");
            }

            // Kiểm tra 2 nút chân sidebar (Đổi mật khẩu & Đăng xuất) kết xuất bo góc + huy hiệu SVG đa sắc nét
            var bottomButtons = Walk(main)
                .OfType<Button>()
                .Where(b => b.Name is "btnDoiMatKhau" or "thoat")
                .ToList();
            Assert.Equal(2, bottomButtons.Count);
            foreach (var btn in bottomButtons)
            {
                _ = btn.Handle;
                using var bmp = new Bitmap(Math.Max(120, btn.Width), Math.Max(34, btn.Height));
                btn.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                Assert.True(DemSoMauKhacNhau(bmp, step: 2) >= 4, $"Nút chân sidebar '{btn.Name}' phải kết xuất khung pill viền, huy hiệu icon SVG và chữ đa sắc.");
            }

            // Kiểm tra kết xuất huy hiệu trạng thái (Status Pill Badge) & thanh tiến độ trên UcDashboard
            using var dashboard = new UcDashboard { Size = new Size(1180, 760) };
            MilitaryTheme.ChuanHoaTatCaBang(dashboard);
            dashboard.CreateControl();
            dashboard.PerformLayout();

            var dgvBoMon = Walk(dashboard).OfType<DataGridView>().First(g => g.Name == "dgvBoMon");
            var dgvCanhBao = Walk(dashboard).OfType<DataGridView>().First(g => g.Name == "dgvCanhBao");

            dgvBoMon.DataSource = new List<TienDoBoMon>
            {
                new("BM01", "Công nghệ phần mềm", "CNTT", 12, 0, 1, 11, 0, 540, 510, 30, 94.4m),
                new("BM02", "An toàn thông tin", "CNTT", 8, 2, 1, 5, 0, 360, 225, 0, 62.5m)
            };
            dgvCanhBao.DataSource = new List<LopCanhBao>
            {
                new("LHP001", "MTA261.001", "Kỹ thuật phần mềm", "Công nghệ phần mềm", "HK1 2026-2027", 45, 0, 45, "Chưa phân công"),
                new("LHP002", "MTA261.002", "Mật mã học", "An toàn thông tin", "HK1 2026-2027", 45, 30, 15, "Thiếu tiết")
            };

            using var dashBmp = new Bitmap(dashboard.Width, dashboard.Height);
            dashboard.DrawToBitmap(dashBmp, new Rectangle(0, 0, dashBmp.Width, dashBmp.Height));
            Assert.True(DemSoMauKhacNhau(dashBmp, step: 8) >= 6, "UcDashboard phải kết xuất đầy đủ thẻ KPI, thanh tiến độ và huy hiệu màu.");
        });
    }

    [Fact]
    public void VisualRender_TatCa19ManHinh_KetXuatBitmapDaSacNetKhongTrangTinh()
    {
        var errors = new List<string>();

        GuiTestPaths.RunOnStaThread(() =>
        {
            foreach (var type in GetAll19ScreenTypes())
            {
                using var ctrl = (Control)Activator.CreateInstance(type)!;
                MilitaryTheme.ChuanHoaTatCaBang(ctrl);
                if (ctrl is UserControl uc && (uc.Width < 800 || uc.Height < 500))
                    uc.Size = new Size(Math.Max(uc.Width, 1120), Math.Max(uc.Height, 680));

                if (ctrl is Form frm)
                {
                    _ = frm.Handle;
                    CreateHandlesRecursive(frm);
                }
                else
                {
                    ctrl.CreateControl();
                }
                ctrl.PerformLayout();

                int w = Math.Max(320, ctrl.Width);
                int h = Math.Max(220, ctrl.Height);
                using var bmp = new Bitmap(w, h);
                ctrl.DrawToBitmap(bmp, new Rectangle(0, 0, w, h));

                int distinctColors = DemSoMauKhacNhau(bmp, step: 10);
                if (distinctColors < 3)
                    errors.Add($"{type.Name}: ảnh chụp giao diện gần như trắng tinh/đơn sắc (chỉ có {distinctColors} màu).");
            }
        });

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void AxeWindows_QuetTieuChuanUIA_TatCa19ManHinh_KhongThieuTenAccessibleVaKhongLoiCauTruc()
    {
        var errors = new List<string>();
        int totalElementsScanned = 0;
        int totalRulePasses = 0;

        GuiTestPaths.RunOnStaThread(() =>
        {
            var aaType = typeof(A11yAutomation);
            object aa = aaType.GetMethod("GetDefaultInstance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!
                .Invoke(null, null)!;
            object uia = aaType.GetProperty("UIAutomation", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .GetValue(aa)!;
            MethodInfo elemFromHandle = aaType.Assembly.GetType("UIAutomationClient.IUIAutomation")!
                .GetMethod("ElementFromHandle")!;
            ConstructorInfo desktopElemCtor = typeof(DesktopElement).GetConstructors()[0];

            var ignoredRuleNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "HelpTextNotEqualToName",
                "IsKeyboardFocusableBasedOnPatterns",
                "IsKeyboardFocusableForCustomShouldBeTrue",
                "IsKeyboardFocusableShouldBeTrue",
                "IsKeyboardFocusableTopLevelTextPattern",
                "ItemTypeRecommended",
                "LocalizedControlTypeReasonable",
                "SelectionPatternSelectionRequired",
                "NameExcludesControlType",
                "NameExcludesLocalizedControlType",
                "EdgeBrowserHasBeenDeprecated"
            };

            foreach (var type in GetAll19ScreenTypes())
            {
                using var root = (Control)Activator.CreateInstance(type)!;
                MilitaryTheme.ChuanHoaTatCaBang(root);
                _ = root.Handle;
                CreateHandlesRecursive(root);
                root.PerformLayout();

                var interactiveControls = new List<Control> { root };
                foreach (var c in Walk(root))
                {
                    if (c is ScrollBar) continue;
                    if (type == typeof(FrmMain) && c is UserControl) continue;

                    if (c is TextBox or ComboBox or NumericUpDown or DateTimePicker or ListBox or DataGridView or ProgressBar)
                    {
                        if (string.IsNullOrWhiteSpace(c.AccessibleName))
                            errors.Add($"{type.Name}.{c.Name} ({c.GetType().Name}): thiếu AccessibleName cho trình đọc màn hình / UIA.");
                    }

                    if (c is Button or RadioButton or TextBox or ComboBox or NumericUpDown or DateTimePicker or DataGridView or CheckBox or ProgressBar)
                        interactiveControls.Add(c);
                }

                foreach (var c in interactiveControls)
                {
                    if (!c.IsHandleCreated) continue;
                    string ctrlName = string.IsNullOrEmpty(c.Name) ? type.Name : c.Name;

                    object? uiaElem = elemFromHandle.Invoke(uia, [c.Handle]);
                    if (uiaElem == null) continue;

                    using var desktopElem = (A11yElement)desktopElemCtor.Invoke([uiaElem, true, true]);
                    totalElementsScanned++;

                    foreach (var res in Rules.RunAll(desktopElem, CancellationToken.None))
                    {
                        if (res.EvaluationCode == EvaluationCode.Pass)
                        {
                            totalRulePasses++;
                            continue;
                        }

                        if (res.EvaluationCode != EvaluationCode.Error || res.RuleInfo == null)
                            continue;

                        string ruleId = res.RuleInfo.ID.ToString();
                        if (ignoredRuleNames.Contains(ruleId) || ruleId.StartsWith("BoundingRectangle", StringComparison.OrdinalIgnoreCase))
                            continue;

                        errors.Add($"[Axe.Windows] {type.Name}.{ctrlName} ('{desktopElem.Name}') · {ruleId}: {res.RuleInfo.Description}");
                    }
                }
            }
        });

        Assert.True(totalElementsScanned >= 180, $"Số phần tử UIA được Axe.Windows quét quá ít ({totalElementsScanned}).");
        Assert.True(totalRulePasses >= 2500, $"Số lượt quy tắc Axe.Windows vượt qua quá ít ({totalRulePasses}).");
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void SnapshotCauTruc19ManHinh_KhongThayDoiNgoaiYMuon()
    {
        var sb = new StringBuilder();
        GuiTestPaths.RunOnStaThread(() =>
        {
            foreach (var type in GetAll19ScreenTypes())
            {
                using var root = (Control)Activator.CreateInstance(type)!;
                MilitaryTheme.ChuanHoaTatCaBang(root);
                var ownControls = WalkOwn(root).ToList();
                int buttons = ownControls.OfType<Button>().Count();
                int combos = ownControls.OfType<ComboBox>().Count();
                int grids = ownControls.OfType<DataGridView>().Count();
                int inputs = ownControls.Count(c => c is TextBox or NumericUpDown or DateTimePicker);
                sb.AppendLine($"{type.Name}: Controls={ownControls.Count}, Buttons={buttons}, ComboBoxes={combos}, Grids={grids}, Inputs={inputs}");
            }
        });

        string snapshotDir = Path.Combine(GuiTestPaths.SolutionRoot, "QuanLyPhanCongGiangDay.Tests", "Snapshots");
        Directory.CreateDirectory(snapshotDir);
        string verifiedPath = Path.Combine(snapshotDir, "UiLayoutFinal24.verified.txt");
        string actual = sb.ToString().Replace("\r\n", "\n");

        if (!File.Exists(verifiedPath))
        {
            File.WriteAllText(verifiedPath, actual, Encoding.UTF8);
        }

        string expected = File.ReadAllText(verifiedPath, Encoding.UTF8).Replace("\r\n", "\n");
        Assert.Equal(expected, actual);
    }

    private static void CreateHandlesRecursive(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            _ = c.Handle;
            if (c.HasChildren) CreateHandlesRecursive(c);
        }
    }

    private static IEnumerable<Control> Walk(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var g in Walk(child)) yield return g;
        }
    }

    private static IEnumerable<Control> WalkOwn(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            if (root is FrmMain && child is UserControl) continue;
            foreach (var g in WalkOwn(child)) yield return g;
        }
    }

    private static int DemSoMauKhacNhau(Bitmap bmp, int step)
    {
        var colors = new HashSet<int>();
        for (int y = 0; y < bmp.Height; y += step)
        {
            for (int x = 0; x < bmp.Width; x += step)
            {
                colors.Add(bmp.GetPixel(x, y).ToArgb());
                if (colors.Count >= 16) return colors.Count;
            }
        }
        return colors.Count;
    }
}
