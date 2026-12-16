using System.Drawing.Printing;
using System.Globalization;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class InBaoCaoHelper
{
    public static PrintDocument TaoTaiLieuIn(
        string tieuDe, string phuDe, IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> dong,
        bool ngang = true, IReadOnlyList<string>? chuKy = null)
    {
        if (cot.Count == 0) throw new ArgumentException("Bảng in phải có ít nhất một cột.");
        var doc = new PrintDocument { DocumentName = tieuDe };
        doc.DefaultPageSettings.Landscape = ngang;
        doc.DefaultPageSettings.Margins = new Margins(40, 40, 45, 45);

        int chiSoDong = 0, soTrang = 0;
        doc.BeginPrint += (_, _) => { chiSoDong = 0; soTrang = 0; };
        doc.PrintPage += (_, e) =>
        {
            if (e.Graphics == null) return;
            soTrang++;
            var g = e.Graphics;
            var v = e.MarginBounds;
            using var fTieuDe = new Font("Segoe UI", 14F, FontStyle.Bold);
            using var fPhuDe = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            using var fHeader = new Font("Segoe UI", 9F, FontStyle.Bold);
            using var fCell = new Font("Segoe UI", 8.5F);
            using var bHeaderBg = new SolidBrush(Color.FromArgb(53, 78, 50));
            using var bAlt = new SolidBrush(Color.FromArgb(243, 245, 239));
            using var bText = new SolidBrush(Color.FromArgb(35, 61, 36));
            using var pBorder = new Pen(Color.FromArgb(205, 213, 199));

            float y = v.Top;
            g.DrawString(tieuDe, fTieuDe, bText, v.Left, y);
            y += fTieuDe.GetHeight(g) + 2;
            if (!string.IsNullOrWhiteSpace(phuDe))
            {
                g.DrawString(phuDe, fPhuDe, Brushes.DimGray, v.Left, y);
                y += fPhuDe.GetHeight(g) + 8;
            }

            float[] widths = TinhDoRongCot(g, fHeader, fCell, v.Width, cot, dong);
            float hdrH = 26F;
            float x = v.Left;
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            for (int c = 0; c < cot.Count; c++)
            {
                var rect = new RectangleF(x, y, widths[c], hdrH);
                g.FillRectangle(bHeaderBg, rect);
                g.DrawRectangle(pBorder, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(cot[c], fHeader, Brushes.White, rect, sfCenter);
                x += widths[c];
            }
            y += hdrH;

            using var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            float chanTrang = v.Bottom - 20F;
            while (chiSoDong < dong.Count)
            {
                var row = dong[chiSoDong];
                float rowH = 22F;
                for (int c = 0; c < cot.Count; c++)
                {
                    string txt = DinhDang(c < row.Count ? row[c] : null);
                    float h = g.MeasureString(txt, fCell, (int)Math.Max(20, widths[c] - 6)).Height + 8F;
                    if (h > rowH) rowH = h;
                }
                if (y + rowH > chanTrang && y > v.Top + 80F)
                {
                    g.DrawString($"Trang {soTrang}", fPhuDe, Brushes.DimGray, v.Right - 70, v.Bottom - 16);
                    e.HasMorePages = true;
                    return;
                }

                x = v.Left;
                for (int c = 0; c < cot.Count; c++)
                {
                    object? val = c < row.Count ? row[c] : null;
                    var rect = new RectangleF(x, y, widths[c], rowH);
                    if ((chiSoDong & 1) == 1) g.FillRectangle(bAlt, rect);
                    g.DrawRectangle(pBorder, rect.X, rect.Y, rect.Width, rect.Height);
                    var textRect = RectangleF.Inflate(rect, -3, -2);
                    g.DrawString(DinhDang(val), fCell, Brushes.Black, textRect, LaSo(val) ? sfRight : sfLeft);
                    x += widths[c];
                }
                y += rowH;
                chiSoDong++;
            }

            if (chuKy != null && chuKy.Count > 0)
            {
                float canChieuCao = 72F;
                if (y + canChieuCao > chanTrang)
                {
                    g.DrawString($"Trang {soTrang}", fPhuDe, Brushes.DimGray, v.Right - 70, v.Bottom - 16);
                    e.HasMorePages = true;
                    return;
                }
                y += 18F;
                float cotRong = v.Width / (float)chuKy.Count;
                for (int i = 0; i < chuKy.Count; i++)
                {
                    var rKy = new RectangleF(v.Left + i * cotRong, y, cotRong, 20F);
                    g.DrawString(chuKy[i], fHeader, bText, rKy, sfCenter);
                    var rGhiChu = new RectangleF(v.Left + i * cotRong, y + 18F, cotRong, 16F);
                    g.DrawString("(Ký, ghi rõ họ tên)", fPhuDe, Brushes.DimGray, rGhiChu, sfCenter);
                }
            }

            g.DrawString($"Trang {soTrang}", fPhuDe, Brushes.DimGray, v.Right - 70, v.Bottom - 16);
            e.HasMorePages = false;
        };
        return doc;
    }

    public static void XemTruocVaIn(
        IWin32Window? owner, string tieuDe, string phuDe,
        IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> dong,
        bool ngang = true, IReadOnlyList<string>? chuKy = null)
    {
        using var doc = TaoTaiLieuIn(tieuDe, phuDe, cot, dong, ngang, chuKy);
        using var dlg = new PrintPreviewDialog { Document = doc, Width = 1040, Height = 740, StartPosition = FormStartPosition.CenterParent };
        dlg.ShowDialog(owner);
    }

    private static float[] TinhDoRongCot(
        Graphics g, Font fHdr, Font fCell, int tongRong, IReadOnlyList<string> cot, IReadOnlyList<IReadOnlyList<object?>> dong)
    {
        var raw = new float[cot.Count];
        float sum = 0;
        int mau = Math.Min(dong.Count, 40);
        for (int c = 0; c < cot.Count; c++)
        {
            float w = g.MeasureString(cot[c], fHdr).Width + 14F;
            for (int r = 0; r < mau; r++)
                if (c < dong[r].Count) w = Math.Max(w, Math.Min(210F, g.MeasureString(DinhDang(dong[r][c]), fCell).Width + 12F));
            raw[c] = Math.Max(42F, w);
            sum += raw[c];
        }
        float tile = sum > 0 ? tongRong / sum : 1F;
        for (int c = 0; c < cot.Count; c++) raw[c] *= tile;
        return raw;
    }

    private static bool LaSo(object? v) => v is byte or short or int or long or float or double or decimal;

    private static string DinhDang(object? v) => v switch
    {
        null => "",
        DateTime dt => dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
        _ => Convert.ToString(v, CultureInfo.CurrentCulture) ?? ""
    };
}
