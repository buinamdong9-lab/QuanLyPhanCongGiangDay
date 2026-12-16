using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcTroLyAi : UserControl
{
    private readonly IAiFrontendAdapter _adapter;
    private readonly List<AiTinNhanUi> _lichSu = [];
    private Phien? _phien;
    private CancellationTokenSource? _huy;
    private bool _dangXuLy;

    public UcTroLyAi() : this(AiMockFrontendAdapter.MacDinh) { }

    internal UcTroLyAi(IAiFrontendAdapter adapter)
    {
        _adapter = adapter;
        InitializeComponent();
        cboPhamVi.SelectedIndex = 0;
        ApDungGiaoDien();
        GanSuKien();
    }

    internal void Mo(Phien phien)
    {
        bool doiPhien = _phien?.MaND != phien.MaND;
        _phien = phien;
        NapBaGoiY(phien);
        if (doiPhien) LamMoiHoiThoai();
    }

    private void ApDungGiaoDien()
    {
        MilitaryTheme.GanTrangThaiNut(btnLamMoi, MilitaryTheme.Secondary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnSaoChep, MilitaryTheme.Olive, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnGui, MilitaryTheme.Primary, Color.White);
        MilitaryTheme.GanTrangThaiNut(btnDung, MilitaryTheme.Danger, Color.White);
        foreach (var btn in new[] { btnGoiY1, btnGoiY2, btnGoiY3 })
            btn.Cursor = Cursors.Hand;
    }

    private void GanSuKien()
    {
        btnGoiY1.Click += async (_, _) => await GuiCauHoiAsync(GhepPhamVi(btnGoiY1.Text));
        btnGoiY2.Click += async (_, _) => await GuiCauHoiAsync(GhepPhamVi(btnGoiY2.Text));
        btnGoiY3.Click += async (_, _) => await GuiCauHoiAsync(GhepPhamVi(btnGoiY3.Text));
        btnLamMoi.Click += (_, _) => LamMoiHoiThoai();
        btnSaoChep.Click += (_, _) => SaoChepTraLoiGanNhat();
        btnGui.Click += async (_, _) => await GuiCauHoiAsync(GhepPhamVi(txtCauHoi.Text));
        btnDung.Click += (_, _) => _huy?.Cancel();
        txtCauHoi.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await GuiCauHoiAsync(GhepPhamVi(txtCauHoi.Text));
            }
        };
    }

    private string GhepPhamVi(string? cauHoi)
    {
        string noiDung = (cauHoi ?? "").Trim();
        if (string.IsNullOrEmpty(noiDung)) return "";
        string phamVi = cboPhamVi.SelectedItem?.ToString() ?? "Tuần này";
        return noiDung.Contains(phamVi, StringComparison.OrdinalIgnoreCase)
            ? noiDung
            : $"{noiDung} ({phamVi})";
    }

    private void NapBaGoiY(Phien phien)
    {
        var goiY = _adapter.LayBaGoiY(phien);
        Button[] nut = [btnGoiY1, btnGoiY2, btnGoiY3];
        for (int i = 0; i < nut.Length; i++)
        {
            bool co = i < goiY.Count && !string.IsNullOrWhiteSpace(goiY[i]);
            nut[i].Visible = co;
            if (co) nut[i].Text = goiY[i];
        }
    }

    private void LamMoiHoiThoai()
    {
        _huy?.Cancel();
        _lichSu.Clear();
        rtbHoiThoai.Clear();
        txtCauHoi.Clear();
        btnSaoChep.Enabled = false;
    }

    private void SaoChepTraLoiGanNhat()
    {
        for (int i = _lichSu.Count - 1; i >= 0; i--)
        {
            if (_lichSu[i].VaiTro == "AI")
            {
                Clipboard.SetText(_lichSu[i].NoiDung);
                return;
            }
        }
    }

    private async Task GuiCauHoiAsync(string? cauHoi)
    {
        if (_phien == null || _dangXuLy) return;
        string noiDung = (cauHoi ?? "").Trim();
        if (string.IsNullOrEmpty(noiDung)) return;

        txtCauHoi.Clear();
        ThemTinNhan("Bạn", noiDung, MilitaryTheme.Primary);

        _huy?.Cancel();
        _huy?.Dispose();
        var cts = new CancellationTokenSource();
        _huy = cts;
        DatTrangThaiXuLy(true);

        try
        {
            var ketQua = await _adapter.HoiTroLyAsync(_phien, _lichSu, noiDung, cts.Token);
            if (IsDisposed || cts.IsCancellationRequested) return;
            ThemTinNhan("AI", ketQua.NoiDung, MilitaryTheme.Secondary);
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed)
                ThemTinNhan("Hệ thống", "Đã dừng xử lý yêu cầu.", MilitaryTheme.MutedText);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                ThemTinNhan("Hệ thống", ex.Message, MilitaryTheme.Danger);
        }
        finally
        {
            if (!IsDisposed) DatTrangThaiXuLy(false);
        }
    }

    private void DatTrangThaiXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        btnGui.Enabled = !dangXuLy;
        btnDung.Enabled = dangXuLy;
        cboPhamVi.Enabled = !dangXuLy;
        btnGoiY1.Enabled = btnGoiY2.Enabled = btnGoiY3.Enabled = !dangXuLy;
        txtCauHoi.ReadOnly = dangXuLy;
        btnSaoChep.Enabled = _lichSu.Exists(x => x.VaiTro == "AI");
    }

    private void ThemTinNhan(string vaiTro, string noiDung, Color mauTieuDe)
    {
        var moc = DateTime.Now;
        if (vaiTro is "Bạn" or "AI")
            _lichSu.Add(new AiTinNhanUi(vaiTro, noiDung, moc));

        if (rtbHoiThoai.TextLength > 0)
            rtbHoiThoai.AppendText("\r\n\r\n");

        rtbHoiThoai.SelectionStart = rtbHoiThoai.TextLength;
        rtbHoiThoai.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        rtbHoiThoai.SelectionColor = mauTieuDe;
        rtbHoiThoai.AppendText($"{(vaiTro == "AI" ? "Trợ lý AI" : vaiTro)} · {moc:HH:mm}\r\n");

        rtbHoiThoai.SelectionStart = rtbHoiThoai.TextLength;
        rtbHoiThoai.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        rtbHoiThoai.SelectionColor = Color.FromArgb(30, 38, 29);
        rtbHoiThoai.AppendText(noiDung);

        rtbHoiThoai.SelectionStart = rtbHoiThoai.TextLength;
        rtbHoiThoai.ScrollToCaret();
        btnSaoChep.Enabled = _lichSu.Exists(x => x.VaiTro == "AI");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _huy?.Cancel();
            _huy?.Dispose();
        }
        base.Dispose(disposing);
    }
}
