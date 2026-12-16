namespace QuanLyPhanCongGiangDay.DTO;

internal sealed class LenhB
{
    public string Lenh { get; set; } = "";
    public int Id { get; set; }
    public string? Ban { get; set; }
    public string? HK { get; set; }
    public string? BM { get; set; }
    public string? Lop { get; set; }
    public string? LyDo { get; set; }
    public DateTime? Han { get; set; }
    public string Json { get; set; } = "[]";
}
