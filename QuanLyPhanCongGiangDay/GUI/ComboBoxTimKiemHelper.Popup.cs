using System.Globalization;
using System.Text;

namespace QuanLyPhanCongGiangDay.GUI;

internal static partial class ComboBoxTimKiemHelper
{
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

        int toiThieu = Math.Max(cbo.Width, 220);
        int toiDa = Math.Max(toiThieu, 560);
        int rongPopup = Math.Clamp(st.DoRongPopup, toiThieu, toiDa);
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
}
