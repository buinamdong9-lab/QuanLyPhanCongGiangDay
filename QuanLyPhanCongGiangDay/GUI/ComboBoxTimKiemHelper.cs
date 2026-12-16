using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace QuanLyPhanCongGiangDay.GUI;

internal static partial class ComboBoxTimKiemHelper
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

        if (timKiem) GanSuKienTimKiem(cbo, st);
        DongBoDanhSachGoc(cbo, st);
    }

    private static void GanSuKienTimKiem(ComboBox cbo, TrangThaiCombo st)
    {
        cbo.Enter += (_, _) => KhiNhanTieuDiem(cbo, st);

        cbo.TextUpdate += (_, _) =>
        {
            if (!st.DangCapNhat && !st.BoQuaTextChanged) XuLyNguoiDungGo(cbo, st);
        };

        cbo.TextChanged += (_, _) => KhiVanBanThayDoi(cbo, st);

        cbo.SelectionChangeCommitted += (_, _) => KhiXacNhanLuaChon(cbo, st);

        cbo.PreviewKeyDown += (_, e) => KhiXemTruocPhim(cbo, st, e);

        cbo.KeyDown += (_, e) => XuLyPhim(cbo, st, e);

        cbo.Leave += (_, _) => KhiRoiO(cbo, st);

        cbo.Disposed += (_, _) => KhiHuyO(cbo, st);
    }

    private static void KhiNhanTieuDiem(ComboBox cbo, TrangThaiCombo st)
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
    }

    private static void KhiVanBanThayDoi(ComboBox cbo, TrangThaiCombo st)
    {
        // Bắt thêm Ctrl+V / Ctrl+X khi TextUpdate không tự bắn
        if (!st.DangCapNhat && !st.BoQuaTextChanged && !st.DangMoPopup && !st.DangChonTuPopup
            && cbo.Focused && cbo.Text != st.VanBanLanCuoi)
        {
            XuLyNguoiDungGo(cbo, st);
        }
    }

    private static void KhiXacNhanLuaChon(ComboBox cbo, TrangThaiCombo st)
    {
        if (st.DangCapNhat) return;
        DongPopup(st);
        st.DangLocDuLieu = false;
        if (cbo.SelectedItem != null)
        {
            st.MucCu = cbo.SelectedItem;
            st.VanBanLanCuoi = cbo.Text;
        }
    }

    private static void KhiXemTruocPhim(ComboBox cbo, TrangThaiCombo st, PreviewKeyDownEventArgs e)
    {
        if ((DangMoGoiY(cbo) || st.DangLocDuLieu)
            && e.KeyCode is Keys.Enter or Keys.Escape or Keys.Up or Keys.Down)
        {
            e.IsInputKey = true;
        }
    }

    private static void KhiRoiO(ComboBox cbo, TrangThaiCombo st)
    {
        if (st.DangChonTuPopup || st.DangMoPopup) return;
        if (st.Popup is { IsDisposed: false, Visible: true } && st.Popup.Bounds.Contains(Cursor.Position))
            return;
        HoanTatChon(cbo);
    }

    private static void KhiHuyO(ComboBox cbo, TrangThaiCombo st)
    {
        DongPopup(st);
        st.Popup?.Dispose();
        st.Popup = null;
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
