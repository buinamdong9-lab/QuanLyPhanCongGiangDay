using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal sealed class FrmPhanTichAi : Form
{
    private readonly Phien _phien;
    private readonly AiYeuCauPhanTichUi _yeuCau;
    private readonly IAiFrontendAdapter _adapter;
    private readonly RichTextBox _rtbNoiDung;
    private readonly Button _btnPhanTichLai;
    private readonly Button _btnDung;
    private readonly Button _btnSaoChep;
    private readonly Button _btnDong;
    private CancellationTokenSource? _huy;

    internal FrmPhanTichAi(Phien phien, AiYeuCauPhanTichUi yeuCau, IAiFrontendAdapter? adapter = null)
    {
        _phien = phien;
        _yeuCau = yeuCau;
        _adapter = adapter ?? AiMockFrontendAdapter.MacDinh;

        Text = "Phân tích AI";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        Size = new Size(720, 520);
        MinimumSize = new Size(560, 400);
        BackColor = MilitaryTheme.Nen;
        Font = new Font("Segoe UI", 10F);

        var khung = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(14),
            BackColor = MilitaryTheme.Nen
        };
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var pnlVien = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 10)
        };

        _rtbNoiDung = new RichTextBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 38, 29),
            Font = new Font("Segoe UI", 10F),
            ReadOnly = true,
            DetectUrls = false,
            ScrollBars = RichTextBoxScrollBars.Vertical
        };
        pnlVien.Controls.Add(_rtbNoiDung);

        var pnlNut = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            Margin = new Padding(0)
        };

        _btnDong = TaoNut("Đóng", MilitaryTheme.Secondary, 88);
        _btnSaoChep = TaoNut("Sao chép", MilitaryTheme.Olive, 96);
        _btnDung = TaoNut("Dừng", MilitaryTheme.Danger, 80);
        _btnPhanTichLai = TaoNut("Phân tích lại", MilitaryTheme.Primary, 118);

        _btnSaoChep.Enabled = false;
        _btnDung.Enabled = false;

        pnlNut.Controls.Add(_btnDong);
        pnlNut.Controls.Add(_btnSaoChep);
        pnlNut.Controls.Add(_btnDung);
        pnlNut.Controls.Add(_btnPhanTichLai);

        khung.Controls.Add(pnlVien, 0, 0);
        khung.Controls.Add(pnlNut, 0, 1);
        Controls.Add(khung);

        _btnPhanTichLai.Click += async (_, _) => await ChayPhanTichAsync();
        _btnDung.Click += (_, _) => _huy?.Cancel();
        _btnSaoChep.Click += (_, _) =>
        {
            if (!string.IsNullOrWhiteSpace(_rtbNoiDung.Text))
                Clipboard.SetText(_rtbNoiDung.Text);
        };
        _btnDong.Click += (_, _) => Close();
        Shown += async (_, _) => await ChayPhanTichAsync();
    }

    private static Button TaoNut(string text, Color mauNen, int rong)
    {
        var btn = new Button
        {
            Text = text,
            Width = rong,
            Height = 34,
            Margin = new Padding(8, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        MilitaryTheme.GanTrangThaiNut(btn, mauNen, Color.White);
        return btn;
    }

    private async Task ChayPhanTichAsync()
    {
        _huy?.Cancel();
        _huy?.Dispose();
        var cts = new CancellationTokenSource();
        _huy = cts;

        _btnPhanTichLai.Enabled = false;
        _btnDung.Enabled = true;
        _btnSaoChep.Enabled = false;
        _rtbNoiDung.Text = "Đang phân tích dữ liệu...";

        try
        {
            var ketQua = await _adapter.PhanTichDuLieuAsync(_phien, _yeuCau, cts.Token);
            if (IsDisposed || cts.IsCancellationRequested) return;
            _rtbNoiDung.Text = ketQua.NoiDung;
            _btnSaoChep.Enabled = !string.IsNullOrWhiteSpace(ketQua.NoiDung);
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) _rtbNoiDung.Text = "Đã dừng phân tích.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed) _rtbNoiDung.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
            {
                _btnPhanTichLai.Enabled = true;
                _btnDung.Enabled = false;
            }
        }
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
