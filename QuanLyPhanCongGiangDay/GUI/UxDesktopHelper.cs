using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class UxDesktopHelper
{
    internal static string? ChuoiTuyChon(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private sealed class TrangThaiSapXep
    {
        public string? Cot;
        public bool Tang = true;
    }

    private static readonly ConditionalWeakTable<DataGridView, TrangThaiSapXep> _bangDaGan = new();
    private static readonly ConditionalWeakTable<Control, ErrorProvider> _loiDaGan = new();

    internal static readonly Color MauThanhCong = Color.FromArgb(22, 101, 52);
    internal static bool TatHopThoaiChoTest { get; set; }
    internal static string? ThongBaoHopThoaiCuoi { get; private set; }

    public static bool ChonDongTheoMa(DataGridView bang, string? ma)
    {
        if (string.IsNullOrWhiteSpace(ma) || bang.Rows.Count == 0 || bang.Columns.Count == 0) return false;
        for (int i = 0; i < bang.Rows.Count; i++)
        {
            if (string.Equals(bang.Rows[i].Cells[0].Value?.ToString(), ma, StringComparison.OrdinalIgnoreCase))
            {
                bang.CurrentCell = bang.Rows[i].Cells[0];
                return true;
            }
        }
        return false;
    }

    public static void BaoKetQuaThaoTac(
        Control owner,
        Label lblBao,
        string tieuDe,
        string thongBaoNgan,
        string? chiTiet = null,
        bool hienHopThoai = true,
        bool timThaySauTai = true,
        string? ghiChuNgoaiBoLoc = null)
    {
        if (owner.IsDisposed) return;
        string ngan = thongBaoNgan;
        string dayDu = string.IsNullOrWhiteSpace(chiTiet) ? thongBaoNgan : chiTiet;
        if (!timThaySauTai && !string.IsNullOrWhiteSpace(ghiChuNgoaiBoLoc))
        {
            ngan += $" ({ghiChuNgoaiBoLoc})";
            dayDu += $"\n\nLưu ý: {ghiChuNgoaiBoLoc}";
        }
        lblBao.ForeColor = MauThanhCong;
        lblBao.Text = $"✔ {ngan}";
        ThongBaoHopThoaiCuoi = $"{tieuDe}: {dayDu}";
        if (hienHopThoai && !TatHopThoaiChoTest)
            MessageBox.Show(owner, dayDu, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static readonly string[] TienToSo =
    [
        "SoTiet", "SiSo", "SucChua", "DinhMuc", "Tong", "Tiet",
        "SoLop", "SoGiaoVien", "SoBuoi", "SoTinChi", "ChenhLech",
        "MaPC", "MaLich", "MaNK", "Thu"
    ];

    public static bool LaCotSo(string? prop) =>
        !string.IsNullOrEmpty(prop) && TienToSo.Any(p => prop.StartsWith(p, StringComparison.Ordinal));

    public static void ApDungSapXepVaCanLeBang(DataGridView bang)
    {
        foreach (DataGridViewColumn col in bang.Columns)
        {
            if (LaCotSo(col.DataPropertyName))
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (!string.IsNullOrEmpty(col.DataPropertyName))
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
        }

        if (_bangDaGan.TryGetValue(bang, out _)) return;
        var st = new TrangThaiSapXep();
        _bangDaGan.Add(bang, st);
        bang.ColumnHeaderMouseClick += (_, e) => SapXepKhiBamTieuDe(bang, st, e.ColumnIndex);
    }

    private static void SapXepKhiBamTieuDe(DataGridView bang, TrangThaiSapXep st, int colIndex)
    {
        if (colIndex < 0 || colIndex >= bang.Columns.Count) return;
        var col = bang.Columns[colIndex];
        string? propName = col.DataPropertyName;
        if (string.IsNullOrEmpty(propName) || bang.DataSource is not IList ds || ds.Count < 2) return;

        var items = ds.Cast<object>().Where(x => x != null).ToList();
        if (items.Count < 2) return;
        Type elemType = items[0].GetType();
        PropertyInfo? prop = elemType.GetProperty(propName, BindingFlags.Public | BindingFlags.Instance);
        if (prop == null) return;

        st.Tang = st.Cot == propName ? !st.Tang : true;
        st.Cot = propName;

        IOrderedEnumerable<object> sorted = st.Tang
            ? items.OrderBy(x => prop.GetValue(x), Comparer<object?>.Create(SoSanh))
            : items.OrderByDescending(x => prop.GetValue(x), Comparer<object?>.Create(SoSanh));

        var typed = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elemType))!;
        foreach (var item in sorted) typed.Add(item);
        bang.DataSource = typed;

        foreach (DataGridViewColumn c in bang.Columns)
            c.HeaderCell.SortGlyphDirection = SortOrder.None;
        col.HeaderCell.SortGlyphDirection = st.Tang ? SortOrder.Ascending : SortOrder.Descending;
    }

    private static int SoSanh(object? a, object? b)
    {
        if (ReferenceEquals(a, b)) return 0;
        if (a == null) return -1;
        if (b == null) return 1;
        if (a is string sa && b is string sb) return string.Compare(sa, sb, StringComparison.CurrentCultureIgnoreCase);
        if (a is IComparable ca) return ca.CompareTo(b);
        return string.Compare(a.ToString(), b.ToString(), StringComparison.CurrentCultureIgnoreCase);
    }

    public static bool XuLyPhimTat(Control? manHinh, Keys keyData)
    {
        if (manHinh == null) return false;
        if (keyData == (Keys.Control | Keys.F) && Tim<TextBox>(manHinh, "txtTim") is { Visible: true, Enabled: true } txt)
        {
            txt.Focus();
            txt.SelectAll();
            return true;
        }
        if (keyData == (Keys.Control | Keys.S) && TimNutHoatDong(manHinh, "btnLuu") is { } luu)
        {
            luu.PerformClick();
            return true;
        }
        if (keyData == Keys.Escape && (TimNutHoatDong(manHinh, "btnHuy") ?? TimNutHoatDong(manHinh, "btnHuySua")) is { } huy)
        {
            huy.PerformClick();
            return true;
        }
        if (keyData == Keys.F5 && (TimNutHoatDong(manHinh, "btnMoi") ?? TimNutHoatDong(manHinh, "tai")) is { } moi)
        {
            moi.PerformClick();
            return true;
        }
        return false;
    }

    public static bool XacNhanChuyenManHinh(IWin32Window owner, Control? manHinhHienTai)
    {
        if (manHinhHienTai == null) return true;
        var luu = TimNutHoatDong(manHinhHienTai, "btnLuu");
        if (luu == null) return true;
        if (MessageBox.Show(owner, "Bạn đang nhập hoặc chỉnh sửa dữ liệu chưa lưu. Hủy thay đổi và chuyển màn hình?",
            "Chưa lưu thay đổi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return false;
        (TimNutHoatDong(manHinhHienTai, "btnHuy") ?? TimNutHoatDong(manHinhHienTai, "btnHuySua"))?.PerformClick();
        return true;
    }

    public static void GanErrorProviderVaTrangThai(Control manHinh, Action<string> baoTrangThai)
    {
        if (_loiDaGan.TryGetValue(manHinh, out _)) return;
        var ep = new ErrorProvider { ContainerControl = manHinh as ContainerControl, BlinkStyle = ErrorBlinkStyle.NeverBlink };
        _loiDaGan.Add(manHinh, ep);
        manHinh.Disposed += (_, _) => ep.Dispose();

        var nhapControls = LietKeControl(manHinh).Where(c => c is TextBox or NumericUpDown or ComboBox or DateTimePicker).ToList();
        foreach (var c in nhapControls)
        {
            c.TextChanged += (_, _) => ep.SetError(c, "");
            if (c is NumericUpDown nud) nud.ValueChanged += (_, _) => ep.SetError(c, "");
        }

        var lbl = Tim<Label>(manHinh, "lblBao") ?? Tim<Label>(manHinh, "lblLoi");
        if (lbl == null) return;
        lbl.TextChanged += (_, _) =>
        {
            foreach (var c in nhapControls) ep.SetError(c, "");
            string msg = lbl.Text.Trim();
            if (msg.Length == 0) return;

            bool laLoi = msg.Contains("lỗi", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("không hợp lệ", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("không thể", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("phải ", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("chọn ", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("nhập ", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("trùng", StringComparison.OrdinalIgnoreCase)
                || msg.Contains("vượt", StringComparison.OrdinalIgnoreCase);

            if (laLoi)
            {
                var target = TimControlTheoThongDiep(nhapControls, msg);
                if (target != null) ep.SetError(target, msg);
                baoTrangThai(msg.Contains("Lỗi") ? Cat(msg) : "Lỗi · " + Cat(msg));
                AntdMilitaryDesignSystem.HienToastNeuHopLe(manHinh, msg, laLoi: true);
            }
            else
            {
                baoTrangThai("SQL Server · " + Cat(msg));
                AntdMilitaryDesignSystem.HienToastNeuHopLe(manHinh, msg, laLoi: false);
            }
        };
    }

    private static Control? TimControlTheoThongDiep(List<Control> controls, string msg)
    {
        string lower = msg.ToLowerInvariant();
        string[] uuTien = lower.Contains("email") ? ["email"]
            : lower.Contains("điện thoại") || lower.Contains("sđt") ? ["sdt", "dienthoai"]
            : lower.Contains("ngày sinh") ? ["ngaysinh"]
            : lower.Contains("mật khẩu") ? ["matkhau", "xacnhan"]
            : lower.Contains("sĩ số") ? ["siso"]
            : lower.Contains("sức chứa") ? ["succhua"]
            : lower.Contains("tên đăng nhập") ? ["tendangnhap"]
            : lower.Contains("tiết") ? ["sotiet", "tiet"]
            : lower.Contains("tên ") ? ["ten"]
            : lower.Contains("mã ") ? ["ma"]
            : [];

        foreach (string key in uuTien)
        {
            var found = controls.FirstOrDefault(c => c.Enabled && c.Visible && c.Name.Contains(key, StringComparison.OrdinalIgnoreCase));
            if (found != null) return found;
        }
        return null;
    }

    private static string Cat(string s) => s.Length <= 72 ? s : s[..69] + "...";
    private static Button? TimNutHoatDong(Control root, string name) =>
        Tim<Button>(root, name) is { Visible: true, Enabled: true } b ? b : null;

    private static T? Tim<T>(Control root, string name) where T : Control =>
        root.Controls.Find(name, true).FirstOrDefault() as T;

    private static IEnumerable<Control> LietKeControl(Control root)
    {
        foreach (Control c in root.Controls)
        {
            yield return c;
            foreach (var child in LietKeControl(c)) yield return child;
        }
    }
}
