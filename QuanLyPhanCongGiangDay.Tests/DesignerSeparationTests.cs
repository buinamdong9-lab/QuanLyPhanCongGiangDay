using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class DesignerSeparationTests
{
    private static readonly HashSet<string> WinFormsControlTypes = new(StringComparer.Ordinal)
    {
        "Button", "Label", "TextBox", "ComboBox", "CheckBox", "RadioButton",
        "Panel", "TableLayoutPanel", "FlowLayoutPanel", "DataGridView",
        "PictureBox", "DateTimePicker", "NumericUpDown", "ListBox", "ProgressBar",
        "GroupBox", "TabControl", "TabPage", "SplitContainer", "MenuStrip",
        "StatusStrip", "ToolStrip", "RichTextBox", "LinkLabel"
    };

    private static readonly HashSet<string> LayoutMethods = new(StringComparer.Ordinal)
    {
        "SuspendLayout", "ResumeLayout", "BeginInit", "EndInit"
    };

    private static readonly HashSet<string> AllowedDesignerMethods = new(StringComparer.Ordinal)
    {
        "InitializeComponent", "Dispose"
    };

    private static readonly HashSet<string> ForbiddenDesignerIdentifiers = new(StringComparer.Ordinal)
    {
        "BLL", "DAL", "SqlConnection", "SqlCommand", "MessageBox", "Task", "MilitaryTheme"
    };

    private static readonly HashSet<string> AllowedUiFieldTypes = new(StringComparer.Ordinal)
    {
        "IContainer", "System.ComponentModel.IContainer",
        "DataGridViewColumn", "DataGridViewTextBoxColumn", "DataGridViewCheckBoxColumn",
        "DataGridViewComboBoxColumn", "DataGridViewButtonColumn", "DataGridViewLinkColumn",
        "DataGridViewImageColumn"
    };

    private static HashSet<string> GetGuiUserControlTypeNames()
    {
        return typeof(QuanLyPhanCongGiangDay.GUI.FrmMain).Assembly.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI" && t.IsSubclassOf(typeof(System.Windows.Forms.UserControl)))
            .Select(t => t.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    [Fact]
    public void MoiFormVaUserControl_PhaiLaPartial_CoFileDesignerVaGoiInitializeComponent()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetLogicFiles())
        {
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            foreach (var cls in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                if (!InheritsFormOrUserControl(cls)) continue;
                string fileName = Path.GetFileName(path);

                if (!cls.Modifiers.Any(m => m.IsKind(SyntaxKind.PartialKeyword)))
                    errors.Add($"{fileName}: class '{cls.Identifier.Text}' phải khai báo 'partial'.");

                string designerPath = Path.Combine(GuiTestPaths.GuiDirectory, $"{cls.Identifier.Text}.Designer.cs");
                if (!File.Exists(designerPath))
                {
                    errors.Add($"{fileName}: thiếu tệp '{cls.Identifier.Text}.Designer.cs'.");
                    continue;
                }

                var designerRoot = GuiTestPaths.ParseFile(designerPath).GetCompilationUnitRoot();
                bool hasInit = designerRoot.DescendantNodes().OfType<MethodDeclarationSyntax>()
                    .Any(m => m.Identifier.Text == "InitializeComponent");
                if (!hasInit)
                    errors.Add($"{Path.GetFileName(designerPath)}: thiếu hàm 'InitializeComponent()'.");

                foreach (var ctor in cls.Members.OfType<ConstructorDeclarationSyntax>())
                {
                    if (ctor.Initializer?.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword) == true) continue;
                    bool callsInit = ctor.DescendantNodes().OfType<InvocationExpressionSyntax>()
                        .Any(inv => inv.Expression is IdentifierNameSyntax id && id.Identifier.Text == "InitializeComponent");
                    if (!callsInit)
                        errors.Add($"{fileName}: constructor '{cls.Identifier.Text}' không gọi InitializeComponent().");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiFormVaUserControl_ChiDuocCoDungHaiFileCs_KhongCoPartialDuThuaVaKhongCoResxMoCoi()
    {
        var errors = new List<string>();
        var asm = typeof(QuanLyPhanCongGiangDay.GUI.FrmMain).Assembly;
        var screenTypes = asm.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                     && (t.IsSubclassOf(typeof(System.Windows.Forms.Form))
                         || t.IsSubclassOf(typeof(System.Windows.Forms.UserControl))))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(24, screenTypes.Count);
        var screenNames = screenTypes.Select(t => t.Name).ToHashSet(StringComparer.Ordinal);
        var classToFiles = new Dictionary<string, List<(string Path, ClassDeclarationSyntax Decl)>>(StringComparer.Ordinal);

        foreach (var path in GuiTestPaths.GetAllProjectCsFiles())
        {
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            foreach (var cls in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                if (!classToFiles.TryGetValue(cls.Identifier.Text, out var list))
                    classToFiles[cls.Identifier.Text] = list = new List<(string, ClassDeclarationSyntax)>();
                list.Add((path, cls));
            }
        }

        foreach (var screen in screenTypes)
        {
            string expectedLogic = Path.GetFullPath(Path.Combine(GuiTestPaths.GuiDirectory, $"{screen.Name}.cs"));
            string expectedDesigner = Path.GetFullPath(Path.Combine(GuiTestPaths.GuiDirectory, $"{screen.Name}.Designer.cs"));
            var matches = classToFiles.TryGetValue(screen.Name, out var found) ? found : new List<(string Path, ClassDeclarationSyntax Decl)>();

            var actualPaths = matches.Select(m => Path.GetFullPath(m.Path)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (!actualPaths.Contains(expectedLogic, StringComparer.OrdinalIgnoreCase))
                errors.Add($"{screen.Name}: thiếu tệp logic chính 'GUI/{screen.Name}.cs'.");
            if (!actualPaths.Contains(expectedDesigner, StringComparer.OrdinalIgnoreCase))
                errors.Add($"{screen.Name}: thiếu tệp thiết kế 'GUI/{screen.Name}.Designer.cs'.");

            foreach (var extraPath in actualPaths.Where(p =>
                !string.Equals(p, expectedLogic, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(p, expectedDesigner, StringComparison.OrdinalIgnoreCase)))
            {
                string rel = Path.GetRelativePath(GuiTestPaths.ProjectDirectory, extraPath);
                errors.Add($"{rel}: chứa partial class '{screen.Name}' dư thừa; Visual Studio sẽ coi tệp này là một WinForms Designer trắng tinh và tự sinh .resx trùng.");
            }

            if (actualPaths.Count != 2)
                errors.Add($"{screen.Name}: chỉ được phép có đúng 2 tệp .cs ({screen.Name}.cs và {screen.Name}.Designer.cs), hiện có {actualPaths.Count} tệp.");

            var logicDecl = matches.FirstOrDefault(m => string.Equals(Path.GetFullPath(m.Path), expectedLogic, StringComparison.OrdinalIgnoreCase)).Decl;
            if (logicDecl != null && !InheritsFormOrUserControl(logicDecl))
                errors.Add($"GUI/{screen.Name}.cs: phải khai báo kế thừa ': Form' hoặc ': UserControl'.");

            var designerDecl = matches.FirstOrDefault(m => string.Equals(Path.GetFullPath(m.Path), expectedDesigner, StringComparison.OrdinalIgnoreCase)).Decl;
            if (designerDecl != null && !designerDecl.DescendantNodes().OfType<MethodDeclarationSyntax>().Any(m => m.Identifier.Text == "InitializeComponent"))
                errors.Add($"GUI/{screen.Name}.Designer.cs: thiếu hàm InitializeComponent().");
        }

        foreach (var path in GuiTestPaths.GetLogicFiles())
        {
            string fileName = Path.GetFileName(path);
            string baseName = Path.GetFileNameWithoutExtension(path);
            if (screenNames.Contains(baseName)) continue;

            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            foreach (var cls in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                if (screenNames.Contains(cls.Identifier.Text))
                    errors.Add($"GUI/{fileName}: không được khai báo partial class '{cls.Identifier.Text}' tách lẻ khỏi màn hình chính.");

                bool inheritsDesignable = cls.BaseList?.Types.Any(t =>
                    ExtractShortTypeName(t.Type) is "Form" or "UserControl" or "Control" or "Component") == true;
                if (inheritsDesignable)
                    errors.Add($"GUI/{fileName}: tệp phụ '{cls.Identifier.Text}' kế thừa Control/Component nên Visual Studio sẽ mở Designer trắng.");
            }
        }

        foreach (var resxPath in GuiTestPaths.GetAllProjectResxFiles())
        {
            string rel = Path.GetRelativePath(GuiTestPaths.ProjectDirectory, resxPath);
            string dir = Path.GetDirectoryName(Path.GetFullPath(resxPath)) ?? "";
            string baseName = Path.GetFileNameWithoutExtension(resxPath);
            string designerCounterpart = Path.Combine(GuiTestPaths.GuiDirectory, $"{baseName}.Designer.cs");

            if (!string.Equals(dir, Path.GetFullPath(GuiTestPaths.GuiDirectory), StringComparison.OrdinalIgnoreCase)
                || !screenNames.Contains(baseName)
                || !File.Exists(designerCounterpart))
            {
                errors.Add($"{rel}: tệp .resx mồ côi hoặc trùng lặp không khớp '<Screen>.Designer.cs' hợp lệ.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void FileLogicCs_KhongDuocKhoiTaoControlHoacSuaCayBoCuc()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetLogicFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();

            foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
            {
                string typeName = ExtractShortTypeName(creation.Type);
                if (WinFormsControlTypes.Contains(typeName))
                    errors.Add($"{fileName} (L{LineOf(creation)}): khởi tạo UI control '{typeName}' trong file logic .cs.");
            }

            foreach (var inv in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                string call = inv.Expression.ToString();
                if (inv.Expression is MemberAccessExpressionSyntax ma)
                {
                    string member = ma.Name.Identifier.Text;
                    string exprText = ma.Expression.ToString();
                    if ((member is "Add" or "AddRange") &&
                        (exprText.EndsWith(".Controls", StringComparison.Ordinal) || exprText == "Controls"
                         || exprText.EndsWith(".RowStyles", StringComparison.Ordinal)
                         || exprText.EndsWith(".ColumnStyles", StringComparison.Ordinal)))
                    {
                        errors.Add($"{fileName} (L{LineOf(inv)}): sửa cây bố cục '{call}' trong file logic .cs.");
                    }
                    else if (LayoutMethods.Contains(member))
                    {
                        errors.Add($"{fileName} (L{LineOf(inv)}): gọi '{member}' trong file logic .cs.");
                    }
                }
            }

            foreach (var assign in root.DescendantNodes().OfType<AssignmentExpressionSyntax>())
            {
                string left = assign.Left.ToString();
                if (left is "AutoScaleDimensions" or "AutoScaleMode" or "this.AutoScaleDimensions" or "this.AutoScaleMode")
                    errors.Add($"{fileName} (L{LineOf(assign)}): gán '{left}' trong file logic .cs.");
            }

            foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                if (method.Identifier.Text == "InitializeComponent")
                    errors.Add($"{fileName} (L{LineOf(method)}): định nghĩa InitializeComponent() trong file logic .cs.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void FileLogicCs_KhongDuocTaoCotDataGridViewTinh()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetLogicFiles())
        {
            string fileName = Path.GetFileName(path);
            bool isDynamicReportSwitcher = string.Equals(fileName, "UcThongKe.cs", StringComparison.OrdinalIgnoreCase);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();

            foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
            {
                string typeName = ExtractShortTypeName(creation.Type);
                if (!typeName.StartsWith("DataGridView", StringComparison.Ordinal) || !typeName.EndsWith("Column", StringComparison.Ordinal))
                    continue;
                if (isDynamicReportSwitcher && IsInsideMethod(creation, "CauHinhCot", "Cot"))
                    continue;

                errors.Add($"{fileName} (L{LineOf(creation)}): tạo cột '{typeName}' trong file logic .cs thay vì .Designer.cs.");
            }

            foreach (var inv in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (inv.Expression is MemberAccessExpressionSyntax ma
                    && ma.Name.Identifier.Text is "Add" or "AddRange"
                    && ma.Expression.ToString().EndsWith(".Columns", StringComparison.Ordinal))
                {
                    if (isDynamicReportSwitcher && IsInsideMethod(inv, "CauHinhCot"))
                        continue;

                    errors.Add($"{fileName} (L{LineOf(inv)}): thêm cột lưới tĩnh '{ma}' trong file logic .cs thay vì .Designer.cs.");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void FileDesignerCs_KhongDuocChuaLogicNghiepVuHoacTruyCapDuLieu()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();

            foreach (var u in root.Usings)
            {
                string ns = u.Name?.ToString() ?? "";
                if (ns.Contains(".BLL", StringComparison.Ordinal) || ns.Contains(".DAL", StringComparison.Ordinal)
                    || ns.Contains(".DTO", StringComparison.Ordinal) || ns.Contains("SqlClient", StringComparison.Ordinal)
                    || ns == "System.Data" || ns.Contains("BCrypt", StringComparison.Ordinal))
                {
                    errors.Add($"{fileName} (L{LineOf(u)}): chứa using '{ns}' không thuộc lớp thiết kế.");
                }
            }

            foreach (var id in root.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                if (ForbiddenDesignerIdentifiers.Contains(id.Identifier.Text))
                    errors.Add($"{fileName} (L{LineOf(id)}): tham chiếu '{id.Identifier.Text}' không hợp lệ trong .Designer.cs.");
            }

            foreach (var method in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
            {
                string name = method.Identifier.Text;
                if (!AllowedDesignerMethods.Contains(name))
                    errors.Add($"{fileName} (L{LineOf(method)}): chứa phương thức xử lý '{name}' trong .Designer.cs.");
            }

            var guiUserControls = GetGuiUserControlTypeNames();
            foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
            {
                string typeName = ExtractShortTypeName(field.Declaration.Type);
                if (!WinFormsControlTypes.Contains(typeName)
                    && !AllowedUiFieldTypes.Contains(typeName)
                    && !guiUserControls.Contains(typeName))
                {
                    errors.Add($"{fileName} (L{LineOf(field)}): khai báo trường trạng thái/dữ liệu '{typeName}' trong .Designer.cs.");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void FileLogicGui_KhongDuocTruyVanSqlTrucTiep()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetAllGuiCsFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();

            foreach (var creation in root.DescendantNodes().OfType<ObjectCreationExpressionSyntax>())
            {
                string typeName = ExtractShortTypeName(creation.Type);
                if (typeName is "SqlConnection" or "SqlCommand" or "SqlDataAdapter")
                    errors.Add($"{fileName} (L{LineOf(creation)}): truy vấn SQL trực tiếp bằng '{typeName}' ở tầng GUI.");
            }

            foreach (var id in root.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                if (id.Identifier.ValueText is "SqlException" or "SqlClient")
                    errors.Add($"{fileName} (L{LineOf(id)}): phụ thuộc trực tiếp '{id.Identifier.ValueText}' ở tầng GUI.");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    private static bool InheritsFormOrUserControl(ClassDeclarationSyntax cls)
    {
        if (cls.BaseList == null) return false;
        return cls.BaseList.Types.Any(t =>
            ExtractShortTypeName(t.Type) is "Form" or "UserControl");
    }

    private static bool IsInsideMethod(SyntaxNode node, params string[] methodNames)
    {
        var method = node.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault();
        return method != null && methodNames.Contains(method.Identifier.Text, StringComparer.Ordinal);
    }

    private static string ExtractShortTypeName(TypeSyntax type) => type switch
    {
        IdentifierNameSyntax id => id.Identifier.Text,
        QualifiedNameSyntax q => q.Right.Identifier.Text,
        GenericNameSyntax g => g.Identifier.Text,
        _ => type.ToString()
    };

    private static int LineOf(SyntaxNode node) =>
        node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
}
