using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

[Collection("PerformanceSerial")]
public sealed class DesignerPreviewTests
{
    [Fact]
    public void MoiFormVaUserControl_PhaiCoConstructorCongKhaiKhongThamSo_VaResxKhopTaiNguyen()
    {
        var errors = new List<string>();
        var asm = typeof(FrmMain).Assembly;
        var guiTypes = asm.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                     && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(24, guiTypes.Count);

        foreach (var type in guiTypes)
        {
            if (type.GetConstructor(Type.EmptyTypes) == null)
                errors.Add($"{type.Name}: thiếu constructor public không tham số '{type.Name}()' để mở WinForms Designer.");
        }

        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            string resxPath = path.Replace(".Designer.cs", ".resx", StringComparison.OrdinalIgnoreCase);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();

            var resKeys = root.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Where(i => i.Expression is MemberAccessExpressionSyntax ma
                         && ma.Name.Identifier.Text == "GetObject"
                         && ma.Expression.ToString() == "resources")
                .Select(i => i.ArgumentList.Arguments.FirstOrDefault()?.Expression.ToString().Trim('"'))
                .Where(k => !string.IsNullOrEmpty(k))
                .ToList();

            if (resKeys.Count == 0) continue;

            if (!File.Exists(resxPath))
            {
                errors.Add($"{fileName}: gọi resources.GetObject(...) nhưng thiếu tệp '{Path.GetFileName(resxPath)}'.");
                continue;
            }

            string resxContent = File.ReadAllText(resxPath);
            foreach (var key in resKeys)
            {
                if (!resxContent.Contains($"name=\"{key}\"", StringComparison.Ordinal))
                    errors.Add($"{fileName}: key tài nguyên '{key}' không tồn tại trong '{Path.GetFileName(resxPath)}'.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiManHinh_PhaiCoControlHienThiVaKichThuocThietKe_KhongDuocTrangTinh()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null)
            {
                errors.Add($"{fileName}: thiếu InitializeComponent().");
                continue;
            }

            bool hasControlsAdd = init.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Any(i => i.Expression is MemberAccessExpressionSyntax ma
                       && ma.Name.Identifier.Text == "Add"
                       && (ma.Expression.ToString() == "Controls" || ma.Expression.ToString().EndsWith(".Controls", StringComparison.Ordinal)));
            if (!hasControlsAdd)
                errors.Add($"{fileName}: InitializeComponent() không thêm bất kỳ control nào vào Controls (Designer sẽ trắng tinh).");

            bool hasExplicitSize = init.DescendantNodes().OfType<AssignmentExpressionSyntax>()
                .Any(a => a.Left is IdentifierNameSyntax id && id.Identifier.Text is "Size" or "ClientSize");
            if (!hasExplicitSize)
                errors.Add($"{fileName}: chưa gán Size hoặc ClientSize cho màn hình gốc.");
        }

        GuiTestPaths.RunOnStaThread(() =>
        {
            var asm = typeof(FrmMain).Assembly;
            var guiTypes = asm.GetTypes()
                .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                         && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
                .OrderBy(t => t.Name, StringComparer.Ordinal)
                .ToList();

            foreach (var type in guiTypes)
            {
                using var root = (Control)Activator.CreateInstance(type)!;
                PrepareForPreview(root);

                if (root.ClientSize.Width < 300 || root.ClientSize.Height < 200)
                    errors.Add($"{type.Name}: ClientSize xem trước quá nhỏ ({root.ClientSize.Width}x{root.ClientSize.Height}), có thể bị co thành khung trắng.");

                int visibleChildCount = WalkOwnScreen(root).Count(c =>
                    c is not ScrollBar
                    && IsEffectivelyVisible(c, root)
                    && c.Width > 0 && c.Height > 0
                    && !(c is Label lbl && string.IsNullOrEmpty(lbl.Text)));
                if (visibleChildCount == 0)
                    errors.Add($"{type.Name}: không có control hiển thị nào trong cây xem trước (màn hình trắng tinh).");

                foreach (var dgv in WalkOwnScreen(root).OfType<DataGridView>())
                {
                    if (dgv.Columns.Count == 0)
                        errors.Add($"{type.Name}.{dgv.Name}: không có cột hiển thị ở chế độ xem trước.");
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        if (string.IsNullOrWhiteSpace(col.HeaderText))
                            errors.Add($"{type.Name}.{dgv.Name}.{col.Name}: cột thiếu HeaderText hiển thị.");
                    }
                }
            }
        });

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiDataGridViewTrongDesigner_PhaiCoCotVaStyleHienThiNgayTaiCheDoXemTruoc()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null) continue;

            var gridFields = root.DescendantNodes().OfType<FieldDeclarationSyntax>()
                .Where(f => f.Declaration.Type.ToString().EndsWith("DataGridView", StringComparison.Ordinal))
                .SelectMany(f => f.Declaration.Variables)
                .Select(v => v.Identifier.Text)
                .ToList();

            var invocations = init.DescendantNodes().OfType<InvocationExpressionSyntax>().ToList();
            var assignments = init.DescendantNodes().OfType<AssignmentExpressionSyntax>().ToList();

            foreach (var grid in gridFields)
            {
                bool hasColumns = invocations.Any(i => i.Expression is MemberAccessExpressionSyntax ma
                    && ma.Name.Identifier.Text is "Add" or "AddRange"
                    && ma.Expression.ToString() == $"{grid}.Columns");
                bool hasBg = assignments.Any(a => a.Left.ToString() == $"{grid}.BackgroundColor");
                bool hasHeaderStyle = assignments.Any(a => a.Left.ToString().StartsWith($"{grid}.ColumnHeadersDefaultCellStyle", StringComparison.Ordinal));

                if (!hasColumns)
                    errors.Add($"{fileName}: lưới '{grid}' thiếu {grid}.Columns.AddRange(...) trong Designer nên xem trước sẽ trống cột.");
                if (!hasBg)
                    errors.Add($"{fileName}: lưới '{grid}' thiếu {grid}.BackgroundColor trong Designer.");
                if (!hasHeaderStyle)
                    errors.Add($"{fileName}: lưới '{grid}' thiếu {grid}.ColumnHeadersDefaultCellStyle trong Designer.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiCotCoDataPropertyName_PhaiCoMetadataUserAddedColumnTrongResx()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            string resxPath = path.Replace(".Designer.cs", ".resx", StringComparison.OrdinalIgnoreCase);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null) continue;

            var boundCols = init.DescendantNodes().OfType<AssignmentExpressionSyntax>()
                .Where(a => a.Left is MemberAccessExpressionSyntax ma
                         && ma.Name.Identifier.Text == "DataPropertyName"
                         && ma.Expression is IdentifierNameSyntax)
                .Select(a => ((IdentifierNameSyntax)((MemberAccessExpressionSyntax)a.Left).Expression).Identifier.Text)
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (boundCols.Count == 0) continue;
            if (!File.Exists(resxPath))
            {
                errors.Add($"{fileName}: có {boundCols.Count} cột gắn DataPropertyName nhưng thiếu '{Path.GetFileName(resxPath)}'.");
                continue;
            }

            var doc = XDocument.Load(resxPath);
            var metadataValues = doc.Root?.Elements("metadata")
                .Where(e => (string?)e.Attribute("name") is string n && n.EndsWith(".UserAddedColumn", StringComparison.Ordinal))
                .ToDictionary(
                    e => (string)e.Attribute("name")!,
                    e => e.Element("value")?.Value.Trim() ?? "",
                    StringComparer.Ordinal)
                ?? new Dictionary<string, string>(StringComparer.Ordinal);

            foreach (var col in boundCols)
            {
                string key = $"{col}.UserAddedColumn";
                if (!metadataValues.TryGetValue(key, out var val) || !string.Equals(val, "True", StringComparison.OrdinalIgnoreCase))
                    errors.Add($"{Path.GetFileName(resxPath)}: thiếu metadata '<metadata name=\"{key}\"><value>True</value></metadata>' nên VS Designer sẽ tự xóa cột '{col}' khi lưu.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void CheDoXemTruocDesigner_TatCa18ManHinh_KhongBiCatXenKhongBiChongDeVaHienThiDayDu()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var asm = typeof(FrmMain).Assembly;
            var guiTypes = asm.GetTypes()
                .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                         && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
                .OrderBy(t => t.Name, StringComparer.Ordinal)
                .ToList();

            Assert.Equal(24, guiTypes.Count);
            var errors = new List<string>();

            foreach (var type in guiTypes)
            {
                using var root = (Control)Activator.CreateInstance(type)!;
                PrepareForPreview(root);

                CheckPreviewHierarchy(type.Name, root, errors);
            }

            Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
        });
    }

    private static void CheckPreviewHierarchy(string screenName, Control root, List<string> errors)
    {
        foreach (var pic in WalkAll(root).OfType<PictureBox>())
        {
            if (pic.Image == null || pic.Image.Width <= 0)
                errors.Add($"{screenName}.{pic.Name}: PictureBox không có ảnh khi mở xem trước.");
        }

        foreach (var dgv in WalkAll(root).OfType<DataGridView>())
        {
            if (!IsEffectivelyVisible(dgv, root)) continue;
            if (dgv.Columns.Count == 0)
                errors.Add($"{screenName}.{dgv.Name}: DataGridView không có cột nào ở chế độ xem trước.");
            if (dgv.Width < 200 || dgv.Height < 60)
                errors.Add($"{screenName}.{dgv.Name}: DataGridView bị co nhỏ ({dgv.Width}x{dgv.Height}).");
        }

        bool insideMainForm = root is FrmMain;
        foreach (var ctrl in WalkAll(root))
        {
            if (ctrl is ScrollBar) continue;
            if (insideMainForm && ctrl is UserControl && !IsSelfVisible(ctrl)) continue;
            if (!IsEffectivelyVisible(ctrl, root)) continue;

            if (ctrl is Label lbl && string.IsNullOrEmpty(lbl.Text)) continue;

            if (ctrl.Width <= 0 || ctrl.Height <= 0)
                errors.Add($"{screenName}.{ctrl.Name} ({ctrl.GetType().Name}): kích thước bằng 0 ({ctrl.Width}x{ctrl.Height}).");

            if (ctrl is Button or TextBox or ComboBox or NumericUpDown or DateTimePicker)
            {
                if (ctrl.Width < 24 || ctrl.Height < 20)
                    errors.Add($"{screenName}.{ctrl.Name} ({ctrl.GetType().Name}): control bị bóp quá nhỏ ({ctrl.Width}x{ctrl.Height}).");
            }

            if (!HasScrollableAncestor(ctrl, root))
            {
                Rectangle inRoot = ToRootBounds(ctrl, root);
                if (inRoot.Right > root.ClientSize.Width + 2 || inRoot.Bottom > root.ClientSize.Height + 2)
                {
                    errors.Add($"{screenName}.{ctrl.Name} ({ctrl.GetType().Name}): vượt khung xem trước ({inRoot.Right},{inRoot.Bottom} > {root.ClientSize.Width}x{root.ClientSize.Height}).");
                }
            }
        }

        CheckSiblingOverlaps(screenName, root, errors);
    }

    private static void CheckSiblingOverlaps(string screenName, Control parent, List<string> errors)
    {
        var visibleSiblings = new List<Control>();
        foreach (Control child in parent.Controls)
        {
            if (child is ScrollBar) continue;
            if (!IsSelfVisible(child) || child.Width <= 0 || child.Height <= 0) continue;
            if (child is Label lbl && string.IsNullOrEmpty(lbl.Text)) continue;
            visibleSiblings.Add(child);
            CheckSiblingOverlaps(screenName, child, errors);
        }

        if (parent is not (Panel or TableLayoutPanel or FlowLayoutPanel or Form or UserControl))
            return;

        for (int i = 0; i < visibleSiblings.Count; i++)
        {
            for (int j = i + 1; j < visibleSiblings.Count; j++)
            {
                var a = visibleSiblings[i];
                var b = visibleSiblings[j];
                if (a.Bounds.IntersectsWith(b.Bounds))
                {
                    var inter = Rectangle.Intersect(a.Bounds, b.Bounds);
                    if (inter.Width > 1 && inter.Height > 1)
                    {
                        errors.Add($"{screenName} [{parent.Name}]: '{a.Name}' {a.Bounds} chồng đè '{b.Name}' {b.Bounds}.");
                    }
                }
            }
        }
    }

    private static void PrepareForPreview(Control root)
    {
        if (root is Form form)
        {
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-32000, -32000);
            form.Opacity = 0;
            form.WindowState = FormWindowState.Normal;
            _ = form.Handle;
            CreateChildHandles(form);
        }
        else
        {
            root.CreateControl();
        }
        root.PerformLayout();
    }

    private static readonly System.Reflection.MethodInfo GetControlStateMethod =
        typeof(Control).GetMethod("GetState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;

    private static bool IsSelfVisible(Control ctrl) =>
        (bool)GetControlStateMethod.Invoke(ctrl, new object[] { 2 })!;

    private static void CreateChildHandles(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            if (IsSelfVisible(child))
            {
                _ = child.Handle;
                if (child.HasChildren) CreateChildHandles(child);
                child.PerformLayout();
            }
        }
    }

    private static IEnumerable<Control> WalkAll(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var g in WalkAll(child)) yield return g;
        }
    }

    private static IEnumerable<Control> WalkOwnScreen(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            if (root is FrmMain && child is UserControl) continue;
            foreach (var g in WalkOwnScreen(child)) yield return g;
        }
    }

    private static bool IsEffectivelyVisible(Control ctrl, Control stopAt)
    {
        for (Control? cur = ctrl; cur != null; cur = cur.Parent)
        {
            if (ReferenceEquals(cur, stopAt)) return true;
            if (!IsSelfVisible(cur)) return false;
        }
        return true;
    }

    private static bool HasScrollableAncestor(Control ctrl, Control root)
    {
        for (Control? cur = ctrl.Parent; cur != null && !ReferenceEquals(cur, root); cur = cur.Parent)
        {
            if (cur is ScrollableControl sc && sc.AutoScroll) return true;
        }
        return false;
    }

    private static Rectangle ToRootBounds(Control ctrl, Control root)
    {
        var pt = new Point(0, 0);
        for (Control? cur = ctrl; cur != null && !ReferenceEquals(cur, root); cur = cur.Parent)
            pt.Offset(cur.Location);
        return new Rectangle(pt, ctrl.Size);
    }
}
