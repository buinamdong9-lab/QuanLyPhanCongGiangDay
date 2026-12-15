namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmPhanTichAi
{
    private TableLayoutPanel _khung = null!;
    private Panel _pnlVien = null!;
    private RichTextBox _rtbNoiDung = null!;
    private FlowLayoutPanel _pnlNut = null!;
    private Button _btnPhanTichLai = null!;
    private Button _btnDung = null!;
    private Button _btnSaoChep = null!;
    private Button _btnDong = null!;

    private void InitializeComponent()
    {
        _khung = new TableLayoutPanel();
        _pnlVien = new Panel();
        _rtbNoiDung = new RichTextBox();
        _pnlNut = new FlowLayoutPanel();
        _btnDong = new Button();
        _btnSaoChep = new Button();
        _btnDung = new Button();
        _btnPhanTichLai = new Button();

        _khung.SuspendLayout();
        _pnlVien.SuspendLayout();
        _pnlNut.SuspendLayout();
        SuspendLayout();

        // _khung
        _khung.Name = "_khung";
        _khung.Dock = DockStyle.Fill;
        _khung.ColumnCount = 1;
        _khung.RowCount = 2;
        _khung.Padding = new Padding(14);
        _khung.BackColor = Color.FromArgb(243, 245, 239);
        _khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _khung.Controls.Add(_pnlVien, 0, 0);
        _khung.Controls.Add(_pnlNut, 0, 1);

        // _pnlVien
        _pnlVien.Name = "_pnlVien";
        _pnlVien.Dock = DockStyle.Fill;
        _pnlVien.BackColor = Color.White;
        _pnlVien.BorderStyle = BorderStyle.FixedSingle;
        _pnlVien.Padding = new Padding(12);
        _pnlVien.Margin = new Padding(0, 0, 0, 10);
        _pnlVien.Controls.Add(_rtbNoiDung);

        // _rtbNoiDung
        _rtbNoiDung.Name = "_rtbNoiDung";
        _rtbNoiDung.Dock = DockStyle.Fill;
        _rtbNoiDung.BorderStyle = BorderStyle.None;
        _rtbNoiDung.BackColor = Color.White;
        _rtbNoiDung.ForeColor = Color.FromArgb(30, 38, 29);
        _rtbNoiDung.Font = new Font("Segoe UI", 10F);
        _rtbNoiDung.ReadOnly = true;
        _rtbNoiDung.DetectUrls = false;
        _rtbNoiDung.ScrollBars = RichTextBoxScrollBars.Vertical;

        // _pnlNut
        _pnlNut.Name = "_pnlNut";
        _pnlNut.Dock = DockStyle.Fill;
        _pnlNut.FlowDirection = FlowDirection.RightToLeft;
        _pnlNut.AutoSize = true;
        _pnlNut.Margin = new Padding(0);
        _pnlNut.Controls.Add(_btnDong);
        _pnlNut.Controls.Add(_btnSaoChep);
        _pnlNut.Controls.Add(_btnDung);
        _pnlNut.Controls.Add(_btnPhanTichLai);

        // _btnDong
        _btnDong.Name = "_btnDong";
        _btnDong.Text = "Đóng";
        _btnDong.Width = 88;
        _btnDong.Height = 34;
        _btnDong.Margin = new Padding(8, 0, 0, 0);
        _btnDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        // _btnSaoChep
        _btnSaoChep.Name = "_btnSaoChep";
        _btnSaoChep.Text = "Sao chép";
        _btnSaoChep.Width = 96;
        _btnSaoChep.Height = 34;
        _btnSaoChep.Margin = new Padding(8, 0, 0, 0);
        _btnSaoChep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnSaoChep.Enabled = false;

        // _btnDung
        _btnDung.Name = "_btnDung";
        _btnDung.Text = "Dừng";
        _btnDung.Width = 80;
        _btnDung.Height = 34;
        _btnDung.Margin = new Padding(8, 0, 0, 0);
        _btnDung.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnDung.Enabled = false;

        // _btnPhanTichLai
        _btnPhanTichLai.Name = "_btnPhanTichLai";
        _btnPhanTichLai.Text = "Phân tích lại";
        _btnPhanTichLai.Width = 118;
        _btnPhanTichLai.Height = 34;
        _btnPhanTichLai.Margin = new Padding(8, 0, 0, 0);
        _btnPhanTichLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        // FrmPhanTichAi
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 245, 239);
        Controls.Add(_khung);
        Font = new Font("Segoe UI", 10F);
        MinimizeBox = false;
        MinimumSize = new Size(560, 400);
        Name = "FrmPhanTichAi";
        Size = new Size(720, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Phân tích AI";

        _khung.ResumeLayout(false);
        _khung.PerformLayout();
        _pnlVien.ResumeLayout(false);
        _pnlNut.ResumeLayout(false);
        _pnlNut.PerformLayout();
        ResumeLayout(false);
    }
}
