namespace QuanLyPhanCongGiangDay.GUI;

partial class UcTroLyAi
{
    private TableLayoutPanel khung = null!;
    private Panel pnlThanhTrenVien = null!;
    private FlowLayoutPanel pnlThaoTac = null!;
    private Label lblTroLy = null!;
    private ComboBox cboPhamVi = null!;
    private Button btnGoiY1 = null!;
    private Button btnGoiY2 = null!;
    private Button btnGoiY3 = null!;
    private Button btnLamMoi = null!;
    private Button btnSaoChep = null!;
    private Panel pnlHoiThoaiVien = null!;
    private RichTextBox rtbHoiThoai = null!;
    private TableLayoutPanel pnlNhap = null!;
    private TextBox txtCauHoi = null!;
    private Button btnGui = null!;
    private Button btnDung = null!;

    private void InitializeComponent()
    {
        khung = new TableLayoutPanel();
        pnlThanhTrenVien = new Panel();
        pnlThaoTac = new FlowLayoutPanel();
        lblTroLy = new Label();
        cboPhamVi = new ComboBox();
        btnGoiY1 = new Button();
        btnGoiY2 = new Button();
        btnGoiY3 = new Button();
        btnLamMoi = new Button();
        btnSaoChep = new Button();
        pnlHoiThoaiVien = new Panel();
        rtbHoiThoai = new RichTextBox();
        pnlNhap = new TableLayoutPanel();
        txtCauHoi = new TextBox();
        btnGui = new Button();
        btnDung = new Button();

        khung.SuspendLayout();
        pnlThanhTrenVien.SuspendLayout();
        pnlThaoTac.SuspendLayout();
        pnlHoiThoaiVien.SuspendLayout();
        pnlNhap.SuspendLayout();
        SuspendLayout();

        // khung
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(pnlThanhTrenVien, 0, 0);
        khung.Controls.Add(pnlHoiThoaiVien, 0, 1);
        khung.Controls.Add(pnlNhap, 0, 2);
        khung.Dock = DockStyle.Fill;
        khung.Name = "khung";
        khung.Padding = new Padding(16, 14, 16, 12);
        khung.RowCount = 3;
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // pnlThanhTrenVien
        pnlThanhTrenVien.AutoSize = true;
        pnlThanhTrenVien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlThanhTrenVien.BackColor = Color.White;
        pnlThanhTrenVien.BorderStyle = BorderStyle.FixedSingle;
        pnlThanhTrenVien.Controls.Add(pnlThaoTac);
        pnlThanhTrenVien.Dock = DockStyle.Fill;
        pnlThanhTrenVien.Margin = new Padding(0, 0, 0, 10);
        pnlThanhTrenVien.Name = "pnlThanhTrenVien";
        pnlThanhTrenVien.Padding = new Padding(10, 8, 10, 8);

        // pnlThaoTac
        pnlThaoTac.AutoSize = true;
        pnlThaoTac.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlThaoTac.Controls.Add(cboPhamVi);
        pnlThaoTac.Controls.Add(btnGoiY1);
        pnlThaoTac.Controls.Add(btnGoiY2);
        pnlThaoTac.Controls.Add(btnGoiY3);
        pnlThaoTac.Controls.Add(btnLamMoi);
        pnlThaoTac.Controls.Add(btnSaoChep);
        pnlThaoTac.Dock = DockStyle.Fill;
        pnlThaoTac.Margin = new Padding(0);
        pnlThaoTac.Name = "pnlThaoTac";
        pnlThaoTac.WrapContents = true;

        // cboPhamVi
        cboPhamVi.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhamVi.Font = new Font("Segoe UI", 9.5F);
        cboPhamVi.Items.AddRange(["Tuần này", "Tuần tới", "Cả học kỳ"]);
        cboPhamVi.Margin = new Padding(0, 3, 10, 2);
        cboPhamVi.Name = "cboPhamVi";
        cboPhamVi.Width = 122;

        btnGoiY1.AutoSize = true;
        btnGoiY1.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY1.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnGoiY1.FlatAppearance.BorderSize = 1;
        btnGoiY1.FlatStyle = FlatStyle.Flat;
        btnGoiY1.Font = new Font("Segoe UI", 9F);
        btnGoiY1.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY1.Height = 32;
        btnGoiY1.Margin = new Padding(0, 2, 8, 2);
        btnGoiY1.Name = "btnGoiY1";
        btnGoiY1.Padding = new Padding(10, 0, 10, 0);
        btnGoiY1.Text = "Lịch giảng dạy của tôi";
        btnGoiY1.UseVisualStyleBackColor = false;
        btnGoiY2.AutoSize = true;
        btnGoiY2.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY2.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnGoiY2.FlatAppearance.BorderSize = 1;
        btnGoiY2.FlatStyle = FlatStyle.Flat;
        btnGoiY2.Font = new Font("Segoe UI", 9F);
        btnGoiY2.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY2.Height = 32;
        btnGoiY2.Margin = new Padding(0, 2, 8, 2);
        btnGoiY2.Name = "btnGoiY2";
        btnGoiY2.Padding = new Padding(10, 0, 10, 0);
        btnGoiY2.Text = "Khối lượng & định mức giờ giảng";
        btnGoiY2.UseVisualStyleBackColor = false;
        btnGoiY3.AutoSize = true;
        btnGoiY3.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY3.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnGoiY3.FlatAppearance.BorderSize = 1;
        btnGoiY3.FlatStyle = FlatStyle.Flat;
        btnGoiY3.Font = new Font("Segoe UI", 9F);
        btnGoiY3.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY3.Height = 32;
        btnGoiY3.Margin = new Padding(0, 2, 8, 2);
        btnGoiY3.Name = "btnGoiY3";
        btnGoiY3.Padding = new Padding(10, 0, 10, 0);
        btnGoiY3.Text = "Tra cứu phòng học trống";
        btnGoiY3.UseVisualStyleBackColor = false;

        // btnLamMoi
        btnLamMoi.AutoSize = true;
        btnLamMoi.BackColor = Color.FromArgb(53, 78, 50);
        btnLamMoi.FlatAppearance.BorderSize = 0;
        btnLamMoi.FlatStyle = FlatStyle.Flat;
        btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLamMoi.ForeColor = Color.White;
        btnLamMoi.Height = 32;
        btnLamMoi.Margin = new Padding(6, 2, 6, 2);
        btnLamMoi.MinimumSize = new Size(92, 32);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Padding = new Padding(10, 0, 10, 0);
        btnLamMoi.Text = "Làm mới";
        btnLamMoi.UseVisualStyleBackColor = false;

        // btnSaoChep
        btnSaoChep.AutoSize = true;
        btnSaoChep.BackColor = Color.FromArgb(89, 107, 59);
        btnSaoChep.FlatAppearance.BorderSize = 0;
        btnSaoChep.FlatStyle = FlatStyle.Flat;
        btnSaoChep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSaoChep.ForeColor = Color.White;
        btnSaoChep.Height = 32;
        btnSaoChep.Margin = new Padding(0, 2, 0, 2);
        btnSaoChep.MinimumSize = new Size(96, 32);
        btnSaoChep.Name = "btnSaoChep";
        btnSaoChep.Padding = new Padding(10, 0, 10, 0);
        btnSaoChep.Text = "Sao chép";
        btnSaoChep.UseVisualStyleBackColor = false;

        // pnlHoiThoaiVien
        pnlHoiThoaiVien.BackColor = Color.White;
        pnlHoiThoaiVien.BorderStyle = BorderStyle.FixedSingle;
        pnlHoiThoaiVien.Controls.Add(rtbHoiThoai);
        pnlHoiThoaiVien.Dock = DockStyle.Fill;
        pnlHoiThoaiVien.Margin = new Padding(0, 0, 0, 10);
        pnlHoiThoaiVien.Name = "pnlHoiThoaiVien";
        pnlHoiThoaiVien.Padding = new Padding(12);

        // rtbHoiThoai
        rtbHoiThoai.BackColor = Color.White;
        rtbHoiThoai.BorderStyle = BorderStyle.None;
        rtbHoiThoai.DetectUrls = false;
        rtbHoiThoai.Dock = DockStyle.Fill;
        rtbHoiThoai.Font = new Font("Segoe UI", 10F);
        rtbHoiThoai.ForeColor = Color.FromArgb(30, 38, 29);
        rtbHoiThoai.Name = "rtbHoiThoai";
        rtbHoiThoai.ReadOnly = true;
        rtbHoiThoai.ScrollBars = RichTextBoxScrollBars.Vertical;

        // pnlNhap
        pnlNhap.ColumnCount = 3;
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlNhap.Controls.Add(txtCauHoi, 0, 0);
        pnlNhap.Controls.Add(btnGui, 1, 0);
        pnlNhap.Controls.Add(btnDung, 2, 0);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Height = 64;
        pnlNhap.Margin = new Padding(0);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 1;
        pnlNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // txtCauHoi
        txtCauHoi.AcceptsReturn = true;
        txtCauHoi.BorderStyle = BorderStyle.FixedSingle;
        txtCauHoi.Dock = DockStyle.Fill;
        txtCauHoi.Font = new Font("Segoe UI", 10F);
        txtCauHoi.Margin = new Padding(0, 0, 8, 0);
        txtCauHoi.Multiline = true;
        txtCauHoi.Name = "txtCauHoi";
        txtCauHoi.PlaceholderText = "Hỏi về lịch dạy, phòng học trống hoặc định mức giờ giảng... (Enter để gửi, Shift+Enter xuống dòng)";
        txtCauHoi.ScrollBars = ScrollBars.Vertical;

        // btnGui
        btnGui.BackColor = Color.FromArgb(35, 61, 36);
        btnGui.Dock = DockStyle.Fill;
        btnGui.FlatAppearance.BorderSize = 0;
        btnGui.FlatStyle = FlatStyle.Flat;
        btnGui.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGui.ForeColor = Color.White;
        btnGui.Margin = new Padding(0, 0, 8, 0);
        btnGui.Name = "btnGui";
        btnGui.Size = new Size(92, 64);
        btnGui.Text = "Gửi";
        btnGui.UseVisualStyleBackColor = false;

        // btnDung
        btnDung.BackColor = Color.FromArgb(168, 50, 50);
        btnDung.Dock = DockStyle.Fill;
        btnDung.Enabled = false;
        btnDung.FlatAppearance.BorderSize = 0;
        btnDung.FlatStyle = FlatStyle.Flat;
        btnDung.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDung.ForeColor = Color.White;
        btnDung.Margin = new Padding(0);
        btnDung.Name = "btnDung";
        btnDung.Size = new Size(84, 64);
        btnDung.Text = "Dừng";
        btnDung.UseVisualStyleBackColor = false;

        // UcTroLyAi
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(243, 245, 239);
        lblTroLy.Name = "lblTroLy";
        lblTroLy.Text = "Trợ lý tra cứu";
        lblTroLy.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTroLy.Dock = DockStyle.Top;
        lblTroLy.Size = new Size(800,40);
        Controls.Add(khung);
        Controls.Add(lblTroLy);
        Font = new Font("Segoe UI", 10F);
        Name = "UcTroLyAi";
        Size = new Size(1060, 680);

        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlThanhTrenVien.ResumeLayout(false);
        pnlThanhTrenVien.PerformLayout();
        pnlThaoTac.ResumeLayout(false);
        pnlThaoTac.PerformLayout();
        pnlHoiThoaiVien.ResumeLayout(false);
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ResumeLayout(false);
    }

}
