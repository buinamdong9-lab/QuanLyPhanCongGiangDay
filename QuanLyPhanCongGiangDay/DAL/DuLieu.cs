using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class DuLieu
{
    private const string ChuoiMacDinh =
        @"Server=.\SQLEXPRESS;Database=PhanCongGiangDay_Final;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Pooling=True;Min Pool Size=2;Max Pool Size=64;Connect Timeout=5";

    private static string? _duongDanCache;
    private static DateTime _thoiDiemGhiCache;
    private static string? _chuoiCache;
    private static int _daLamAm;

    internal static string LayChuoiKetNoi()
    {
        string value = CauHinh();
        var b = new SqlConnectionStringBuilder(value);
        if (b.InitialCatalog is not ("PhanCongGiangDay_Final" or "PhanCongGiangDay_Final_Test") || b.AttachDBFilename.Length > 0)
            throw new InvalidOperationException("Bản B chỉ sử dụng CSDL B hoặc B_Test.");
        return value;
    }

    private static string CauHinh()
    {
        string? env = Environment.GetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(env)) return env.Trim();

        string appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        try
        {
            var info = new FileInfo(appSettingsPath);
            if (info.Exists)
            {
                DateTime lastWrite = info.LastWriteTimeUtc;
                if (_chuoiCache != null && _duongDanCache == appSettingsPath && _thoiDiemGhiCache == lastWrite)
                    return _chuoiCache;

                using var doc = JsonDocument.Parse(File.ReadAllText(appSettingsPath));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs)
                    && cs.TryGetProperty("DefaultConnection", out var def))
                {
                    string? configured = def.GetString();
                    if (!string.IsNullOrWhiteSpace(configured))
                    {
                        string ketQua = configured.Trim();
                        _duongDanCache = appSettingsPath;
                        _thoiDiemGhiCache = lastWrite;
                        _chuoiCache = ketQua;
                        return ketQua;
                    }
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
        }

        return ChuoiMacDinh;
    }

    internal static SqlConnection TaoKetNoi() => new SqlConnection(LayChuoiKetNoi());

    internal static SqlCommand TaoLenh(SqlConnection conn, string tenThuTuc, Phien phien)
    {
        var cmd = new SqlCommand(tenThuTuc, conn) { CommandType = CommandType.StoredProcedure };
        cmd.ThemChuoi("@MaND", SqlDbType.VarChar, 10, phien.MaND);
        return cmd;
    }

    internal static void ThemChuoi(this SqlCommand cmd, string ten, SqlDbType kieu, int dai, string? giaTri)
    {
        cmd.Parameters.Add(ten, kieu, dai).Value = (object?)giaTri ?? DBNull.Value;
    }

    internal static void LamAmKetNoiNgam()
    {
        if (Interlocked.Exchange(ref _daLamAm, 1) == 1) return;
        _ = Task.Run(async () =>
        {
            try
            {
                static async Task MoThuAsync()
                {
                    await using var conn = TaoKetNoi();
                    await conn.OpenAsync();
                    await using var cmd = new SqlCommand("SELECT 1;", conn);
                    await cmd.ExecuteScalarAsync();
                }

                await Task.WhenAll(MoThuAsync(), MoThuAsync());
            }
            catch
            {
                // Bỏ qua nếu SQL Server chưa sẵn sàng; luồng đăng nhập chính sẽ xử lý thông báo chuẩn.
            }
        });
    }
}
