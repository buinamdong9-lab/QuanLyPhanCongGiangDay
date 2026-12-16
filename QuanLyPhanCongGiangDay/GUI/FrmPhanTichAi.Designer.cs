namespace QuanLyPhanCongGiangDay.GUI;
partial class FrmPhanTichAi
{
    private TableLayoutPanel khung = null!;
    private Panel pnlVien = null!;
    private FlowLayoutPanel pnlNut = null!;
    private RichTextBox _rtbNoiDung = null!;
    private Button _btnPhanTichLai = null!;
    private Button _btnDung = null!;
    private Button _btnSaoChep = null!;
    private Button _btnDong = null!;
    private void InitializeComponent()
    {
        khung = new TableLayoutPanel();
        pnlVien = new Panel();
        _rtbNoiDung = new RichTextBox();
        pnlNut = new FlowLayoutPanel();
        _btnDong = new Button();
        _btnSaoChep = new Button();
        _btnDung = new Button();
        _btnPhanTichLai = new Button();
        pnlVien.SuspendLayout();
        pnlNut.SuspendLayout();
        khung.SuspendLayout();
        SuspendLayout();
        Text = "Phân tích AI";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        Size = new Size(720, 520);
        MinimumSize = new Size(560, 400);
        BackColor = Color.FromArgb(244,247,243);
        Font = new Font("Segoe UI", 10F);

        khung.Name = "khung";
        khung.Dock = DockStyle.Fill;
        khung.ColumnCount = 1;
        khung.RowCount = 2;
        khung.Padding = new Padding(14);
        khung.BackColor = Color.FromArgb(244,247,243);
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        pnlVien.Name = "pnlVien";
        pnlVien.Dock = DockStyle.Fill;
        pnlVien.BackColor = Color.White;
        pnlVien.BorderStyle = BorderStyle.FixedSingle;
        pnlVien.Padding = new Padding(12);
        pnlVien.Margin = new Padding(0, 0, 0, 10);

        _rtbNoiDung.Name = "_rtbNoiDung";
        _rtbNoiDung.Dock = DockStyle.Fill;
        _rtbNoiDung.BorderStyle = BorderStyle.None;
        _rtbNoiDung.BackColor = Color.White;
        _rtbNoiDung.ForeColor = Color.FromArgb(30, 38, 29);
        _rtbNoiDung.Font = new Font("Segoe UI", 10F);
        _rtbNoiDung.ReadOnly = true;
        _rtbNoiDung.DetectUrls = false;
        _rtbNoiDung.ScrollBars = RichTextBoxScrollBars.Vertical;
        pnlVien.Controls.Add(_rtbNoiDung);

        pnlNut.Name = "pnlNut";
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.AutoSize = true;
        pnlNut.Margin = new Padding(0);


        _btnDong.Name = "_btnDong";
        _btnDong.Text = "Đóng";
        _btnDong.BackColor = Color.FromArgb(48,70,55);
        _btnDong.ForeColor = Color.White;
        _btnDong.FlatStyle = FlatStyle.Flat;
        _btnDong.Size = new Size(88, 36);

        _btnSaoChep.Name = "_btnSaoChep";
        _btnSaoChep.Text = "Sao chép";
        _btnSaoChep.BackColor = Color.FromArgb(63,92,59);
        _btnSaoChep.ForeColor = Color.White;
        _btnSaoChep.FlatStyle = FlatStyle.Flat;
        _btnSaoChep.Size = new Size(96, 36);

        _btnDung.Name = "_btnDung";
        _btnDung.Text = "Dừng";
        _btnDung.BackColor = Color.FromArgb(150,45,40);
        _btnDung.ForeColor = Color.White;
        _btnDung.FlatStyle = FlatStyle.Flat;
        _btnDung.Size = new Size(80, 36);

        _btnPhanTichLai.Name = "_btnPhanTichLai";
        _btnPhanTichLai.Text = "Phân tích lại";
        _btnPhanTichLai.BackColor = Color.FromArgb(30,75,53);
        _btnPhanTichLai.ForeColor = Color.White;
        _btnPhanTichLai.FlatStyle = FlatStyle.Flat;
        _btnPhanTichLai.Size = new Size(118, 36);

        _btnSaoChep.Enabled = false;
        _btnDung.Enabled = false;

        pnlNut.Controls.Add(_btnDong);
        pnlNut.Controls.Add(_btnSaoChep);
        pnlNut.Controls.Add(_btnDung);
        pnlNut.Controls.Add(_btnPhanTichLai);

        khung.Controls.Add(pnlVien, 0, 0);
        khung.Controls.Add(pnlNut, 0, 1);
        Controls.Add(khung);

        pnlVien.ResumeLayout(false);
        pnlNut.ResumeLayout(false);
        khung.ResumeLayout(false);
        ResumeLayout(false);
    }
}
