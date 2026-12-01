using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class DuLieu
{
    private const string ChuoiMacDinh =
        @"Server=.\SQLEXPRESS;Database=PhanCongGiangDay;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5";

    internal static string LayChuoiKetNoi()
    {
        string? env = Environment.GetEnvironmentVariable("MTA_TMS_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(env)) return env.Trim();

        string appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (File.Exists(appSettingsPath))
        {
            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(appSettingsPath));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs)
                    && cs.TryGetProperty("DefaultConnection", out var def))
                {
                    string? configured = def.GetString();
                    if (!string.IsNullOrWhiteSpace(configured)) return configured.Trim();
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
            }
        }

        return ChuoiMacDinh;
    }

    internal static SqlConnection TaoKetNoi() => new SqlConnection(LayChuoiKetNoi());
}
