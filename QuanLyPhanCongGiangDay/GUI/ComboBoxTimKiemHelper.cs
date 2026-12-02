using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class ComboBoxTimKiemHelper
{
    private const int CB_SHOWDROPDOWN = 0x014F;
    private const int MaxPopupItems = 12;
    private const int PopupItemHeight = 28;

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private sealed class TrangThaiCombo
    {
        public bool HoTroTimKiem;
        public bool DangCapNhat;
        public bool DangLocDuLieu;
        public bool ChuaNapDayDu;
        public bool CanDoRong = true;
        public bool DangChonTuPopup;
        public bool DangMoPopup;
        public bool BoQuaTextChanged;
        public List<object> Goc = [];
        public string[]? GocKhongDau;
        public List<object> KetQuaLoc = [];
        public string[] TokensHienTai = [];
        public int ChiSoGoiY = -1;
        public string ThongBaoGoiY = "";
        public string VanBanLanCuoi = "";
        public int DoRongPopup = 220;
        public string DisplayMember = "";
        public string ValueMember = "";
        public object? MucCu;
        public ToolStripDropDown? Popup;
        public Form? FormCha;
    }

    private sealed record MucGoiYTag(object Item, int Index, TrangThaiCombo State);

    private sealed class GoiYRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color MauVien = Color.FromArgb(196, 206, 189);
        private static readonly Color MauNenActive = Color.FromArgb(228, 239, 221);
        private static readonly Color MauNhanTrai = Color.FromArgb(53, 78, 50);
        private static readonly Color MauChuChinh = Color.FromArgb(30, 41, 30);
        private static readonly Color MauChuKhop = Color.FromArgb(24, 82, 34);
        private static readonly Color MauNenKhop = Color.FromArgb(215, 236, 204);
        private static readonly Color MauChuPhu = Color.FromArgb(105, 118, 102);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using var br = new SolidBrush(Color.White);
            e.Graphics.FillRectangle(br, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            var r = new Rectangle(0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
            using var pen = new Pen(MauVien);
            e.Graphics.DrawRectangle(pen, r);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // Bỏ lề icon mặc định của ToolStripDropDown để chữ căn thẳng lề trái gọn như ô tìm kiếm
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var rect = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
            if (e.Item.Tag is MucGoiYTag tag && tag.Index == tag.State.ChiSoGoiY)
            {
                using var br = new SolidBrush(MauNenActive);
                e.Graphics.FillRectangle(br, rect);
                using var bar = new SolidBrush(MauNhanTrai);
                e.Graphics.FillRectangle(bar, new Rectangle(rect.X, rect.Y, 3, rect.Height));
            }
            else
            {
                using var br = new SolidBrush(Color.White);
                e.Graphics.FillRectangle(br, rect);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            var textRect = new Rectangle(12, 0, Math.Max(10, e.Item.Width - 20), e.Item.Height);
            const TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                                        | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine
                                        | TextFormatFlags.NoPrefix;

            Font baseFont = e.TextFont ?? SystemFonts.MessageBoxFont ?? Control.DefaultFont;
            if (e.Item.Tag is not MucGoiYTag tag)
            {
                using var italicFont = new Font(baseFont, FontStyle.Italic);
                TextRenderer.DrawText(e.Graphics, e.Text, italicFont, textRect, MauChuPhu, flags);
                return;
            }

            string text = e.Text ?? "";
            var spans = TimDoanKhop(text, tag.State.TokensHienTai);
            if (spans.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, text, baseFont, textRect, MauChuChinh, flags);
                return;
            }

            // Vẽ từng đoạn chữ với highlight đậm tại vị trí khớp từ khóa (hỗ trợ cả tiếng Việt có dấu / không dấu)
            using var boldFont = new Font(baseFont, FontStyle.Bold);
            using var hlBrush = new SolidBrush(MauNenKhop);
            const TextFormatFlags segFlags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                                           | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine
                                           | TextFormatFlags.NoPrefix;
            int x = textRect.X;
            int maxX = textRect.Right;
            int pos = 0;

            foreach (var (start, length) in spans)
            {
                if (start > pos && x < maxX)
                {
                    string plain = text[pos..start];
                    var sz = TextRenderer.MeasureText(e.Graphics, plain, baseFont, Size.Empty, segFlags);
                    var r = new Rectangle(x, textRect.Y, Math.Min(sz.Width, maxX - x), textRect.Height);
                    TextRenderer.DrawText(e.Graphics, plain, baseFont, r, MauChuChinh, segFlags | TextFormatFlags.EndEllipsis);
                    x += sz.Width;
                }

                if (x < maxX)
                {
                    string match = text.Substring(start, length);
                    var sz = TextRenderer.MeasureText(e.Graphics, match, boldFont, Size.Empty, segFlags);
                    int w = Math.Min(sz.Width, maxX - x);
                    var r = new Rectangle(x, textRect.Y, w, textRect.Height);
                    e.Graphics.FillRectangle(hlBrush, new Rectangle(x, textRect.Y + 4, w, Math.Max(10, textRect.Height - 8)));
                    TextRenderer.DrawText(e.Graphics, match, boldFont, r, MauChuKhop, segFlags | TextFormatFlags.EndEllipsis);
                    x += sz.Width;
                }

                pos = start + length;
            }

            if (pos < text.Length && x < maxX)
            {
                string tail = text[pos..];
                var r = new Rectangle(x, textRect.Y, maxX - x, textRect.Height);
                TextRenderer.DrawText(e.Graphics, tail, baseFont, r, MauChuChinh, segFlags | TextFormatFlags.EndEllipsis);
            }
        }
    }

    private static readonly GoiYRenderer _renderer = new();
    private static readonly ConditionalWeakTable<ComboBox, TrangThaiCombo> _trangThai = new();
    private static readonly ConcurrentDictionary<(Type, string), Func<object, string>> _boDocHienThi = new();

    private static readonly string[] TenTimKiem =
    [
        "GiaoVien", "Phong", "Lhp", "Lcn", "Lop", "MonHoc", "BoMon", "Khoa", "HocKy", "Loai"
    ];

    public static bool LaComboBoxTimKiem(ComboBox cbo)
    {
        if (string.IsNullOrEmpty(cbo.Name)) return false;
        if (cbo.Name.Contains("KhoaHoc", StringComparison.OrdinalIgnoreCase)
            || cbo.Name.StartsWith("cboCo", StringComparison.OrdinalIgnoreCase))
            return false;
        return TenTimKiem.Any(t => cbo.Name.Contains(t, StringComparison.OrdinalIgnoreCase));
    }

    public static bool DangLoc(ComboBox cbo) =>
        _trangThai.TryGetValue(cbo, out var st) && (st.DangCapNhat || st.DangLocDuLieu);

    internal static bool DangMoGoiY(ComboBox cbo) =>
        _trangThai.TryGetValue(cbo, out var st) && st.Popup is { IsDisposed: false, Visible: true };

    internal static IReadOnlyList<object> LayKetQuaGoiY(ComboBox cbo) =>
        _trangThai.TryGetValue(cbo, out var st) ? st.KetQuaLoc : Array.Empty<object>();

    internal static int LayChiSoGoiYDangChon(ComboBox cbo) =>
        _trangThai.TryGetValue(cbo, out var st) ? st.ChiSoGoiY : -1;

    internal static string LayThongBaoGoiY(ComboBox cbo) =>
        _trangThai.TryGetValue(cbo, out var st) ? st.ThongBaoGoiY : "";

    internal static void ChonGoiYTheoChiSo(ComboBox cbo, int index)
    {
        if (!_trangThai.TryGetValue(cbo, out var st) || index < 0 || index >= st.KetQuaLoc.Count)
            return;
        ChonMucVaDongPopup(cbo, st, st.KetQuaLoc[index]);
    }

    public static void GanNguonNhanh(
        ComboBox cbo, object? dataSource, string? displayMember = null, string? valueMember = null,
        int? chonIndex = null, bool hoanNapWin32 = false)
    {
        if (_trangThai.TryGetValue(cbo, out var stCu))
            DongPopup(stCu);

        cbo.BeginUpdate();
        try
        {
            bool doiMember = (displayMember != null && cbo.DisplayMember != displayMember)
                          || (valueMember != null && cbo.ValueMember != valueMember);
            if (doiMember && cbo.DataSource != null)
                cbo.DataSource = null;
            if (displayMember != null && cbo.DisplayMember != displayMember)
                cbo.DisplayMember = displayMember;
            if (valueMember != null && cbo.ValueMember != valueMember)
                cbo.ValueMember = valueMember;

            if (hoanNapWin32
                && chonIndex == 0
                && dataSource is IList danhSachLon
                && danhSachLon.Count > 120
                && _trangThai.TryGetValue(cbo, out var st)
                && st.HoTroTimKiem)
            {
                st.DangCapNhat = true;
                try
                {
                    st.DisplayMember = cbo.DisplayMember;
                    st.ValueMember = cbo.ValueMember;
                    st.DangLocDuLieu = false;
                    st.ChuaNapDayDu = true;
                    st.CanDoRong = true;
                    st.GocKhongDau = null;
                    st.KetQuaLoc.Clear();
                    st.TokensHienTai = [];
                    st.ChiSoGoiY = -1;
                    st.ThongBaoGoiY = "";
                    st.Goc.Clear();
                    if (st.Goc.Capacity < danhSachLon.Count) st.Goc.Capacity = danhSachLon.Count;
                    for (int i = 0; i < danhSachLon.Count; i++)
                    {
                        object? it = danhSachLon[i];
                        if (it != null) st.Goc.Add(it);
                    }

                    object mucDau = st.Goc[0];
                    var rutGon = Array.CreateInstance(mucDau.GetType(), 1);
                    rutGon.SetValue(mucDau, 0);
                    cbo.DataSource = rutGon;
                    cbo.SelectedIndex = 0;
                    st.MucCu = mucDau;
                    st.VanBanLanCuoi = cbo.Text;
                }
                finally
                {
                    st.DangCapNhat = false;
                }
                return;
            }

            cbo.DataSource = dataSource;
            if (chonIndex.HasValue && cbo.Items.Count > chonIndex.Value && chonIndex.Value >= 0)
                cbo.SelectedIndex = chonIndex.Value;
            if (_trangThai.TryGetValue(cbo, out var stSau))
                stSau.VanBanLanCuoi = cbo.Text;
        }
        finally
        {
            cbo.EndUpdate();
        }
    }

    public static void ChuanHoaTatCaComboBox(Control goc)
    {
        foreach (Control con in goc.Controls)
        {
            if (con is ComboBox cbo) GanChoComboBox(cbo);
            if (con.HasChildren) ChuanHoaTatCaComboBox(con);
        }
    }

    public static void GanChoComboBox(ComboBox cbo)
    {
        if (_trangThai.TryGetValue(cbo, out _)) return;
        bool timKiem = LaComboBoxTimKiem(cbo);
        var st = new TrangThaiCombo { HoTroTimKiem = timKiem };
        _trangThai.Add(cbo, st);

        cbo.IntegralHeight = false;
        if (cbo.MaxDropDownItems < 12) cbo.MaxDropDownItems = 12;
        if (timKiem)
        {
            cbo.DropDownStyle = ComboBoxStyle.DropDown;
            cbo.AutoCompleteMode = AutoCompleteMode.None;
            cbo.AutoCompleteSource = AutoCompleteSource.None;
        }

        cbo.DataSourceChanged += (_, _) =>
        {
            if (st.DangCapNhat) return;
            DongPopup(st);
            DongBoDanhSachGoc(cbo, st);
        };
        cbo.DropDown += (_, _) =>
        {
            DongPopup(st);
            if (st.ChuaNapDayDu)
                KhoiPhucDanhSachGoc(cbo, st, st.MucCu ?? st.Goc.FirstOrDefault());
            if (st.CanDoRong) CapNhatDoRongDanhSach(cbo);
        };
        cbo.SelectedIndexChanged += (_, _) =>
        {
            if (!st.DangCapNhat && !st.DangLocDuLieu && cbo.SelectedItem != null)
            {
                st.MucCu = cbo.SelectedItem;
                st.VanBanLanCuoi = cbo.Text;
            }
        };

        if (timKiem)
        {
            cbo.Enter += (_, _) =>
            {
                GanSuKienFormCha(cbo, st);
                if (cbo.IsHandleCreated && !st.DangLocDuLieu && !st.DangMoPopup && !cbo.DroppedDown && !DangMoGoiY(cbo))
                {
                    cbo.BeginInvoke(() =>
                    {
                        if (!cbo.IsDisposed && cbo.Focused && !cbo.DroppedDown && !DangMoGoiY(cbo) && !st.DangLocDuLieu)
                            cbo.SelectAll();
                    });
                }
            };

            cbo.TextUpdate += (_, _) =>
            {
                if (!st.DangCapNhat && !st.BoQuaTextChanged) XuLyNguoiDungGo(cbo, st);
            };

            cbo.TextChanged += (_, _) =>
            {
                // Bắt thêm Ctrl+V / Ctrl+X khi TextUpdate không tự bắn
                if (!st.DangCapNhat && !st.BoQuaTextChanged && !st.DangMoPopup && !st.DangChonTuPopup
                    && cbo.Focused && cbo.Text != st.VanBanLanCuoi)
                {
                    XuLyNguoiDungGo(cbo, st);
                }
            };

            cbo.SelectionChangeCommitted += (_, _) =>
            {
                if (st.DangCapNhat) return;
                DongPopup(st);
                st.DangLocDuLieu = false;
                if (cbo.SelectedItem != null)
                {
                    st.MucCu = cbo.SelectedItem;
                    st.VanBanLanCuoi = cbo.Text;
                }
            };

            cbo.PreviewKeyDown += (_, e) =>
            {
                if ((DangMoGoiY(cbo) || st.DangLocDuLieu)
                    && e.KeyCode is Keys.Enter or Keys.Escape or Keys.Up or Keys.Down)
                {
                    e.IsInputKey = true;
                }
            };

            cbo.KeyDown += (_, e) => XuLyPhim(cbo, st, e);

            cbo.Leave += (_, _) =>
            {
                if (st.DangChonTuPopup || st.DangMoPopup) return;
                if (st.Popup is { IsDisposed: false, Visible: true } && st.Popup.Bounds.Contains(Cursor.Position))
                    return;
                HoanTatChon(cbo);
            };

            cbo.Disposed += (_, _) =>
            {
                DongPopup(st);
                st.Popup?.Dispose();
                st.Popup = null;
            };
        }

        DongBoDanhSachGoc(cbo, st);
    }

    private static void GanSuKienFormCha(ComboBox cbo, TrangThaiCombo st)
    {
        Form? frm = cbo.FindForm();
        if (frm == null || ReferenceEquals(frm, st.FormCha)) return;
        st.FormCha = frm;
        frm.Deactivate += (_, _) => DongPopup(st);
        frm.Move += (_, _) => DongPopup(st);
        frm.Resize += (_, _) => DongPopup(st);
    }

    private static void XuLyNguoiDungGo(ComboBox cbo, TrangThaiCombo st)
    {
        if (st.Goc.Count == 0) return;

        string vanBan = cbo.Text;
        int caret = cbo.SelectionStart;

        // Nếu người dùng đã mở Win32 dropdown trước rồi mới gõ -> đóng dropdown gốc sạch sẽ, giữ nguyên chữ & con trỏ
        if (cbo.IsHandleCreated && cbo.DroppedDown)
        {
            st.DangCapNhat = true;
            try
            {
                SendMessage(cbo.Handle, CB_SHOWDROPDOWN, IntPtr.Zero, IntPtr.Zero);
                if (cbo.Text != vanBan) cbo.Text = vanBan;
                cbo.SelectionStart = Math.Clamp(caret, 0, vanBan.Length);
                cbo.SelectionLength = 0;
            }
            finally
            {
                st.DangCapNhat = false;
            }
        }

        ApDungLoc(cbo, vanBan);
    }

    private static void XuLyPhim(ComboBox cbo, TrangThaiCombo st, KeyEventArgs e)
    {
        bool dangMo = DangMoGoiY(cbo);
        int soHien = Math.Min(MaxPopupItems, st.KetQuaLoc.Count);

        if (e.KeyCode == Keys.Down)
        {
            if (dangMo)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (soHien > 0)
                {
                    st.ChiSoGoiY = st.ChiSoGoiY < 0 ? 0 : (st.ChiSoGoiY + 1) % soHien;
                    st.Popup?.Invalidate();
                }
            }
            else if (st.DangLocDuLieu)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                HienPopupGoiY(cbo, st);
            }
            return;
        }

        if (e.KeyCode == Keys.Up)
        {
            if (dangMo)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (soHien > 0)
                {
                    st.ChiSoGoiY = st.ChiSoGoiY <= 0 ? soHien - 1 : st.ChiSoGoiY - 1;
                    st.Popup?.Invalidate();
                }
            }
            return;
        }

        if (e.KeyCode == Keys.Enter)
        {
            if (dangMo || st.DangLocDuLieu)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                HoanTatChon(cbo);
            }
            else if (cbo.DroppedDown)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                cbo.DroppedDown = false;
                HoanTatChon(cbo);
            }
            return;
        }

        if (e.KeyCode == Keys.Escape && (dangMo || st.DangLocDuLieu))
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            HuyTimKiem(cbo, st);
        }
    }

    public static void CapNhatDoRongDanhSach(ComboBox cbo)
    {
        int toiThieu = Math.Max(cbo.Width, 160);
        int toiDa = Math.Max(toiThieu, 560);
        int rongNhat = toiThieu;
        var mau = LayChuoiMauDeDo(cbo);
        foreach (string text in mau)
        {
            if (text.Length == 0) continue;
            int w = TextRenderer.MeasureText(text, cbo.Font).Width + SystemInformation.VerticalScrollBarWidth + 24;
            if (w > rongNhat) rongNhat = w;
        }
        cbo.DropDownWidth = Math.Clamp(rongNhat, toiThieu, toiDa);
        if (_trangThai.TryGetValue(cbo, out var st))
            st.CanDoRong = false;
    }

    internal static void ApDungLoc(ComboBox cbo, string tuKhoa)
    {
        if (!_trangThai.TryGetValue(cbo, out var st) || !st.HoTroTimKiem || st.Goc.Count == 0) return;

        string boLoc = tuKhoa ?? "";
        st.VanBanLanCuoi = boLoc;

        if (string.IsNullOrWhiteSpace(boLoc))
        {
            st.DangLocDuLieu = false;
            st.TokensHienTai = [];
            st.KetQuaLoc = [.. st.Goc];
        }
        else
        {
            st.DangLocDuLieu = true;
            string[] index = DamBaoChiMucKhongDau(cbo, st);
            string chuan = BoDau(boLoc);
            string[] tokens = chuan.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            st.TokensHienTai = tokens;

            var nhomChinhXac = new List<object>(4);
            var nhomDauChuoi = new List<object>(16);
            var nhomChua = new List<object>(32);

            for (int i = 0; i < st.Goc.Count; i++)
            {
                string s = index[i];
                if (!KhopTokens(s, tokens)) continue;

                if (s == chuan)
                    nhomChinhXac.Add(st.Goc[i]);
                else if (s.StartsWith(chuan, StringComparison.Ordinal)
                         || (tokens.Length > 0 && s.StartsWith(tokens[0], StringComparison.Ordinal)))
                    nhomDauChuoi.Add(st.Goc[i]);
                else
                    nhomChua.Add(st.Goc[i]);
            }

            var ketQua = new List<object>(nhomChinhXac.Count + nhomDauChuoi.Count + nhomChua.Count);
            ketQua.AddRange(nhomChinhXac);
            ketQua.AddRange(nhomDauChuoi);
            ketQua.AddRange(nhomChua);
            st.KetQuaLoc = ketQua;
        }

        st.ChiSoGoiY = st.KetQuaLoc.Count > 0 ? 0 : -1;
        st.ThongBaoGoiY = st.KetQuaLoc.Count switch
        {
            0 => "Không tìm thấy kết quả phù hợp",
            > MaxPopupItems => $"Hiển thị {MaxPopupItems} / {st.KetQuaLoc.Count} kết quả — gõ thêm để thu hẹp…",
            _ => ""
        };

        CapNhatDoRongTuKetQua(cbo, st);

        if (cbo.IsHandleCreated && cbo.Visible)
        {
            HienPopupGoiY(cbo, st);
        }
    }

    private static void CapNhatDoRongTuKetQua(ComboBox cbo, TrangThaiCombo st)
    {
        int toiThieu = Math.Max(cbo.Width, 220);
        int toiDa = Math.Max(toiThieu, 560);
        int rongNhat = toiThieu;
        int soKiem = Math.Min(MaxPopupItems, st.KetQuaLoc.Count);
        for (int i = 0; i < soKiem; i++)
        {
            string s = LayChuoiHienThi(cbo, st.KetQuaLoc[i], st.DisplayMember);
            int w = TextRenderer.MeasureText(s, cbo.Font).Width + SystemInformation.VerticalScrollBarWidth + 28;
            if (w > rongNhat) rongNhat = w;
        }
        st.DoRongPopup = Math.Clamp(rongNhat, toiThieu, toiDa);

        // TUYỆT ĐỐI không gán cbo.DropDownWidth khi người dùng đang gõ (cbo.Focused),
        // vì Win32 CB_SETDROPPEDWIDTH sẽ tự động gọi WM_SETTEXT + SelectAll ghi đè chữ đang gõ.
        if (!cbo.Focused && cbo.DropDownWidth != st.DoRongPopup)
            cbo.DropDownWidth = st.DoRongPopup;
    }

    private static void HienPopupGoiY(ComboBox cbo, TrangThaiCombo st)
    {
        if (!cbo.IsHandleCreated || cbo.IsDisposed || !cbo.Visible) return;

        var popup = st.Popup;
        if (popup == null || popup.IsDisposed)
        {
            popup = new ToolStripDropDown
            {
                AutoClose = false,
                AutoSize = true,
                DropShadowEnabled = true,
                Padding = new Padding(1),
                Margin = Padding.Empty,
                ShowItemToolTips = false,
                TabStop = false,
                Renderer = _renderer
            };
            st.Popup = popup;
        }

        int rongPopup = Math.Clamp(st.DoRongPopup, Math.Max(cbo.Width, 220), 560);
        int soHien = Math.Min(MaxPopupItems, st.KetQuaLoc.Count);

        popup.Items.Clear();
        if (soHien == 0)
        {
            var emptyItem = new ToolStripMenuItem(st.ThongBaoGoiY)
            {
                AutoSize = false,
                Size = new Size(rongPopup, PopupItemHeight),
                Font = cbo.Font,
                Enabled = false
            };
            popup.Items.Add(emptyItem);
        }
        else
        {
            for (int i = 0; i < soHien; i++)
            {
                object muc = st.KetQuaLoc[i];
                string nhan = LayChuoiHienThi(cbo, muc, st.DisplayMember);
                int idx = i;
                var mi = new ToolStripMenuItem(nhan)
                {
                    AutoSize = false,
                    Size = new Size(rongPopup, PopupItemHeight),
                    Font = cbo.Font,
                    Tag = new MucGoiYTag(muc, idx, st)
                };
                mi.MouseMove += (_, _) =>
                {
                    if (st.ChiSoGoiY != idx)
                    {
                        st.ChiSoGoiY = idx;
                        popup.Invalidate();
                    }
                };
                mi.MouseDown += (_, me) =>
                {
                    if (me.Button != MouseButtons.Left) return;
                    ChonMucVaDongPopup(cbo, st, muc);
                };
                popup.Items.Add(mi);
            }

            if (st.KetQuaLoc.Count > MaxPopupItems)
            {
                var infoItem = new ToolStripMenuItem(st.ThongBaoGoiY)
                {
                    AutoSize = false,
                    Size = new Size(rongPopup, PopupItemHeight - 2),
                    Font = cbo.Font,
                    Enabled = false
                };
                popup.Items.Add(infoItem);
            }
        }

        Point viTri = new(0, cbo.Height + 1);
        if (!popup.Visible)
        {
            string vanBanTruoc = cbo.Text;
            int caretTruoc = cbo.SelectionStart;
            int chonTruoc = cbo.SelectionLength;
            st.DangMoPopup = true;
            try
            {
                popup.Show(cbo, viTri, ToolStripDropDownDirection.BelowRight);
                if (!cbo.IsDisposed && !cbo.Focused && cbo.CanFocus)
                    cbo.Focus();
                if (!cbo.IsDisposed)
                {
                    st.BoQuaTextChanged = true;
                    try
                    {
                        if (cbo.Text != vanBanTruoc) cbo.Text = vanBanTruoc;
                        cbo.SelectionStart = Math.Clamp(caretTruoc, 0, cbo.Text.Length);
                        cbo.SelectionLength = Math.Clamp(chonTruoc, 0, cbo.Text.Length - cbo.SelectionStart);
                    }
                    finally
                    {
                        st.BoQuaTextChanged = false;
                    }
                }
            }
            finally
            {
                st.DangMoPopup = false;
            }
        }
        else
        {
            popup.PerformLayout();
            popup.Invalidate();
        }
    }

    private static void DongPopup(TrangThaiCombo st)
    {
        if (st.Popup is { IsDisposed: false, Visible: true })
            st.Popup.Close(ToolStripDropDownCloseReason.CloseCalled);
    }

    private static void HuyTimKiem(ComboBox cbo, TrangThaiCombo st)
    {
        DongPopup(st);
        object? mucCu = st.MucCu ?? st.Goc.FirstOrDefault();
        if (mucCu != null)
            ChonMucVaDongPopup(cbo, st, mucCu, baoDoiChon: false);
    }

    private static void ChonMucVaDongPopup(ComboBox cbo, TrangThaiCombo st, object mucChon, bool baoDoiChon = true)
    {
        st.DangChonTuPopup = true;
        st.BoQuaTextChanged = true;
        try
        {
            DongPopup(st);
            object? mucTruoc = st.MucCu;
            bool coDoi = baoDoiChon && !Equals(mucTruoc, mucChon);

            if (st.ChuaNapDayDu || cbo.Items.IndexOf(mucChon) < 0)
            {
                KhoiPhucDanhSachGoc(cbo, st, mucChon, thongBao: coDoi);
            }
            else if (coDoi)
            {
                st.DangLocDuLieu = false;
                cbo.SelectedItem = mucChon;
                st.MucCu = cbo.SelectedItem ?? mucChon;
                st.VanBanLanCuoi = cbo.Text;
            }
            else
            {
                st.DangCapNhat = true;
                try
                {
                    st.DangLocDuLieu = false;
                    cbo.SelectedItem = mucChon;
                    string hien = LayChuoiHienThi(cbo, mucChon, st.DisplayMember);
                    if (cbo.Text != hien) cbo.Text = hien;
                    cbo.SelectionStart = hien.Length;
                    cbo.SelectionLength = 0;
                    st.MucCu = cbo.SelectedItem ?? mucChon;
                    st.VanBanLanCuoi = cbo.Text;
                }
                finally
                {
                    st.DangCapNhat = false;
                }
            }
        }
        finally
        {
            st.BoQuaTextChanged = false;
            st.DangChonTuPopup = false;
        }
    }

    internal static void HoanTatChon(ComboBox cbo)
    {
        if (!_trangThai.TryGetValue(cbo, out var st) || !st.HoTroTimKiem || st.Goc.Count == 0 || st.DangCapNhat)
            return;

        bool dangMo = DangMoGoiY(cbo);
        DongPopup(st);

        if (!st.DangLocDuLieu && !dangMo && cbo.SelectedItem != null)
        {
            string hien = LayChuoiHienThi(cbo, cbo.SelectedItem, st.DisplayMember);
            if (string.Equals(cbo.Text, hien, StringComparison.Ordinal))
            {
                st.MucCu = cbo.SelectedItem;
                st.VanBanLanCuoi = cbo.Text;
                return;
            }
        }

        object? mucChon = null;
        string vanBan = cbo.Text.Trim();

        if (st.ChiSoGoiY >= 0 && st.ChiSoGoiY < st.KetQuaLoc.Count)
        {
            mucChon = st.KetQuaLoc[st.ChiSoGoiY];
        }
        else if (vanBan.Length == 0)
        {
            mucChon = st.Goc[0];
        }
        else if (st.KetQuaLoc.Count > 0)
        {
            mucChon = st.KetQuaLoc[0];
        }
        else
        {
            string[] index = DamBaoChiMucKhongDau(cbo, st);
            string chuan = BoDau(vanBan);
            string[] tokens = chuan.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < index.Length; i++)
            {
                if (index[i] == chuan) { mucChon = st.Goc[i]; break; }
            }
            if (mucChon == null)
            {
                for (int i = 0; i < index.Length; i++)
                {
                    if (KhopTokens(index[i], tokens)) { mucChon = st.Goc[i]; break; }
                }
            }
            mucChon ??= st.MucCu ?? st.Goc[0];
        }

        ChonMucVaDongPopup(cbo, st, mucChon);
    }

    public static string BoDau(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        string normalized = text.Trim().Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (char c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    public static bool KhopTimKiem(string hienThi, string tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa)) return true;
        string nguon = BoDau(hienThi);
        string[] tokens = BoDau(tuKhoa).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return KhopTokens(nguon, tokens);
    }

    private static List<(int Start, int Length)> TimDoanKhop(string goc, string[] tokens)
    {
        if (string.IsNullOrEmpty(goc) || tokens.Length == 0) return [];

        // Ánh xạ mỗi ký tự không dấu về vị trí chỉ số ký tự tương ứng trên chuỗi gốc có dấu
        var khongDau = new StringBuilder(goc.Length);
        var mapIdx = new List<int>(goc.Length);
        for (int i = 0; i < goc.Length; i++)
        {
            char ch = goc[i];
            if (ch == 'đ' || ch == 'Đ')
            {
                khongDau.Append('d');
                mapIdx.Add(i);
                continue;
            }
            string decomp = ch.ToString().Normalize(NormalizationForm.FormD);
            foreach (char d in decomp)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(d) != UnicodeCategory.NonSpacingMark)
                {
                    khongDau.Append(char.ToLowerInvariant(d));
                    mapIdx.Add(i);
                }
            }
        }

        string s = khongDau.ToString();
        var raw = new List<(int Start, int End)>(tokens.Length);
        foreach (string token in tokens)
        {
            if (token.Length == 0) continue;
            int idx = s.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0 || idx + token.Length > mapIdx.Count) continue;
            int origStart = mapIdx[idx];
            int origEnd = mapIdx[idx + token.Length - 1] + 1;
            raw.Add((origStart, origEnd));
        }

        if (raw.Count == 0) return [];
        raw.Sort((a, b) => a.Start != b.Start ? a.Start.CompareTo(b.Start) : a.End.CompareTo(b.End));

        var merged = new List<(int Start, int Length)>(raw.Count);
        int curS = raw[0].Start, curE = raw[0].End;
        for (int i = 1; i < raw.Count; i++)
        {
            if (raw[i].Start <= curE)
                curE = Math.Max(curE, raw[i].End);
            else
            {
                merged.Add((curS, curE - curS));
                curS = raw[i].Start;
                curE = raw[i].End;
            }
        }
        merged.Add((curS, curE - curS));
        return merged;
    }

    private static bool KhopTokens(string nguonKhongDau, string[] tokens)
    {
        for (int i = 0; i < tokens.Length; i++)
        {
            if (!nguonKhongDau.Contains(tokens[i], StringComparison.Ordinal)) return false;
        }
        return true;
    }

    private static string[] DamBaoChiMucKhongDau(ComboBox cbo, TrangThaiCombo st)
    {
        if (st.GocKhongDau != null && st.GocKhongDau.Length == st.Goc.Count)
            return st.GocKhongDau;

        var mang = new string[st.Goc.Count];
        string dm = st.DisplayMember;
        for (int i = 0; i < st.Goc.Count; i++)
        {
            mang[i] = BoDau(LayChuoiHienThi(cbo, st.Goc[i], dm));
        }
        st.GocKhongDau = mang;
        return mang;
    }

    private static void DongBoDanhSachGoc(ComboBox cbo, TrangThaiCombo st)
    {
        st.DisplayMember = cbo.DisplayMember;
        st.ValueMember = cbo.ValueMember;
        st.DangLocDuLieu = false;
        st.ChuaNapDayDu = false;
        st.CanDoRong = true;
        st.GocKhongDau = null;
        st.KetQuaLoc.Clear();
        st.TokensHienTai = [];
        st.ChiSoGoiY = -1;
        st.ThongBaoGoiY = "";
        st.Goc.Clear();
        if (cbo.DataSource is ICollection col)
        {
            if (st.Goc.Capacity < col.Count) st.Goc.Capacity = col.Count;
            foreach (object? item in col)
                if (item != null) st.Goc.Add(item);
        }
        else if (cbo.DataSource is IEnumerable nguon)
        {
            foreach (object? item in nguon)
                if (item != null) st.Goc.Add(item);
        }
        else if (cbo.Items.Count > 0)
        {
            foreach (object? item in cbo.Items)
                if (item != null) st.Goc.Add(item);
        }
        if (cbo.SelectedItem != null) st.MucCu = cbo.SelectedItem;
        else if (st.Goc.Count > 0) st.MucCu = st.Goc[0];
        st.VanBanLanCuoi = cbo.Text;
    }

    private static void KhoiPhucDanhSachGoc(ComboBox cbo, TrangThaiCombo st, object? mucChon, bool thongBao = false)
    {
        object? mucTruoc = st.MucCu;
        st.DangCapNhat = true;
        cbo.BeginUpdate();
        try
        {
            st.DangLocDuLieu = false;
            st.ChuaNapDayDu = false;
            st.CanDoRong = true;
            if (!string.IsNullOrEmpty(st.DisplayMember) && cbo.DisplayMember != st.DisplayMember)
                cbo.DisplayMember = st.DisplayMember;
            if (!string.IsNullOrEmpty(st.ValueMember) && cbo.ValueMember != st.ValueMember)
                cbo.ValueMember = st.ValueMember;
            if (!ReferenceEquals(cbo.DataSource, st.Goc))
                cbo.DataSource = st.Goc;
            if (!thongBao || Equals(mucTruoc, mucChon))
            {
                if (mucChon != null) cbo.SelectedItem = mucChon;
                else if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
                st.MucCu = cbo.SelectedItem;
                st.VanBanLanCuoi = cbo.Text;
            }
            else
            {
                cbo.SelectedIndex = -1;
                cbo.SelectedIndex = -1;
            }
        }
        finally
        {
            cbo.EndUpdate();
            st.DangCapNhat = false;
        }
        if (thongBao && !Equals(mucTruoc, mucChon) && mucChon != null)
        {
            cbo.SelectedItem = mucChon;
            st.MucCu = cbo.SelectedItem;
            st.VanBanLanCuoi = cbo.Text;
        }
    }

    private static List<string> LayChuoiMauDeDo(ComboBox cbo)
    {
        const int MaxSamples = 6;
        string dm = cbo.DisplayMember;

        IList? nguon = _trangThai.TryGetValue(cbo, out var st) && !st.DangLocDuLieu && st.Goc.Count > 0
            ? st.Goc
            : cbo.Items;

        int n = nguon.Count;
        if (n == 0) return [];
        if (n <= MaxSamples)
        {
            var small = new List<string>(n);
            for (int i = 0; i < n; i++)
            {
                object? it = nguon[i];
                if (it != null) small.Add(LayChuoiHienThi(cbo, it, dm));
            }
            return small;
        }

        // Tìm tối đa 6 chuỗi dài nhất chỉ trong 1 lượt duyệt O(N), không sắp xếp mảng lớn
        var top = new List<string>(MaxSamples);
        int minLenInTop = 0;
        for (int i = 0; i < n; i++)
        {
            object? it = nguon[i];
            if (it == null) continue;
            string s = LayChuoiHienThi(cbo, it, dm);
            if (top.Count < MaxSamples)
            {
                top.Add(s);
                if (top.Count == MaxSamples)
                    minLenInTop = top.Min(x => x.Length);
            }
            else if (s.Length > minLenInTop)
            {
                int idxMin = 0;
                for (int k = 1; k < MaxSamples; k++)
                    if (top[k].Length < top[idxMin].Length) idxMin = k;
                top[idxMin] = s;
                minLenInTop = top.Min(x => x.Length);
            }
        }
        return top;
    }

    private static string LayChuoiHienThi(ComboBox cbo, object item, string? displayMember = null)
    {
        string dm = !string.IsNullOrEmpty(displayMember) ? displayMember : cbo.DisplayMember;
        if (string.IsNullOrEmpty(dm))
            return item.ToString() ?? "";

        var getter = _boDocHienThi.GetOrAdd((item.GetType(), dm), static key => TaoGetterNhanh(key.Item1, key.Item2));
        return getter(item);
    }

    private static Func<object, string> TaoGetterNhanh(Type type, string propName)
    {
        PropertyInfo? prop = type.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
        if (prop == null || !prop.CanRead)
            return static obj => obj.ToString() ?? "";

        var param = Expression.Parameter(typeof(object), "obj");
        var cast = Expression.Convert(param, type);
        var access = Expression.Property(cast, prop);
        if (prop.PropertyType == typeof(string))
        {
            var coalesce = Expression.Coalesce(access, Expression.Constant(""));
            return Expression.Lambda<Func<object, string>>(coalesce, param).Compile();
        }

        var boxed = Expression.Convert(access, typeof(object));
        var toStr = Expression.Call(typeof(Convert), nameof(Convert.ToString), Type.EmptyTypes, boxed);
        var safe = Expression.Coalesce(toStr, Expression.Constant(""));
        return Expression.Lambda<Func<object, string>>(safe, param).Compile();
    }
}
