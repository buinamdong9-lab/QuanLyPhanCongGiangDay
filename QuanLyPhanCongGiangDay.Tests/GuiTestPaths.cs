using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace QuanLyPhanCongGiangDay.Tests;

internal static class GuiTestPaths
{
    public static string SolutionRoot { get; } = FindSolutionRoot();
    public static string ProjectDirectory { get; } = Path.Combine(SolutionRoot, "QuanLyPhanCongGiangDay");
    public static string GuiDirectory { get; } = Path.Combine(ProjectDirectory, "GUI");

    private static string FindSolutionRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "QuanLyPhanCongGiangDay_Final.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Không tìm thấy thư mục gốc chứa QuanLyPhanCongGiangDay_Final.slnx.");
    }

    public static IEnumerable<string> GetDesignerFiles() =>
        Directory.EnumerateFiles(GuiDirectory, "*.Designer.cs", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);

    public static IEnumerable<string> GetLogicFiles() =>
        Directory.EnumerateFiles(GuiDirectory, "*.cs", SearchOption.TopDirectoryOnly)
            .Where(p => !p.EndsWith(".Designer.cs", StringComparison.OrdinalIgnoreCase)
                     && !string.Equals(Path.GetFileName(p), "MilitaryTheme.cs", StringComparison.OrdinalIgnoreCase))
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);

    public static IEnumerable<string> GetAllGuiCsFiles() =>
        Directory.EnumerateFiles(GuiDirectory, "*.cs", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase);

    public static IEnumerable<string> GetAllProjectCsFiles() =>
        EnumerateProjectFiles("*.cs");

    public static IEnumerable<string> GetAllProjectResxFiles() =>
        EnumerateProjectFiles("*.resx");

    private static IEnumerable<string> EnumerateProjectFiles(string pattern) =>
        Directory.EnumerateFiles(ProjectDirectory, pattern, SearchOption.AllDirectories)
            .Where(p => !IsInBuildFolder(p))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

    private static bool IsInBuildFolder(string path)
    {
        var rel = Path.GetRelativePath(ProjectDirectory, path);
        var segments = rel.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return segments.Any(s => string.Equals(s, "bin", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(s, "obj", StringComparison.OrdinalIgnoreCase));
    }

    private static int _winFormsInit;

    public static SyntaxTree ParseFile(string path) =>
        CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path);

    public static void RunOnStaThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                if (Interlocked.Exchange(ref _winFormsInit, 1) == 0)
                    ApplicationConfiguration.Initialize();
                action();
            }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure != null)
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
