using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

/// <summary>Vẽ biểu đồ GDI+ cho UcThongKe trong tệp helper tĩnh thuần túy (không kế thừa UserControl).</summary>
internal static class ThongKeBieuDoRenderer
{
    public static void Ve(Graphics g, Size clientSize, IReadOnlyList<KhoiLuongNhom> theoBoMon)
    {
        int w = clientSize.Width, h = clientSize.Height;
        using var penVien = new Pen(MilitaryTheme.Line);
        g.DrawRectangle(penVien, 0, 0, Math.Max(0, w - 1), Math.Max(0, h - 1));
        using var fontTieuDe = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontChu = new Font("Segoe UI", 8.5F);
        int soDongMax = Math.Max(1, (h - 42) / 26);
        string tieuDe = theoBoMon.Count > soDongMax
            ? $"Khối lượng tiết giảng dạy theo bộ môn (top {soDongMax}/{theoBoMon.Count})"
            : "Khối lượng tiết giảng dạy theo bộ môn";
        TextRenderer.DrawText(g, tieuDe, fontTieuDe, new Point(12, 8), MilitaryTheme.Primary);
        VeChuThich(g, fontChu, w);
        if (theoBoMon.Count == 0)
        {
            TextRenderer.DrawText(g, "Không có dữ liệu biểu đồ phù hợp với bộ lọc.", fontChu, new Rectangle(12, 40, Math.Max(10, w - 24), Math.Max(20, h - 50)), Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        int soDong = Math.Min(theoBoMon.Count, soDongMax), maxTiet = 1;
        for (int i = 0; i < soDong; i++) if (theoBoMon[i].TongTiet > maxTiet) maxTiet = theoBoMon[i].TongTiet;
        int tenW = Math.Clamp(w / 4, 150, 230), giaTriW = 110, thanhMax = Math.Max(40, w - tenW - giaTriW - 28);
        using var brGc = new SolidBrush(MilitaryTheme.Olive);
        using var brTg = new SolidBrush(MilitaryTheme.Gold);
        using var brNenThanh = new SolidBrush(Color.FromArgb(236, 240, 233));
        for (int i = 0; i < soDong; i++)
        {
            var m = theoBoMon[i];
            int y = 36 + i * 26;
            TextRenderer.DrawText(g, m.Ten, fontChu, new Rectangle(12, y, tenW - 8, 22), MilitaryTheme.Primary, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            g.FillRectangle(brNenThanh, tenW + 6, y + 4, thanhMax, 14);
            int wGc = (int)Math.Round(m.TietGiangChinh * (double)thanhMax / maxTiet);
            int wTg = (int)Math.Round(m.TietTroGiang * (double)thanhMax / maxTiet);
            if (wGc > 0) g.FillRectangle(brGc, tenW + 6, y + 4, wGc, 14);
            if (wTg > 0) g.FillRectangle(brTg, tenW + 6 + wGc, y + 4, Math.Min(thanhMax - wGc, wTg), 14);
            string nhan = m.TietTroGiang > 0 ? $"{m.TietGiangChinh} + {m.TietTroGiang} = {m.TongTiet}" : $"{m.TongTiet} tiết";
            TextRenderer.DrawText(g, nhan, fontChu, new Rectangle(tenW + 14 + thanhMax, y, giaTriW, 22), MilitaryTheme.Secondary, TextFormatFlags.VerticalCenter);
        }
    }

    private static void VeChuThich(Graphics g, Font fontChu, int w)
    {
        if (w < 430) return;
        using var brGc = new SolidBrush(MilitaryTheme.Olive);
        using var brTg = new SolidBrush(MilitaryTheme.Gold);
        int x1 = w - 210;
        g.FillRectangle(brGc, x1, 11, 12, 12);
        TextRenderer.DrawText(g, "Giảng chính", fontChu, new Point(x1 + 16, 9), MilitaryTheme.Primary);
        g.FillRectangle(brTg, x1 + 100, 11, 12, 12);
        TextRenderer.DrawText(g, "Trợ giảng", fontChu, new Point(x1 + 116, 9), MilitaryTheme.Primary);
    }

    public static KhoiLuongNhom? TimMucTaiViTri(Size clientSize, IReadOnlyList<KhoiLuongNhom> theoBoMon, Point viTri)
    {
        if (theoBoMon.Count == 0 || viTri.X < 10 || viTri.X > clientSize.Width - 10) return null;
        int soDongMax = Math.Max(1, (clientSize.Height - 42) / 26);
        int soDong = Math.Min(theoBoMon.Count, soDongMax);
        int idx = (viTri.Y - 36) / 26;
        if (viTri.Y < 36 || idx < 0 || idx >= soDong) return null;
        return theoBoMon[idx];
    }
}
