namespace QuanLyPhanCongGiangDay.BLL;

internal static class DaoTao
{
    public static DateTime DauTuan(DateTime ngay) => ngay.Date.AddDays(-(((int)ngay.DayOfWeek + 6) % 7));
}

internal sealed class DinhDangMatKhauException : Exception { }
