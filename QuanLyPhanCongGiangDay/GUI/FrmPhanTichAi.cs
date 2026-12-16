using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

internal sealed partial class FrmPhanTichAi : Form
{
    private readonly Phien _phien;
    private readonly AiYeuCauPhanTichUi _yeuCau;
    private readonly IAiFrontendAdapter _adapter;
    private CancellationTokenSource? _huy;

    public FrmPhanTichAi() : this(new Phien("","",""),new AiYeuCauPhanTichUi("","")) { }

    internal FrmPhanTichAi(Phien phien, AiYeuCauPhanTichUi yeuCau, IAiFrontendAdapter? adapter = null)
    {
        _phien = phien;
        _yeuCau = yeuCau;
        _adapter = adapter ?? AiMockFrontendAdapter.MacDinh;

        InitializeComponent();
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