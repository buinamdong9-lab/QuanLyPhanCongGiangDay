using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class DesignerCodeDomComplianceTests
{
    [Fact]
    public void TatCaFileDesigner_KhongCoLoiCuPhapCSharp()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            var tree = GuiTestPaths.ParseFile(path);
            foreach (var d in tree.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error))
                errors.Add($"{Path.GetFileName(path)} (L{d.Location.GetLineSpan().StartLinePosition.Line + 1}): {d.GetMessage()}");
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void InitializeComponent_KhongChuaVongLapDieuKienTryHoacLambda()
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

            foreach (var node in init.DescendantNodes())
            {
                string? reason = node switch
                {
                    ForStatementSyntax => "vòng lặp for",
                    ForEachStatementSyntax => "vòng lặp foreach",
                    WhileStatementSyntax => "vòng lặp while",
                    DoStatementSyntax => "vòng lặp do-while",
                    IfStatementSyntax => "câu lệnh if",
                    SwitchStatementSyntax or SwitchExpressionSyntax => "switch",
                    ConditionalExpressionSyntax => "toán tử ?:",
                    TryStatementSyntax => "try/catch",
                    UsingStatementSyntax => "using statement",
                    LocalFunctionStatementSyntax => "hàm cục bộ",
                    LambdaExpressionSyntax => "biểu thức lambda (=>)",
                    AnonymousMethodExpressionSyntax => "delegate ẩn danh",
                    AwaitExpressionSyntax => "await",
                    InitializerExpressionSyntax initExpr when initExpr.IsKind(SyntaxKind.ObjectInitializerExpression)
                        => "object initializer { ... }",
                    _ => null
                };

                if (reason != null)
                {
                    int line = node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                    errors.Add($"{fileName} (L{line}): chứa {reason} không tương thích WinForms Designer.");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void InitializeComponent_MoiDongToiDaMotCauLenh()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init?.Body == null) continue;

            var byLine = new Dictionary<int, List<StatementSyntax>>();
            foreach (var stmt in init.Body.Statements)
            {
                int line = stmt.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                if (!byLine.TryGetValue(line, out var list))
                    byLine[line] = list = new List<StatementSyntax>();
                list.Add(stmt);
            }

            foreach (var kv in byLine.Where(x => x.Value.Count > 1))
                errors.Add($"{fileName} (L{kv.Key}): gộp {kv.Value.Count} câu lệnh trên cùng một dòng trong InitializeComponent().");
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void TatCaTruongControlVaCotTrongDesigner_DeuDuocKhoiTaoTrongInitializeComponent()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null) continue;

            var assignedFields = init.DescendantNodes()
                .OfType<AssignmentExpressionSyntax>()
                .Where(a => a.Right is ObjectCreationExpressionSyntax)
                .Select(a => a.Left switch
                {
                    IdentifierNameSyntax id => id.Identifier.Text,
                    MemberAccessExpressionSyntax ma when ma.Expression is ThisExpressionSyntax => ma.Name.Identifier.Text,
                    _ => ""
                })
                .Where(name => !string.IsNullOrEmpty(name))
                .ToHashSet(StringComparer.Ordinal);

            foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
            {
                foreach (var variable in field.Declaration.Variables)
                {
                    string name = variable.Identifier.Text;
                    if (name == "components") continue;
                    if (!assignedFields.Contains(name))
                        errors.Add($"{fileName}: trường '{name}' khai báo trong Designer nhưng không được khởi tạo trong InitializeComponent().");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void InitializeComponent_KhongChuaToanTuNullForgiving_VaKhongDungControlsAddRange()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null) continue;

            foreach (var bang in init.DescendantNodes().OfType<PostfixUnaryExpressionSyntax>()
                .Where(p => p.IsKind(SyntaxKind.SuppressNullableWarningExpression)))
            {
                errors.Add($"{fileName} (L{LineOf(bang)}): chứa toán tử '!' trong InitializeComponent() gây lỗi WinForms CodeDOM.");
            }

            foreach (var inv in init.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (inv.Expression is MemberAccessExpressionSyntax ma
                    && ma.Name.Identifier.Text == "AddRange"
                    && (ma.Expression.ToString().EndsWith(".Controls", StringComparison.Ordinal) || ma.Expression.ToString() == "Controls"))
                {
                    errors.Add($"{fileName} (L{LineOf(inv)}): dùng Controls.AddRange(...) thay vì Controls.Add(...) từng phần tử.");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void InitializeComponent_PhaiTuanThuThuTuChuanCodeDom_4GiaiDoan()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var fieldNames = GetFieldTypes(root).Keys.ToHashSet(StringComparer.Ordinal);
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init?.Body == null) continue;

            var stmts = init.Body.Statements;
            int phase = 1; // 1 = declarations/new, 2 = SuspendLayout/BeginInit, 3 = props/Adds/events, 4 = ResumeLayout/PerformLayout/EndInit
            foreach (var stmt in stmts)
            {
                int stmtPhase = ClassifyCodeDomPhase(stmt, fieldNames);
                if (stmtPhase == 0)
                {
                    errors.Add($"{fileName} (L{LineOf(stmt)}): câu lệnh không chuẩn CodeDOM trong InitializeComponent(): {stmt}");
                    continue;
                }

                if (stmtPhase < phase)
                {
                    errors.Add($"{fileName} (L{LineOf(stmt)}): vi phạm thứ tự 4 giai đoạn CodeDOM (gặp pha {stmtPhase} sau khi đã sang pha {phase}): {stmt.ToString().Trim()}");
                }
                else
                {
                    phase = stmtPhase;
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiContainerVaISupportInitialize_PhaiCoCapSuspendResumeVaBeginEndInit()
    {
        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init?.Body == null) continue;

            var fieldTypes = GetFieldTypes(root);
            var invocations = init.DescendantNodes().OfType<InvocationExpressionSyntax>().ToList();

            bool hasRootSuspend = invocations.Any(i => i.Expression is IdentifierNameSyntax id && id.Identifier.Text == "SuspendLayout");
            bool hasRootResume = invocations.Any(i => i.Expression is IdentifierNameSyntax id && id.Identifier.Text == "ResumeLayout");
            if (!hasRootSuspend) errors.Add($"{fileName}: thiếu SuspendLayout() cho Form/UserControl gốc.");
            if (!hasRootResume) errors.Add($"{fileName}: thiếu ResumeLayout(...) cho Form/UserControl gốc.");

            var containersWithChildren = invocations
                .Where(i => i.Expression is MemberAccessExpressionSyntax ma
                         && ma.Name.Identifier.Text == "Add"
                         && ma.Expression is MemberAccessExpressionSyntax target
                         && target.Name.Identifier.Text == "Controls"
                         && target.Expression is IdentifierNameSyntax)
                .Select(i => ((IdentifierNameSyntax)((MemberAccessExpressionSyntax)((MemberAccessExpressionSyntax)i.Expression).Expression).Expression).Identifier.Text)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var container in containersWithChildren)
            {
                if (!fieldTypes.TryGetValue(container, out var tName)
                    || tName is not ("Panel" or "TableLayoutPanel" or "FlowLayoutPanel" or "GroupBox" or "TabControl" or "TabPage"))
                {
                    continue;
                }

                bool susp = invocations.Any(i => i.Expression is MemberAccessExpressionSyntax ma
                    && ma.Expression.ToString() == container && ma.Name.Identifier.Text == "SuspendLayout");
                bool res = invocations.Any(i => i.Expression is MemberAccessExpressionSyntax ma
                    && ma.Expression.ToString() == container && ma.Name.Identifier.Text == "ResumeLayout");

                if (!susp) errors.Add($"{fileName}: thiếu {container}.SuspendLayout().");
                if (!res) errors.Add($"{fileName}: thiếu {container}.ResumeLayout(...).");
            }

            foreach (var kv in fieldTypes.Where(kv => kv.Value is "DataGridView" or "PictureBox" or "NumericUpDown" or "SplitContainer"))
            {
                string fName = kv.Key;
                bool beg = invocations.Any(i => i.Expression is MemberAccessExpressionSyntax ma
                    && ma.Name.Identifier.Text == "BeginInit" && ma.Expression.ToString().Contains(fName, StringComparison.Ordinal));
                bool end = invocations.Any(i => i.Expression is MemberAccessExpressionSyntax ma
                    && ma.Name.Identifier.Text == "EndInit" && ma.Expression.ToString().Contains(fName, StringComparison.Ordinal));

                if (!beg) errors.Add($"{fileName}: thiếu BeginInit() cho '{fName}' ({kv.Value}).");
                if (!end) errors.Add($"{fileName}: thiếu EndInit() cho '{fName}' ({kv.Value}).");
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    [Fact]
    public void MoiControlVaCotTrongDesigner_PhaiGanName_VaKhongMoCoi()
    {
        var guiUserControls = typeof(QuanLyPhanCongGiangDay.GUI.FrmMain).Assembly.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI" && t.IsSubclassOf(typeof(System.Windows.Forms.UserControl)))
            .Select(t => t.Name)
            .ToHashSet(StringComparer.Ordinal);

        var errors = new List<string>();
        foreach (var path in GuiTestPaths.GetDesignerFiles())
        {
            string fileName = Path.GetFileName(path);
            var root = GuiTestPaths.ParseFile(path).GetCompilationUnitRoot();
            var init = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .FirstOrDefault(m => m.Identifier.Text == "InitializeComponent");
            if (init == null) continue;

            var fieldTypes = GetFieldTypes(root);
            var nameAssigned = init.DescendantNodes().OfType<AssignmentExpressionSyntax>()
                .Where(a => a.Left is MemberAccessExpressionSyntax ma && ma.Name.Identifier.Text == "Name" && ma.Expression is IdentifierNameSyntax)
                .ToDictionary(
                    a => ((IdentifierNameSyntax)((MemberAccessExpressionSyntax)a.Left).Expression).Identifier.Text,
                    a => a.Right.ToString().Trim('"'),
                    StringComparer.Ordinal);

            var addedControls = init.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Where(i => i.Expression is MemberAccessExpressionSyntax ma
                         && ma.Name.Identifier.Text is "Add" or "AddRange"
                         && (ma.Expression.ToString().EndsWith(".Controls", StringComparison.Ordinal) || ma.Expression.ToString() == "Controls"))
                .SelectMany(i => i.ArgumentList.Arguments.Take(1))
                .Select(arg => arg.Expression.ToString())
                .ToHashSet(StringComparer.Ordinal);

            var addedColumns = init.DescendantNodes().OfType<InvocationExpressionSyntax>()
                .Where(i => i.Expression is MemberAccessExpressionSyntax ma
                         && ma.Name.Identifier.Text is "Add" or "AddRange"
                         && ma.Expression.ToString().EndsWith(".Columns", StringComparison.Ordinal))
                .SelectMany(i => i.DescendantNodes().OfType<IdentifierNameSyntax>())
                .Select(id => id.Identifier.Text)
                .ToHashSet(StringComparer.Ordinal);

            foreach (var kv in fieldTypes)
            {
                string field = kv.Key;
                string type = kv.Value;
                if (field == "components" || type is "IContainer" or "System.ComponentModel.IContainer") continue;

                if (!nameAssigned.TryGetValue(field, out var assignedName) || assignedName != field)
                    errors.Add($"{fileName}: chưa gán {field}.Name = \"{field}\".");

                bool isColumn = type.EndsWith("Column", StringComparison.Ordinal);
                if (isColumn)
                {
                    if (!addedColumns.Contains(field))
                        errors.Add($"{fileName}: cột '{field}' không được thêm vào Columns.");
                }
                else if (addedControls.Contains(field) || guiUserControls.Contains(type) || !type.EndsWith("Column", StringComparison.Ordinal))
                {
                    if (!addedControls.Contains(field))
                        errors.Add($"{fileName}: control '{field}' bị mồ côi (không được Controls.Add).");
                }
            }
        }

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    private static Dictionary<string, string> GetFieldTypes(CompilationUnitSyntax root)
    {
        var dict = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in root.DescendantNodes().OfType<FieldDeclarationSyntax>())
        {
            string typeName = field.Declaration.Type switch
            {
                IdentifierNameSyntax id => id.Identifier.Text,
                QualifiedNameSyntax q => q.Right.Identifier.Text,
                _ => field.Declaration.Type.ToString()
            };
            foreach (var v in field.Declaration.Variables)
                dict[v.Identifier.Text] = typeName;
        }
        return dict;
    }

    private static int ClassifyCodeDomPhase(StatementSyntax stmt, IReadOnlySet<string> fieldNames)
    {
        if (stmt is LocalDeclarationStatementSyntax) return 1;
        if (stmt is not ExpressionStatementSyntax exprStmt) return 0;

        if (exprStmt.Expression is AssignmentExpressionSyntax assign)
        {
            string? targetField = assign.Left switch
            {
                IdentifierNameSyntax id => id.Identifier.Text,
                MemberAccessExpressionSyntax ma when ma.Expression is ThisExpressionSyntax => ma.Name.Identifier.Text,
                _ => null
            };
            if (assign.Right is ObjectCreationExpressionSyntax && targetField != null && fieldNames.Contains(targetField))
                return 1;
            return 3;
        }

        if (exprStmt.Expression is InvocationExpressionSyntax inv)
        {
            string targetMethod = inv.Expression switch
            {
                IdentifierNameSyntax id => id.Identifier.Text,
                MemberAccessExpressionSyntax ma => ma.Name.Identifier.Text,
                _ => ""
            };
            return targetMethod switch
            {
                "SuspendLayout" or "BeginInit" => 2,
                "ResumeLayout" or "PerformLayout" or "EndInit" => 4,
                _ => 3
            };
        }

        return 0;
    }

    private static int LineOf(SyntaxNode node) =>
        node.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
}
