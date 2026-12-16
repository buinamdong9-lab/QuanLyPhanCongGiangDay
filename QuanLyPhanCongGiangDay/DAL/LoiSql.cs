using Microsoft.Data.SqlClient;

namespace QuanLyPhanCongGiangDay.DAL;

internal static class LoiSql
{
    internal static Exception ChuyenDoi(SqlException ex, string? macDinh = null)
    {
        if (ex.Number == 51001) return new UnauthorizedAccessException(ex.Message, ex);
        if (ex.Number is >= 51002 and <= 51999) return new InvalidOperationException(ex.Message, ex);
        if (ex.Number is 2601 or 2627) return new InvalidOperationException("Dữ liệu bị trùng mã hoặc khóa duy nhất.", ex);
        if (ex.Number == 547) return new InvalidOperationException("Dữ liệu đang được bản ghi khác tham chiếu nên chưa thể thay đổi hoặc xóa.", ex);
        return new InvalidOperationException(
            macDinh ?? "Không thể kết nối hoặc hoàn tất thao tác SQL Server. Hãy kiểm tra kết nối rồi thử lại.", ex);
    }
}
