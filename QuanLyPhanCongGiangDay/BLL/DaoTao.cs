namespace QuanLyPhanCongGiangDay.BLL;

internal static class DaoTao
{
    internal static void KiemTraPhanTrang(string tim, long trang, int co)
    {
        if (tim.Length > 100 || trang < 1 || co is not (20 or 50 or 100))
            throw new ArgumentException("Bộ lọc hoặc kích thước trang không hợp lệ.");
    }

    public static DateTime DauTuan(DateTime ngay) => ngay.Date.AddDays(-(((int)ngay.DayOfWeek + 6) % 7));
}

internal sealed class DinhDangMatKhauException : Exception { }
