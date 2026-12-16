using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace QuanLyPhanCongGiangDay.GUI;

/// <summary>
/// Hệ thống thiết kế kết hợp AntdUI (Ant Design WinForms) với bảng màu Quân đội (MilitaryTheme):
/// - Cấu hình theme toàn cục AntdUI (Primary/Success/Warning/Error, ClearType, Shadow, Toast Message)
/// - Kết xuất biểu tượng vector SVG sắc nét qua AntdUI.SvgExtend.SvgToBmp
/// - Vẽ huy hiệu trạng thái (Status Pill Badge) và thanh tiến độ mini trong DataGridView
/// - Làm mượt cuộn bảng (DoubleBuffered) và tự động bổ sung AccessibleName chuẩn Microsoft Axe.Windows
/// </summary>
internal static class AntdMilitaryDesignSystem
{
    private static int _daKhoiTaoTheme;
    private static readonly PropertyInfo? PropDoubleBuffered =
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

    private sealed class TrangThaiHover
    {
        public bool Hover;
        public bool Pressed;
    }

    private static readonly ConditionalWeakTable<DataGridView, object> BangDaGanBadge = new();
    private static readonly ConditionalWeakTable<RadioButton, TrangThaiHover> NutMenuDaGan = new();
    private static readonly ConditionalWeakTable<Button, TrangThaiHover> NutChanSidebarDaGan = new();
    private static readonly ConditionalWeakTable<Button, TrangThaiHover> NutPhanTrangDaGan = new();
    private static readonly ConditionalWeakTable<System.Windows.Forms.Panel, object> TheDaGanVien = new();
    private static readonly Dictionary<string, Bitmap?> KhoanhSvg = new(StringComparer.Ordinal);
    private static readonly Font FontBadge = new("Segoe UI", 8.5F, FontStyle.Bold);
    private static readonly Font FontToast = new("Segoe UI", 9.5F, FontStyle.Regular);
    private static readonly Font FontChevron = new("Segoe UI", 11F, FontStyle.Bold);
    private const string TenTaiNguyenIcon = "QuanLyPhanCongGiangDay.Resources.MTA_Logo.ico";
    private static readonly Lazy<Icon?> BieuTuongUngDung = new(NapBieuTuongUngDung, LazyThreadSafetyMode.ExecutionAndPublication);

    private static Icon? NapBieuTuongUngDung()
    {
        try
        {
            using Stream? stream = typeof(AntdMilitaryDesignSystem).Assembly.GetManifestResourceStream(TenTaiNguyenIcon);
            if (stream != null) return new Icon(stream);
        }
        catch { }

        try
        {
            string exePath = Application.ExecutablePath;
            if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
                return Icon.ExtractAssociatedIcon(exePath);
        }
        catch { }

        return null;
    }

    public static Icon? LayBieuTuongUngDung() => BieuTuongUngDung.Value;

    public static void GanBieuTuongUngDung(Form form)
    {
        Icon? icon = BieuTuongUngDung.Value;
        if (icon == null) return;
        form.Icon = icon;
        form.ShowIcon = true;
    }

    private const string SvgDoiMatKhau = "<svg viewBox='0 0 24 24'><path d='M18 8h-1V6c0-2.76-2.24-5-5-5S7 3.24 7 6v2H6c-1.1 0-2 .9-2 2v10c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V10c0-1.1-.9-2-2-2zm-6 9c-1.1 0-2-.9-2-2s.9-2 2-2 2 .9 2 2-.9 2-2 2zm3.1-9H8.9V6c0-1.71 1.39-3.1 3.1-3.1 1.71 0 3.1 1.39 3.1 3.1v2z'/></svg>";
    private const string SvgDangXuat = "<svg viewBox='0 0 24 24'><path d='M17 7l-1.41 1.41L18.17 11H8v2h10.17l-2.58 2.58L17 17l5-5-5-5zM4 5h8V3H4c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h8v-2H4V5z'/></svg>";
    private const string SvgTrangDau = "<svg viewBox='0 0 24 24'><path d='M18.41 16.59L13.82 12l4.59-4.59L17 6l-6 6 6 6 1.41-1.41zM6 6h2v12H6V6z'/></svg>";
    private const string SvgTrangTruoc = "<svg viewBox='0 0 24 24'><path d='M15.41 7.41L14 6l-6 6 6 6 1.41-1.41L10.83 12z'/></svg>";
    private const string SvgTrangSau = "<svg viewBox='0 0 24 24'><path d='M10 6L8.59 7.41 13.17 12l-4.58 4.59L10 18l6-6z'/></svg>";
    private const string SvgTrangCuoi = "<svg viewBox='0 0 24 24'><path d='M5.59 7.41L10.18 12l-4.59 4.59L7 18l6-6-6-6-1.41 1.41zM16 6h2v12h-2V6z'/></svg>";

    // Bộ SVG chuẩn Ant Design (24x24 viewBox) tối giản, sắc nét ở mọi mức DPI
    private static readonly Dictionary<string, string> SvgMenu = new(StringComparer.OrdinalIgnoreCase)
    {
        ["btnLich"] = "<svg viewBox='0 0 24 24'><path d='M19 4h-1V2h-2v2H8V2H6v2H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2zm0 16H5V10h14v10zm0-12H5V6h14v2z'/></svg>",
        ["btnDanhSach"] = "<svg viewBox='0 0 24 24'><path d='M4 6h16v2H4zm0 5h16v2H4zm0 5h16v2H4z'/></svg>",
        ["btnTroLyAi"] = "<svg viewBox='0 0 24 24'><path d='M10 3l2.1 6.4L18.5 11.5l-6.4 2.1L10 20l-2.1-6.4L1.5 11.5l6.4-2.1L10 3zm8.5 1l.9 2.6L22 7.5l-2.6.9-.9 2.6-.9-2.6L15 7.5l2.6-.9.9-2.6z'/></svg>",
        ["btnKhoa"] = "<svg viewBox='0 0 24 24'><path d='M12 3L2 8l10 5 10-5-10-5zm-7 9v6h2v-5l5 2.5 5-2.5v5h2v-6l-7 3.5L5 12z'/></svg>",
        ["btnBoMon"] = "<svg viewBox='0 0 24 24'><path d='M4 4h7v7H4zm9 0h7v7h-7zM4 13h7v7H4zm9 0h7v7h-7z'/></svg>",
        ["btnMonHoc"] = "<svg viewBox='0 0 24 24'><path d='M18 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V4a2 2 0 0 0-2-2zM9 4h2v5l-1-.75L9 9V4zm9 16H6V4h1v9l3-2.25L13 13V4h5v16z'/></svg>",
        ["btnGiaoVien"] = "<svg viewBox='0 0 24 24'><path d='M12 12a4 4 0 1 0-4-4 4 4 0 0 0 4 4zm0 2c-3.33 0-8 1.67-8 5v1h16v-1c0-3.33-4.67-5-8-5z'/></svg>",
        ["btnHocKy"] = "<svg viewBox='0 0 24 24'><path d='M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm1 11h-5V11h3V6h2z'/></svg>",
        ["btnPhongHoc"] = "<svg viewBox='0 0 24 24'><path d='M3 21h18v-2H3v2zM5 3v14h14V3H5zm4 4h2v2H9V7zm4 0h2v2h-2V7zm-4 4h2v2H9v-2zm4 0h2v2h-2v-2z'/></svg>",
        ["btnLopChuyenNganh"] = "<svg viewBox='0 0 24 24'><path d='M16 11c1.66 0 2.99-1.34 2.99-3S17.66 5 16 5s-3 1.34-3 3 1.34 3 3 3zm-8 0c1.66 0 2.99-1.34 2.99-3S9.66 5 8 5 5 6.34 5 8s1.34 3 3 3zm0 2c-2.33 0-7 1.17-7 3.5V19h14v-2.5c0-2.33-4.67-3.5-7-3.5zm8 0c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5z'/></svg>",
        ["btnLopHocPhan"] = "<svg viewBox='0 0 24 24'><path d='M4 6H2v14c0 1.1.9 2 2 2h14v-2H4V6zm16-4H8c-1.1 0-2 .9-2 2v12c0 1.1.9 2 2 2h12c1.1 0 2-.9 2-2V4c0-1.1-.9-2-2-2zm-1 9h-4v4h-2v-4H9V9h4V5h2v4h4v2z'/></svg>",
        ["btnPhieuPhanCong"] = "<svg viewBox='0 0 24 24'><path d='M19 3h-4.18C14.4 1.84 13.3 1 12 1s-2.4.84-2.82 2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zm-7 0c.55 0 1 .45 1 1s-.45 1-1 1-1-.45-1-1 .45-1 1-1zm2 14H7v-2h7v2zm3-4H7v-2h10v2zm0-4H7V7h10v2z'/></svg>",
        ["btnPhanCong"] = "<svg viewBox='0 0 24 24'><path d='M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z'/></svg>",
        ["btnLapLich"] = "<svg viewBox='0 0 24 24'><path d='M17 12h-5v5h5v-5zM16 1v2H8V1H6v2H5c-1.11 0-1.99.9-1.99 2L3 19a2 2 0 0 0 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2h-1V1h-2zm3 18H5V8h14v11z'/></svg>",
        ["btnThongKe"] = "<svg viewBox='0 0 24 24'><path d='M5 9.2h3V19H5zM10.6 5h2.8v14h-2.8zm5.6 8H19v6h-2.8z'/></svg>",
        ["btnNguoiDung"] = "<svg viewBox='0 0 24 24'><path d='M12 1L3 5v6c0 5.55 3.84 10.74 9 12 5.16-1.26 9-6.45 9-12V5l-9-4zm0 6a2 2 0 1 1-2 2 2 2 0 0 1 2-2zm4 9H8v-.57c0-1.62 2.67-2.43 4-2.43s4 .81 4 2.43V16z'/></svg>",
        ["btnNhatKy"] = "<svg viewBox='0 0 24 24'><path d='M13 3a9 9 0 0 0-9 9H1l3.89 3.89.07.14L9 12H6a7 7 0 1 1 2.05 4.95l-1.42 1.42A8.96 8.96 0 0 0 13 21a9 9 0 0 0 0-18zm-1 5v5l4.28 2.54.72-1.21-3.5-2.08V8H12z'/></svg>"
    };

    public static void KhoiTaoThemeToanCuc()
    {
        if (Interlocked.Exchange(ref _daKhoiTaoTheme, 1) == 1) return;
        AntdUI.Style.SetPrimary(MilitaryTheme.Primary);
        AntdUI.Style.SetSuccess(Color.FromArgb(36, 118, 56));
        AntdUI.Style.SetWarning(Color.FromArgb(176, 112, 18));
        AntdUI.Style.SetError(MilitaryTheme.Danger);
        AntdUI.Style.SetInfo(MilitaryTheme.Secondary);

        AntdUI.Config.Animation = true;
        AntdUI.Config.ShadowEnabled = true;
        AntdUI.Config.ShowInWindowByMessage = true;
        AntdUI.Config.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        AntdUI.Message.MaxCount = 3;
    }

    public static Bitmap? LayIconSvg(string svgMarkup, int size, Color color)
    {
        string key = $"{size}:{color.ToArgb()}:{svgMarkup}";
        if (KhoanhSvg.TryGetValue(key, out var cached)) return cached;
        var bmp = AntdUI.SvgExtend.SvgToBmp(svgMarkup, size, size, color);
        KhoanhSvg[key] = bmp;
        return bmp;
    }

    public static void BatDoubleBuffer(Control ctrl)
    {
        if (ctrl is TextBox or ComboBox or DateTimePicker) return;
        PropDoubleBuffered?.SetValue(ctrl, true, null);
    }

    public static void NangCapManHinh(Control goc)
    {
        KhoiTaoThemeToanCuc();
        if (goc is Form form) GanBieuTuongUngDung(form);
        BatDoubleBuffer(goc);
        GanAccessibleNameTuDong(goc);
        NangCapDeQuy(goc);
    }

    private static void NangCapDeQuy(Control cha)
    {
        foreach (Control con in cha.Controls)
        {
            if (cha.Name == "pnlNoiDung" && con is UserControl && con.Name != "pnlContent") continue;
            BatDoubleBuffer(con);

            if (con is RadioButton rb && rb.Appearance == Appearance.Button && SvgMenu.TryGetValue(rb.Name, out string? svg))
            {
                GanStyleMenuSidebar(rb, svg);
            }
            else if (con is Button btn && btn.Name is "btnDoiMatKhau" or "thoat")
            {
                GanStyleNutChanSidebar(btn, laDangXuat: btn.Name == "thoat");
            }
            else if (con is Button btnPg && LaNutPhanTrang(btnPg.Name, out string svgPg, out string tenPg))
            {
                GanStyleNutPhanTrang(btnPg, svgPg, tenPg);
            }
            else if (con is System.Windows.Forms.Panel pnl && LaTheNoiBat(pnl))
            {
                GanVienThe(pnl);
            }

            if (con.HasChildren) NangCapDeQuy(con);
        }
    }

    private static bool LaTheNoiBat(System.Windows.Forms.Panel pnl) =>
        pnl is not TableLayoutPanel and not FlowLayoutPanel
        && pnl.BackColor == Color.White
        && pnl.BorderStyle == BorderStyle.None
        && pnl.Height >= 40;

    private static void GanVienThe(System.Windows.Forms.Panel pnl)
    {
        if (TheDaGanVien.TryGetValue(pnl, out _)) return;
        TheDaGanVien.Add(pnl, new object());
        pnl.Paint += (_, e) =>
        {
            var r = new Rectangle(0, 0, pnl.ClientSize.Width - 1, pnl.ClientSize.Height - 1);
            if (r.Width <= 2 || r.Height <= 2) return;
            using var pen = new Pen(MilitaryTheme.Line, 1F);
            e.Graphics.DrawRectangle(pen, r);
        };
    }

    private static void GanStyleMenuSidebar(RadioButton rb, string svg)
    {
        if (NutMenuDaGan.TryGetValue(rb, out _)) return;
        var st = new TrangThaiHover();
        NutMenuDaGan.Add(rb, st);
        rb.Padding = new Padding(32, 0, 6, 0);
        rb.MouseEnter += (_, _) => { st.Hover = true; rb.Invalidate(); };
        rb.MouseLeave += (_, _) => { st.Hover = false; st.Pressed = false; rb.Invalidate(); };
        rb.MouseDown += (_, _) => { st.Pressed = true; rb.Invalidate(); };
        rb.MouseUp += (_, _) => { st.Pressed = false; rb.Invalidate(); };
        rb.CheckedChanged += (_, _) => rb.Invalidate();
        rb.Paint += (_, e) =>
        {
            var g = e.Graphics;
            var oldSmooth = g.SmoothingMode;
            var oldHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            try
            {
                Color parentBg = rb.Parent?.BackColor ?? MilitaryTheme.Secondary;
                using (var clearBrush = new SolidBrush(parentBg))
                    g.FillRectangle(clearBrush, rb.ClientRectangle);

                if (rb.Checked || st.Hover)
                {
                    Color pillColor = rb.Checked ? MilitaryTheme.Olive : MilitaryTheme.SidebarHover;
                    var pillRect = new Rectangle(1, 1, Math.Max(4, rb.Width - 3), Math.Max(4, rb.Height - 3));
                    using var pillPath = TaoHinhBoGoc(pillRect, 7);
                    using var pillBrush = new SolidBrush(pillColor);
                    g.FillPath(pillBrush, pillPath);
                }

                if (rb.Checked)
                {
                    using var goldBrush = new SolidBrush(MilitaryTheme.Gold);
                    using var barPath = TaoHinhBoGoc(new Rectangle(2, 5, 4, Math.Max(8, rb.Height - 10)), 2);
                    g.FillPath(goldBrush, barPath);
                }

                Color iconColor = rb.Checked ? MilitaryTheme.Gold : Color.FromArgb(215, 226, 210);
                var bmp = LayIconSvg(svg, 15, iconColor);
                if (bmp != null)
                {
                    int y = Math.Max(2, (rb.Height - 15) / 2);
                    g.DrawImage(bmp, new Rectangle(11, y, 15, 15));
                }

                var textRect = new Rectangle(33, 0, Math.Max(10, rb.Width - 39), rb.Height);
                TextRenderer.DrawText(g, rb.Text, rb.Font, textRect, Color.White,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            finally
            {
                g.SmoothingMode = oldSmooth;
                g.TextRenderingHint = oldHint;
            }
        };
    }

    private static void GanStyleNutChanSidebar(Button nut, bool laDangXuat)
    {
        if (NutChanSidebarDaGan.TryGetValue(nut, out _)) return;
        var st = new TrangThaiHover();
        NutChanSidebarDaGan.Add(nut, st);

        nut.MouseEnter += (_, _) => { st.Hover = true; nut.Invalidate(); };
        nut.MouseLeave += (_, _) => { st.Hover = false; st.Pressed = false; nut.Invalidate(); };
        nut.MouseDown += (_, _) => { st.Pressed = true; nut.Invalidate(); };
        nut.MouseUp += (_, _) => { st.Pressed = false; nut.Invalidate(); };
        nut.Paint += (_, e) =>
        {
            var g = e.Graphics;
            var oldSmooth = g.SmoothingMode;
            var oldHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            try
            {
                Color parentBg = nut.Parent?.BackColor ?? Color.FromArgb(41, 63, 39);
                using (var clearBrush = new SolidBrush(parentBg))
                    g.FillRectangle(clearBrush, nut.ClientRectangle);

                Color pillBg, pillBorder, badgeBg, iconColor, textColor, chevronColor;
                if (!laDangXuat)
                {
                    pillBg = st.Pressed ? Color.FromArgb(46, 68, 43)
                        : st.Hover ? Color.FromArgb(72, 100, 62)
                        : Color.FromArgb(54, 79, 50);
                    pillBorder = st.Hover ? MilitaryTheme.Gold : Color.FromArgb(98, 126, 90);
                    badgeBg = st.Hover ? Color.FromArgb(90, 118, 72) : Color.FromArgb(68, 96, 60);
                    iconColor = st.Hover ? Color.FromArgb(242, 210, 128) : MilitaryTheme.Gold;
                    textColor = Color.White;
                    chevronColor = st.Hover ? MilitaryTheme.Gold : Color.FromArgb(168, 188, 160);
                }
                else
                {
                    pillBg = st.Pressed ? Color.FromArgb(128, 38, 36)
                        : st.Hover ? Color.FromArgb(156, 48, 46)
                        : Color.FromArgb(62, 46, 44);
                    pillBorder = st.Hover ? Color.FromArgb(226, 128, 124) : Color.FromArgb(142, 82, 78);
                    badgeBg = st.Hover ? Color.FromArgb(182, 62, 60) : Color.FromArgb(88, 52, 50);
                    iconColor = st.Hover ? Color.White : Color.FromArgb(242, 152, 146);
                    textColor = st.Hover ? Color.White : Color.FromArgb(250, 232, 230);
                    chevronColor = st.Hover ? Color.White : Color.FromArgb(196, 128, 124);
                }

                var pillRect = new Rectangle(1, 1, Math.Max(8, nut.Width - 3), Math.Max(8, nut.Height - 3));
                using var pillPath = TaoHinhBoGoc(pillRect, 8);
                using var fillBrush = new SolidBrush(pillBg);
                using var borderPen = new Pen(pillBorder, st.Hover ? 1.25F : 1F);
                g.FillPath(fillBrush, pillPath);
                g.DrawPath(borderPen, pillPath);

                // Huy hiệu tròn bo góc 24x24 chứa biểu tượng SVG bên trái
                int badgeSize = 24;
                int badgeY = (nut.Height - badgeSize) / 2;
                var badgeRect = new Rectangle(7, badgeY, badgeSize, badgeSize);
                using var badgePath = TaoHinhBoGoc(badgeRect, 6);
                using var badgeBrush = new SolidBrush(badgeBg);
                g.FillPath(badgeBrush, badgePath);

                string svg = laDangXuat ? SvgDangXuat : SvgDoiMatKhau;
                var bmp = LayIconSvg(svg, 14, iconColor);
                if (bmp != null)
                {
                    g.DrawImage(bmp, new Rectangle(7 + (badgeSize - 14) / 2, badgeY + (badgeSize - 14) / 2, 14, 14));
                }

                var textRect = new Rectangle(38, 0, Math.Max(10, nut.Width - 60), nut.Height);
                TextRenderer.DrawText(g, nut.Text, nut.Font, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                var chevRect = new Rectangle(nut.Width - 22, 0, 14, nut.Height - 1);
                TextRenderer.DrawText(g, "›", FontChevron, chevRect, chevronColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            finally
            {
                g.SmoothingMode = oldSmooth;
                g.TextRenderingHint = oldHint;
            }
        };
    }

    private static bool LaNutPhanTrang(string? name, out string svg, out string ten)
    {
        switch (name)
        {
            case "btnDau":
            case "btnDauLop":
            case "btnDauGv":
                svg = SvgTrangDau; ten = "Trang đầu"; return true;
            case "btnTruoc":
            case "btnTruocLop":
            case "btnTruocGv":
                svg = SvgTrangTruoc; ten = "Trang trước"; return true;
            case "btnSau":
            case "btnSauLop":
            case "btnSauGv":
                svg = SvgTrangSau; ten = "Trang sau"; return true;
            case "btnCuoi":
            case "btnCuoiLop":
            case "btnCuoiGv":
                svg = SvgTrangCuoi; ten = "Trang cuối"; return true;
            default:
                svg = ""; ten = ""; return false;
        }
    }

    private static void GanStyleNutPhanTrang(Button nut, string svg, string tenAccessible)
    {
        if (NutPhanTrangDaGan.TryGetValue(nut, out _)) return;
        var st = new TrangThaiHover();
        NutPhanTrangDaGan.Add(nut, st);

        nut.AutoSize = false;
        nut.Size = new Size(40, 34);
        nut.Text = string.Empty; // Nút vẽ biểu tượng, tên truy cập ở AccessibleName.
        nut.Margin = new Padding(0, 2, 6, 2);
        nut.FlatStyle = FlatStyle.Flat;
        nut.FlatAppearance.BorderSize = 0;
        nut.UseVisualStyleBackColor = false;
        nut.Cursor = Cursors.Hand;
        if (string.IsNullOrWhiteSpace(nut.AccessibleName)) nut.AccessibleName = tenAccessible;

        nut.MouseEnter += (_, _) => { st.Hover = true; nut.Invalidate(); };
        nut.MouseLeave += (_, _) => { st.Hover = false; st.Pressed = false; nut.Invalidate(); };
        nut.MouseDown += (_, _) => { st.Pressed = true; nut.Invalidate(); };
        nut.MouseUp += (_, _) => { st.Pressed = false; nut.Invalidate(); };
        nut.EnabledChanged += (_, _) => { if (!nut.Enabled) { st.Hover = false; st.Pressed = false; } nut.Invalidate(); };
        nut.Paint += (_, e) =>
        {
            var g = e.Graphics;
            var oldSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                Color parentBg = nut.Parent?.BackColor ?? MilitaryTheme.Nen;
                using (var clearBrush = new SolidBrush(parentBg))
                    g.FillRectangle(clearBrush, nut.ClientRectangle);

                bool bat = nut.Enabled;
                Color fill = !bat ? Color.FromArgb(241, 244, 238)
                    : st.Pressed ? MilitaryTheme.Secondary
                    : st.Hover ? Color.FromArgb(232, 241, 224)
                    : Color.White;
                Color border = !bat ? Color.FromArgb(218, 224, 214)
                    : st.Pressed ? MilitaryTheme.Secondary
                    : st.Hover ? MilitaryTheme.Olive
                    : MilitaryTheme.Line;
                Color iconColor = !bat ? Color.FromArgb(168, 176, 165)
                    : st.Pressed ? Color.White
                    : MilitaryTheme.Primary;

                var rect = new Rectangle(1, 1, Math.Max(6, nut.Width - 3), Math.Max(6, nut.Height - 3));
                using var path = TaoHinhBoGoc(rect, 6);
                using var fillBrush = new SolidBrush(fill);
                using var borderPen = new Pen(border, st.Hover && bat ? 1.25F : 1F);
                g.FillPath(fillBrush, path);
                g.DrawPath(borderPen, path);

                int iconSize = Math.Clamp(Math.Min(nut.Width, nut.Height) - 12, 13, 18);
                var bmp = LayIconSvg(svg, iconSize, iconColor);
                if (bmp != null)
                {
                    int x = (nut.Width - iconSize) / 2;
                    int y = (nut.Height - iconSize) / 2;
                    g.DrawImage(bmp, new Rectangle(x, y, iconSize, iconSize));
                }
            }
            finally
            {
                g.SmoothingMode = oldSmooth;
            }
        };
    }

    public static void GanBadgeVaTienDoBang(DataGridView bang)
    {
        BatDoubleBuffer(bang);
        if (BangDaGanBadge.TryGetValue(bang, out _)) return;
        BangDaGanBadge.Add(bang, new object());
        bang.CellPainting += (_, e) => VeOTrangThaiHoacTienDo(bang, e);
    }

    private static void VeOTrangThaiHoacTienDo(DataGridView bang, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= bang.Columns.Count || e.Graphics == null)
            return;

        var col = bang.Columns[e.ColumnIndex];
        string prop = col.DataPropertyName ?? "";
        string text = e.FormattedValue?.ToString()?.Trim() ?? "";
        if (text.Length == 0) return;

        // 1. Cột tỷ lệ phần trăm tiến độ (VD: Dashboard TyLePhanCong)
        if (prop.StartsWith("TyLe", StringComparison.Ordinal) && decimal.TryParse(text.TrimEnd('%', ' '), out decimal pct))
        {
            e.PaintBackground(e.CellBounds, true);
            VeThanhTienDoMini(e.Graphics, e.CellBounds, (float)Math.Clamp(pct, 0m, 100m));
            e.Handled = true;
            return;
        }

        // 2. Cột trạng thái nghiệp vụ & chức vụ/vai trò -> vẽ Ant Design Semantic Pill Badge
        if (!prop.Contains("TrangThai", StringComparison.Ordinal)
            && !string.Equals(prop, "VaiTro", StringComparison.Ordinal)
            && !string.Equals(prop, "ChucVu", StringComparison.Ordinal))
        {
            return;
        }
        if (!LayMauTrangThai(text, out Color nenPill, out Color vienPill, out Color chuPill)) return;

        e.PaintBackground(e.CellBounds, true);
        var g = e.Graphics;
        var oldSmooth = g.SmoothingMode;
        var oldHint = g.TextRenderingHint;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        try
        {
            Size textSize = TextRenderer.MeasureText(g, text, FontBadge, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            int pillW = Math.Min(e.CellBounds.Width - 10, textSize.Width + 24);
            int pillH = Math.Min(e.CellBounds.Height - 8, 22);
            if (pillW < 36 || pillH < 16) return;

            int pillX = e.CellBounds.X + 8;
            int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;
            var pillRect = new Rectangle(pillX, pillY, pillW, pillH);

            using var path = TaoHinhBoGoc(pillRect, pillH / 2);
            using var fill = new SolidBrush(nenPill);
            using var border = new Pen(vienPill, 1F);
            g.FillPath(fill, path);
            g.DrawPath(border, path);

            // Chấm tròn trạng thái bên trái
            using var dotBrush = new SolidBrush(chuPill);
            g.FillEllipse(dotBrush, pillX + 7, pillY + (pillH - 6) / 2, 6, 6);

            var textRect = new Rectangle(pillX + 16, pillY, pillW - 20, pillH);
            TextRenderer.DrawText(g, text, FontBadge, textRect, chuPill,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            e.Handled = true;
        }
        finally
        {
            g.SmoothingMode = oldSmooth;
            g.TextRenderingHint = oldHint;
        }
    }

    private static void VeThanhTienDoMini(Graphics g, Rectangle cell, float pct)
    {
        var oldSmooth = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        try
        {
            string label = $"{pct:0.#}%";
            int textW = 46;
            int barW = Math.Max(24, cell.Width - textW - 18);
            int barH = 8;
            int barX = cell.X + 8;
            int barY = cell.Y + (cell.Height - barH) / 2;

            var trackRect = new Rectangle(barX, barY, barW, barH);
            using var trackPath = TaoHinhBoGoc(trackRect, 4);
            using var trackBrush = new SolidBrush(Color.FromArgb(228, 234, 224));
            g.FillPath(trackBrush, trackPath);

            int fillW = (int)Math.Round(barW * (pct / 100f));
            if (fillW >= 4)
            {
                Color barColor = pct >= 95f ? Color.FromArgb(36, 118, 56)
                    : pct >= 60f ? MilitaryTheme.Olive
                    : Color.FromArgb(186, 108, 16);
                using var fillPath = TaoHinhBoGoc(new Rectangle(barX, barY, fillW, barH), 4);
                using var fillBrush = new SolidBrush(barColor);
                g.FillPath(fillBrush, fillPath);
            }

            var lblRect = new Rectangle(barX + barW + 4, cell.Y, textW, cell.Height);
            TextRenderer.DrawText(g, label, FontBadge, lblRect, MilitaryTheme.Primary,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
        finally
        {
            g.SmoothingMode = oldSmooth;
        }
    }

    private static bool LayMauTrangThai(string status, out Color nen, out Color vien, out Color chu)
    {
        string s = status.ToLowerInvariant();
        if (s.Contains("trưởng khoa"))
        {
            nen = Color.FromArgb(254, 243, 199);
            vien = Color.FromArgb(217, 179, 88);
            chu = Color.FromArgb(120, 74, 8);
            return true;
        }

        if (s.Contains("chủ nhiệm bộ môn"))
        {
            nen = Color.FromArgb(224, 240, 255);
            vien = Color.FromArgb(147, 197, 253);
            chu = Color.FromArgb(29, 78, 137);
            return true;
        }

        if (s == "admin")
        {
            nen = Color.FromArgb(220, 237, 224);
            vien = Color.FromArgb(129, 178, 141);
            chu = Color.FromArgb(22, 78, 38);
            return true;
        }

        if (s.Contains("giảng viên") || s == "giảng chính")
        {
            nen = Color.FromArgb(238, 242, 236);
            vien = Color.FromArgb(196, 206, 189);
            chu = Color.FromArgb(53, 78, 50);
            return true;
        }

        if (s.Contains("trợ giảng") || s.Contains("chưa cấp"))
        {
            nen = Color.FromArgb(243, 244, 246);
            vien = Color.FromArgb(209, 213, 219);
            chu = Color.FromArgb(95, 105, 118);
            return true;
        }

        if (s.Contains("đã gửi pđt"))
        {
            nen = Color.FromArgb(224, 240, 255);
            vien = Color.FromArgb(147, 197, 253);
            chu = Color.FromArgb(29, 78, 137);
            return true;
        }

        if (s.Contains("đã duyệt") || s.Contains("đủ tiết") || s.Contains("đang mở")
            || s.Contains("hoạt động") || s.Contains("đang giảng") || s.Contains("bình thường"))
        {
            nen = Color.FromArgb(232, 245, 233);
            vien = Color.FromArgb(165, 214, 167);
            chu = Color.FromArgb(27, 94, 32);
            return true;
        }

        if (s.Contains("chờ duyệt") || s.Contains("chờ khoa") || s.Contains("chờ bộ môn")
            || s.Contains("thiếu") || s.Contains("tạm") || s.Contains("thi"))
        {
            nen = Color.FromArgb(255, 246, 224);
            vien = Color.FromArgb(238, 203, 126);
            chu = Color.FromArgb(135, 80, 8);
            return true;
        }

        if (s.Contains("từ chối") || s.Contains("chưa phân công") || s.Contains("cần chỉnh sửa")
            || s.Contains("trả lại") || s.Contains("khóa")
            || s.Contains("nghỉ") || s.Contains("bận") || s.Contains("lỗi"))
        {
            nen = Color.FromArgb(253, 236, 236);
            vien = Color.FromArgb(239, 174, 174);
            chu = Color.FromArgb(148, 36, 36);
            return true;
        }

        if (s.Contains("đã hủy") || s.Contains("đã học") || s.Contains("đóng") || s.Contains("vượt"))
        {
            nen = Color.FromArgb(236, 240, 235);
            vien = Color.FromArgb(196, 205, 194);
            chu = Color.FromArgb(62, 76, 60);
            return true;
        }

        nen = vien = chu = Color.Empty;
        return false;
    }

    public static void HienToastNeuHopLe(Control manHinh, string thongDiep, bool laLoi)
    {
        if (string.IsNullOrWhiteSpace(thongDiep)) return;
        if (manHinh.FindForm() is not Form frm || !frm.Visible || !frm.IsHandleCreated || frm.IsDisposed)
            return;

        string msg = thongDiep.Trim();
        if (laLoi)
        {
            AntdUI.Message.error(frm, msg, FontToast, 4);
            return;
        }

        bool laThanhCong = msg.Contains("thành công", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã lưu", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã thêm", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã tạo", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã xóa", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã gửi", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã nộp", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã trả lại", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã bỏ", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Khoa đã duyệt", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã cập nhật", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã duyệt", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã từ chối", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã hủy", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã xếp", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã xuất", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã nhập", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã đặt lại", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã khóa", StringComparison.OrdinalIgnoreCase)
            || msg.StartsWith("Đã mở", StringComparison.OrdinalIgnoreCase);

        if (laThanhCong)
            AntdUI.Message.success(frm, msg, FontToast, 3);
    }

    /// <summary>
    /// Tự động suy luận và gán AccessibleName tiếng Việt rõ nghĩa cho mọi control tương tác chưa có tên,
    /// đáp ứng quy chuẩn UI Automation của Microsoft Axe.Windows và trình đọc màn hình.
    /// </summary>
    public static void GanAccessibleNameTuDong(Control goc)
    {
        if (goc is Form frm && string.IsNullOrWhiteSpace(frm.AccessibleName) && !string.IsNullOrWhiteSpace(frm.Text))
            frm.AccessibleName = frm.Text;

        GanAccessibleDeQuy(goc);
    }

    private static void GanAccessibleDeQuy(Control cha)
    {
        var dsCon = cha.Controls.Cast<Control>().ToList();
        foreach (Control con in dsCon)
        {
            if (cha.Name == "pnlNoiDung" && con is UserControl && con.Name != "pnlContent") continue;
            if (CanAccessibleName(con) && string.IsNullOrWhiteSpace(con.AccessibleName))
            {
                con.AccessibleName = SuyLuanTenAccessible(con, cha, dsCon);
            }
            if (con.HasChildren) GanAccessibleDeQuy(con);
        }
    }

    private static bool CanAccessibleName(Control c) =>
        c is TextBox or ComboBox or NumericUpDown or DateTimePicker or ListBox or DataGridView or ProgressBar or CheckBox or PictureBox;

    private static string SuyLuanTenAccessible(Control c, Control cha, List<Control> anhEm)
    {
        if (!string.IsNullOrWhiteSpace(c.Text) && c is CheckBox)
            return c.Text.Trim();

        if (c is TextBox tb && !string.IsNullOrWhiteSpace(tb.PlaceholderText))
            return tb.PlaceholderText.Trim().TrimEnd('.');

        // Tìm Label đứng liền trước theo TabIndex hoặc vị trí hình học gần nhất trong cùng container
        Label? nhanGanNhat = anhEm
            .OfType<Label>()
            .Where(l => !string.IsNullOrWhiteSpace(l.Text) && l.Text.Length <= 48)
            .OrderBy(l =>
            {
                int dy = Math.Abs(l.Top - c.Top);
                int dx = c.Left >= l.Left ? c.Left - l.Right : 9999;
                return dy <= 28 && dx >= -12 ? dy + Math.Abs(dx) : 99999;
            })
            .FirstOrDefault(l => Math.Abs(l.Top - c.Top) <= 32);

        if (nhanGanNhat != null)
        {
            string tenNhan = nhanGanNhat.Text.Trim().TrimEnd(':', '*').Trim();
            if (tenNhan.Length > 0) return tenNhan;
        }

        return DichTenControlSangTiengViet(c);
    }

    private static string DichTenControlSangTiengViet(Control c)
    {
        string n = c.Name ?? "";
        if (c is DataGridView) return string.IsNullOrEmpty(n) ? "Bảng dữ liệu" : $"Bảng dữ liệu {LamDepTen(n)}";
        if (c is ProgressBar) return "Tiến độ hoàn thành";
        if (c is PictureBox) return "Biểu trưng Học viện";
        if (n.Contains("Tim", StringComparison.OrdinalIgnoreCase)) return "Từ khóa tìm kiếm";
        if (n.Contains("HocKy", StringComparison.OrdinalIgnoreCase)) return "Chọn học kỳ";
        if (n.Contains("Khoa", StringComparison.OrdinalIgnoreCase)) return "Chọn khoa";
        if (n.Contains("BoMon", StringComparison.OrdinalIgnoreCase)) return "Chọn bộ môn";
        if (n.Contains("GiaoVien", StringComparison.OrdinalIgnoreCase) || n.Contains("Gv", StringComparison.OrdinalIgnoreCase)) return "Chọn giảng viên";
        if (n.Contains("MonHoc", StringComparison.OrdinalIgnoreCase)) return "Chọn môn học";
        if (n.Contains("Phong", StringComparison.OrdinalIgnoreCase)) return "Chọn phòng học";
        if (n.Contains("Lop", StringComparison.OrdinalIgnoreCase)) return "Chọn lớp";
        if (n.Contains("TrangThai", StringComparison.OrdinalIgnoreCase)) return "Trạng thái";
        if (n.Contains("VaiTro", StringComparison.OrdinalIgnoreCase)) return "Vai trò";
        if (n.Contains("Co", StringComparison.OrdinalIgnoreCase)) return "Số dòng mỗi trang";
        if (n.Contains("Tuan", StringComparison.OrdinalIgnoreCase)) return "Chọn tuần học";
        if (n.Contains("Ca", StringComparison.OrdinalIgnoreCase) || n.Contains("Kip", StringComparison.OrdinalIgnoreCase)) return "Chọn kíp học";
        return LamDepTen(n);
    }

    private static string LamDepTen(string raw)
    {
        string s = raw;
        foreach (string prefix in new[] { "txt", "cbo", "nud", "dtp", "dgv", "lst", "chk", "prg", "pic" })
        {
            if (s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && s.Length > prefix.Length)
            {
                s = s[prefix.Length..];
                break;
            }
        }
        return string.IsNullOrWhiteSpace(s) ? "Điều khiển nhập liệu" : s;
    }

    private static GraphicsPath TaoHinhBoGoc(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (d <= 1)
        {
            path.AddRectangle(bounds);
            return path;
        }
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
