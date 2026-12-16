#pragma warning disable CS8600
namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmDangNhap
{
    private TableLayoutPanel boCuc = null!;
    private TableLayoutPanel pnlHocVien = null!;
    private PictureBox picMta = null!;
    private Label lblBo = null!;
    private Label lblHocVien = null!;
    private Panel pnlVach = null!;
    private Label lblHeThong = null!;
    private TableLayoutPanel nhap = null!;
    private Label tieuDe = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Label lblMatKhau = null!;
    private TextBox txtMatKhau = null!;
    private CheckBox hienMatKhau = null!;
    private TableLayoutPanel pnlNut = null!;
    private Button btnDangNhap = null!;
    private Button btnThoat = null!;
    private Label lblTrangThai = null!;

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDangNhap));
        boCuc = new TableLayoutPanel();
        pnlHocVien = new TableLayoutPanel();
        picMta = new PictureBox();
        lblBo = new Label();
        lblHocVien = new Label();
        pnlVach = new Panel();
        lblHeThong = new Label();
        nhap = new TableLayoutPanel();
        tieuDe = new Label();
        lblTen = new Label();
        txtTen = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        hienMatKhau = new CheckBox();
        pnlNut = new TableLayoutPanel();
        btnDangNhap = new Button();
        btnThoat = new Button();
        lblTrangThai = new Label();
        boCuc.SuspendLayout();
        pnlHocVien.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picMta).BeginInit();
        nhap.SuspendLayout();
        pnlNut.SuspendLayout();
        SuspendLayout();

        // boCuc
        boCuc.ColumnCount = 2;
        boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        boCuc.Controls.Add(pnlHocVien, 0, 0);
        boCuc.Controls.Add(nhap, 1, 0);
        boCuc.Dock = DockStyle.Fill;
        boCuc.Margin = new Padding(0);
        boCuc.Name = "boCuc";
        boCuc.RowCount = 1;
        boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // pnlHocVien
        pnlHocVien.BackColor = Color.FromArgb(35, 61, 36);
        pnlHocVien.ColumnCount = 1;
        pnlHocVien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlHocVien.Controls.Add(picMta, 0, 1);
        pnlHocVien.Controls.Add(lblHocVien, 0, 2);
        pnlHocVien.Controls.Add(lblBo, 0, 3);
        pnlHocVien.Controls.Add(pnlVach, 0, 4);
        pnlHocVien.Controls.Add(lblHeThong, 0, 5);
        pnlHocVien.Dock = DockStyle.Fill;
        pnlHocVien.Margin = new Padding(0);
        pnlHocVien.Name = "pnlHocVien";
        pnlHocVien.Padding = new Padding(28, 24, 28, 24);
        pnlHocVien.RowCount = 7;
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHocVien.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

        // picMta
        picMta.Anchor = AnchorStyles.None;
        picMta.AccessibleName = "Logo Học viện Kỹ thuật Quân sự";
        picMta.Image = (Image)resources.GetObject("picMta.Image");
        picMta.Margin = new Padding(0, 0, 0, 18);
        picMta.MinimumSize = new Size(76, 76);
        picMta.Name = "picMta";
        picMta.Size = new Size(88, 88);
        picMta.SizeMode = PictureBoxSizeMode.Zoom;
        picMta.TabStop = false;

        // lblBo
        lblBo.Anchor = AnchorStyles.None;
        lblBo.AutoSize = true;
        lblBo.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        lblBo.ForeColor = Color.FromArgb(212, 181, 106);
        lblBo.Margin = new Padding(0, 0, 0, 16);
        lblBo.Name = "lblBo";
        lblBo.Text = "Viện Công nghệ thông tin\r\nvà Truyền thông";
        lblBo.TextAlign = ContentAlignment.MiddleCenter;

        // lblHocVien
        lblHocVien.Anchor = AnchorStyles.None;
        lblHocVien.AutoSize = true;
        lblHocVien.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblHocVien.ForeColor = Color.White;
        lblHocVien.Margin = new Padding(0, 0, 0, 8);
        lblHocVien.Name = "lblHocVien";
        lblHocVien.Text = "Học viện Kỹ thuật\r\nQuân sự";
        lblHocVien.TextAlign = ContentAlignment.MiddleCenter;

        // pnlVach
        pnlVach.Anchor = AnchorStyles.None;
        pnlVach.BackColor = Color.FromArgb(197, 163, 83);
        pnlVach.Margin = new Padding(0, 0, 0, 16);
        pnlVach.MinimumSize = new Size(72, 3);
        pnlVach.Name = "pnlVach";
        pnlVach.Size = new Size(72, 3);

        // lblHeThong
        lblHeThong.Anchor = AnchorStyles.None;
        lblHeThong.AutoSize = true;
        lblHeThong.Font = new Font("Segoe UI", 10.5F);
        lblHeThong.ForeColor = Color.FromArgb(228, 234, 224);
        lblHeThong.Margin = new Padding(0);
        lblHeThong.Name = "lblHeThong";
        lblHeThong.Text = "Hệ thống quản lý phân công giảng dạy";
        lblHeThong.TextAlign = ContentAlignment.MiddleCenter;

        // nhap
        nhap.BackColor = Color.FromArgb(243, 245, 239);
        nhap.ColumnCount = 1;
        nhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        nhap.Controls.Add(tieuDe, 0, 1);
        nhap.Controls.Add(lblTen, 0, 2);
        nhap.Controls.Add(txtTen, 0, 3);
        nhap.Controls.Add(lblMatKhau, 0, 4);
        nhap.Controls.Add(txtMatKhau, 0, 5);
        nhap.Controls.Add(hienMatKhau, 0, 6);
        nhap.Controls.Add(pnlNut, 0, 7);
        nhap.Controls.Add(lblTrangThai, 0, 8);
        nhap.Dock = DockStyle.Fill;
        nhap.Margin = new Padding(0);
        nhap.Name = "nhap";
        nhap.Padding = new Padding(44, 24, 44, 24);
        nhap.RowCount = 10;
        nhap.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        nhap.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

        // tieuDe
        tieuDe.Anchor = AnchorStyles.Left;
        tieuDe.AutoSize = true;
        tieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        tieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        tieuDe.Margin = new Padding(0, 0, 0, 20);
        tieuDe.Name = "tieuDe";
        tieuDe.Text = "Đăng nhập";

        // lblTen
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTen.ForeColor = Color.FromArgb(35, 61, 36);
        lblTen.Margin = new Padding(0, 0, 0, 5);
        lblTen.Name = "lblTen";
        lblTen.Text = "Tên đăng nhập";

        // txtTen
        txtTen.AccessibleName = "Tên đăng nhập";
        txtTen.Dock = DockStyle.Top;
        txtTen.Font = new Font("Segoe UI", 12F);
        txtTen.Margin = new Padding(0, 0, 0, 14);
        txtTen.MaxLength = 50;
        txtTen.Name = "txtTen";
        txtTen.PlaceholderText = "Nhập tên đăng nhập...";
        txtTen.TabIndex = 0;

        // lblMatKhau
        lblMatKhau.Anchor = AnchorStyles.Left;
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblMatKhau.ForeColor = Color.FromArgb(35, 61, 36);
        lblMatKhau.Margin = new Padding(0, 0, 0, 5);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Text = "Mật khẩu";

        // txtMatKhau
        txtMatKhau.AccessibleName = "Mật khẩu";
        txtMatKhau.Dock = DockStyle.Top;
        txtMatKhau.Font = new Font("Segoe UI", 12F);
        txtMatKhau.Margin = new Padding(0, 0, 0, 12);
        txtMatKhau.MaxLength = 100;
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.PlaceholderText = "Nhập mật khẩu...";
        txtMatKhau.TabIndex = 1;
        txtMatKhau.UseSystemPasswordChar = true;

        // hienMatKhau
        hienMatKhau.AutoSize = true;
        hienMatKhau.Font = new Font("Segoe UI", 10F);
        hienMatKhau.ForeColor = Color.FromArgb(35, 61, 36);
        hienMatKhau.Margin = new Padding(0, 0, 0, 16);
        hienMatKhau.Name = "hienMatKhau";
        hienMatKhau.TabIndex = 2;
        hienMatKhau.Text = "Hiện mật khẩu";
        hienMatKhau.CheckedChanged += HienMatKhau_CheckedChanged;

        // pnlNut
        pnlNut.ColumnCount = 2;
        pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
        pnlNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        pnlNut.Controls.Add(btnDangNhap, 0, 0);
        pnlNut.Controls.Add(btnThoat, 1, 0);
        pnlNut.Dock = DockStyle.Top;
        pnlNut.Height = 42;
        pnlNut.Margin = new Padding(0, 0, 0, 10);
        pnlNut.Name = "pnlNut";
        pnlNut.RowCount = 1;
        pnlNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // btnDangNhap
        btnDangNhap.BackColor = Color.FromArgb(53, 78, 50);
        btnDangNhap.Cursor = Cursors.Hand;
        btnDangNhap.Dock = DockStyle.Fill;
        btnDangNhap.FlatAppearance.BorderSize = 0;
        btnDangNhap.FlatStyle = FlatStyle.Flat;
        btnDangNhap.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnDangNhap.ForeColor = Color.White;
        btnDangNhap.Margin = new Padding(0, 0, 8, 0);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.TabIndex = 3;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.UseVisualStyleBackColor = false;
        btnDangNhap.Click += DangNhap_Click;

        // btnThoat
        btnThoat.BackColor = Color.White;
        btnThoat.Cursor = Cursors.Hand;
        btnThoat.DialogResult = DialogResult.Cancel;
        btnThoat.Dock = DockStyle.Fill;
        btnThoat.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnThoat.FlatStyle = FlatStyle.Flat;
        btnThoat.Font = new Font("Segoe UI", 10F);
        btnThoat.ForeColor = Color.FromArgb(35, 61, 36);
        btnThoat.Margin = new Padding(0);
        btnThoat.Name = "btnThoat";
        btnThoat.TabIndex = 4;
        btnThoat.Text = "Thoát";
        btnThoat.UseVisualStyleBackColor = false;
        btnThoat.Click += Thoat_Click;

        // lblTrangThai
        lblTrangThai.AutoSize = true;
        lblTrangThai.ForeColor = Color.FromArgb(168, 50, 50);
        lblTrangThai.Margin = new Padding(0, 6, 0, 0);
        lblTrangThai.MaximumSize = new Size(430, 0);
        lblTrangThai.MinimumSize = new Size(0, 44);
        lblTrangThai.Name = "lblTrangThai";

        // Form1
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnThoat;
        ClientSize = new Size(940, 540);
        Controls.Add(boCuc);
        Font = new Font("Segoe UI", 10.5F);
        MinimumSize = new Size(800, 480);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "MTA · Đăng nhập";
        Shown += DangNhap_Shown;
        boCuc.ResumeLayout(false);
        pnlHocVien.ResumeLayout(false);
        pnlHocVien.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picMta).EndInit();
        nhap.ResumeLayout(false);
        nhap.PerformLayout();
        pnlNut.ResumeLayout(false);
        ResumeLayout(false);
    }
}
