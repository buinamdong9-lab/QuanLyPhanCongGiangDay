namespace QuanLyPhanCongGiangDay.GUI;

partial class UcNguoiDung
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private Panel pnlTimVien = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocVaiTro = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlNhap = null!;
    private TextBox txtMa = null!;
    private TextBox txtTenDangNhap = null!;
    private ComboBox cboVaiTro = null!;
    private ComboBox cboTrangThai = null!;
    private ComboBox cboGiaoVien = null!;
    private Label lblMatKhau = null!;
    private TextBox txtMatKhau = null!;
    private TextBox txtXacNhan = null!;
    private CheckBox chkHien = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnDatLaiMk = null!;
    private Button btnKhoaMo = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaND = null!;
    private DataGridViewTextBoxColumn colTenDangNhap = null!;
    private DataGridViewTextBoxColumn colVaiTro = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private DataGridViewTextBoxColumn colMaGV = null!;
    private DataGridViewTextBoxColumn colHoTenGV = null!;
    private DataGridViewTextBoxColumn colTinhTrangMatKhau = null!;
    private DataGridViewTextBoxColumn colNgayTao = null!;
    private TableLayoutPanel pnlCuoi = null!;
    private FlowLayoutPanel pnlTrang = null!;
    private Button btnDau = null!;
    private Button btnTruoc = null!;
    private Button btnSau = null!;
    private Button btnCuoi = null!;
    private ComboBox cboCo = null!;
    private Label lblTrang = null!;
    private Label lblBao = null!;

    private Label lblMa = null!;
    private Label lblTen = null!;
    private Label lblVaiTro = null!;
    private Label lblTrangThai = null!;
    private Label lblGiaoVien = null!;
    private Label lblXacNhan = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTimVien = new Panel();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocVaiTro = new ComboBox();
        cboLocTrangThai = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTenDangNhap = new TextBox();
        lblVaiTro = new Label();
        cboVaiTro = new ComboBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        lblGiaoVien = new Label();
        cboGiaoVien = new ComboBox();
        chkHien = new CheckBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        lblXacNhan = new Label();
        txtXacNhan = new TextBox();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnDatLaiMk = new Button();
        btnKhoaMo = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaND = new DataGridViewTextBoxColumn();
        colTenDangNhap = new DataGridViewTextBoxColumn();
        colVaiTro = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colMaGV = new DataGridViewTextBoxColumn();
        colHoTenGV = new DataGridViewTextBoxColumn();
        colTinhTrangMatKhau = new DataGridViewTextBoxColumn();
        colNgayTao = new DataGridViewTextBoxColumn();
        pnlCuoi = new TableLayoutPanel();
        pnlTrang = new FlowLayoutPanel();
        btnDau = new Button();
        btnTruoc = new Button();
        btnSau = new Button();
        btnCuoi = new Button();
        cboCo = new ComboBox();
        lblTrang = new Label();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlTimVien.SuspendLayout();
        pnlTim.SuspendLayout();
        pnlNhap.SuspendLayout();
        pnlLenh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        pnlCuoi.SuspendLayout();
        pnlTrang.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlTimVien, 0, 1);
        khung.Controls.Add(pnlNhap, 0, 2);
        khung.Controls.Add(pnlLenh, 0, 3);
        khung.Controls.Add(dgv, 0, 4);
        khung.Controls.Add(pnlCuoi, 0, 5);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16, 14, 16, 12);
        khung.RowCount = 6;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1060, 700);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(16, 14);
        lblTieuDe.Margin = new Padding(0, 0, 0, 10);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(510, 40);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN NGƯỜI DÙNG";
        // 
        // pnlTimVien
        // 
        pnlTimVien.AutoSize = true;
        pnlTimVien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTimVien.BackColor = Color.White;
        pnlTimVien.BorderStyle = BorderStyle.FixedSingle;
        pnlTimVien.Controls.Add(pnlTim);
        pnlTimVien.Dock = DockStyle.Fill;
        pnlTimVien.Location = new Point(16, 64);
        pnlTimVien.Margin = new Padding(0, 0, 0, 10);
        pnlTimVien.Name = "pnlTimVien";
        pnlTimVien.Padding = new Padding(10, 6, 10, 6);
        pnlTimVien.Size = new Size(1028, 50);
        pnlTimVien.TabIndex = 1;
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocVaiTro);
        pnlTim.Controls.Add(cboLocTrangThai);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(10, 6);
        pnlTim.Margin = new Padding(0);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(1006, 36);
        pnlTim.TabIndex = 0;
        // 
        // txtTim
        // 
        txtTim.Font = new Font("Segoe UI", 10F);
        txtTim.Location = new Point(0, 4);
        txtTim.Margin = new Padding(0, 4, 8, 2);
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã ND, tên đăng nhập, giáo viên...";
        txtTim.Size = new Size(250, 30);
        txtTim.TabIndex = 0;
        // 
        // cboLocVaiTro
        // 
        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Font = new Font("Segoe UI", 10F);
        cboLocVaiTro.Items.AddRange(new object[] { "Tất cả vai trò", "Admin", "Trưởng khoa", "Chủ nhiệm bộ môn", "Giảng viên" });
        cboLocVaiTro.Location = new Point(258, 3);
        cboLocVaiTro.Margin = new Padding(0, 3, 8, 2);
        cboLocVaiTro.Name = "cboLocVaiTro";
        cboLocVaiTro.Size = new Size(155, 31);
        cboLocVaiTro.TabIndex = 1;
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 10F);
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Hoạt động", "Bị khóa" });
        cboLocTrangThai.Location = new Point(421, 3);
        cboLocTrangThai.Margin = new Padding(0, 3, 10, 2);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(150, 31);
        cboLocTrangThai.TabIndex = 2;
        // 
        // btnTim
        // 
        btnTim.BackColor = Color.FromArgb(53, 78, 50);
        btnTim.FlatAppearance.BorderSize = 0;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTim.ForeColor = Color.White;
        btnTim.Location = new Point(581, 2);
        btnTim.Margin = new Padding(0, 2, 8, 2);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(96, 32);
        btnTim.TabIndex = 3;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        // 
        // btnMoi
        // 
        btnMoi.BackColor = Color.White;
        btnMoi.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMoi.ForeColor = Color.FromArgb(35, 61, 36);
        btnMoi.Location = new Point(685, 2);
        btnMoi.Margin = new Padding(0, 2, 8, 2);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(84, 32);
        btnMoi.TabIndex = 4;
        btnMoi.Text = "Đặt lại";
        btnMoi.UseVisualStyleBackColor = false;
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.BackColor = Color.White;
        pnlNhap.BorderStyle = BorderStyle.FixedSingle;
        pnlNhap.ColumnCount = 4;
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.Controls.Add(lblMa, 0, 0);
        pnlNhap.Controls.Add(txtMa, 1, 0);
        pnlNhap.Controls.Add(lblTen, 2, 0);
        pnlNhap.Controls.Add(txtTenDangNhap, 3, 0);
        pnlNhap.Controls.Add(lblVaiTro, 0, 1);
        pnlNhap.Controls.Add(cboVaiTro, 1, 1);
        pnlNhap.Controls.Add(lblTrangThai, 2, 1);
        pnlNhap.Controls.Add(cboTrangThai, 3, 1);
        pnlNhap.Controls.Add(lblGiaoVien, 0, 2);
        pnlNhap.Controls.Add(cboGiaoVien, 1, 2);
        pnlNhap.Controls.Add(chkHien, 3, 2);
        pnlNhap.Controls.Add(lblMatKhau, 0, 3);
        pnlNhap.Controls.Add(txtMatKhau, 1, 3);
        pnlNhap.Controls.Add(lblXacNhan, 2, 3);
        pnlNhap.Controls.Add(txtXacNhan, 3, 3);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(16, 124);
        pnlNhap.Margin = new Padding(0, 0, 0, 10);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.Padding = new Padding(12, 10, 12, 10);
        pnlNhap.RowCount = 4;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(1028, 170);
        pnlNhap.TabIndex = 2;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMa.ForeColor = Color.FromArgb(35, 61, 36);
        lblMa.Location = new Point(15, 18);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(67, 21);
        lblMa.TabIndex = 0;
        lblMa.Text = "Mã ND:";
        // 
        // txtMa
        // 
        txtMa.Dock = DockStyle.Fill;
        txtMa.Font = new Font("Segoe UI", 10F);
        txtMa.Location = new Point(112, 14);
        txtMa.Margin = new Padding(8, 4, 18, 4);
        txtMa.MaxLength = 10;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(362, 30);
        txtMa.TabIndex = 1;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTen.ForeColor = Color.FromArgb(35, 61, 36);
        lblTen.Location = new Point(495, 18);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(127, 21);
        lblTen.TabIndex = 2;
        lblTen.Text = "Tên đăng nhập:";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.Dock = DockStyle.Fill;
        txtTenDangNhap.Font = new Font("Segoe UI", 10F);
        txtTenDangNhap.Location = new Point(633, 14);
        txtTenDangNhap.Margin = new Padding(8, 4, 0, 4);
        txtTenDangNhap.MaxLength = 50;
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(381, 30);
        txtTenDangNhap.TabIndex = 3;
        // 
        // lblVaiTro
        // 
        lblVaiTro.Anchor = AnchorStyles.Left;
        lblVaiTro.AutoSize = true;
        lblVaiTro.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblVaiTro.ForeColor = Color.FromArgb(35, 61, 36);
        lblVaiTro.Location = new Point(15, 55);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(64, 21);
        lblVaiTro.TabIndex = 4;
        lblVaiTro.Text = "Vai trò:";
        // 
        // cboVaiTro
        // 
        cboVaiTro.Dock = DockStyle.Fill;
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Font = new Font("Segoe UI", 10F);
        cboVaiTro.Items.AddRange(new object[] { "Admin", "Trưởng khoa", "Chủ nhiệm bộ môn", "Giảng viên" });
        cboVaiTro.Location = new Point(112, 52);
        cboVaiTro.Margin = new Padding(8, 4, 18, 4);
        cboVaiTro.Name = "cboVaiTro";
        cboVaiTro.Size = new Size(362, 31);
        cboVaiTro.TabIndex = 5;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Left;
        lblTrangThai.AutoSize = true;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.FromArgb(35, 61, 36);
        lblTrangThai.Location = new Point(495, 55);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(91, 21);
        lblTrangThai.TabIndex = 6;
        lblTrangThai.Text = "Trạng thái:";
        // 
        // cboTrangThai
        // 
        cboTrangThai.Dock = DockStyle.Fill;
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Font = new Font("Segoe UI", 10F);
        cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Bị khóa" });
        cboTrangThai.Location = new Point(633, 52);
        cboTrangThai.Margin = new Padding(8, 4, 0, 4);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(381, 31);
        cboTrangThai.TabIndex = 7;
        // 
        // lblGiaoVien
        // 
        lblGiaoVien.Anchor = AnchorStyles.Left;
        lblGiaoVien.AutoSize = true;
        lblGiaoVien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblGiaoVien.ForeColor = Color.FromArgb(35, 61, 36);
        lblGiaoVien.Location = new Point(15, 91);
        lblGiaoVien.Name = "lblGiaoVien";
        lblGiaoVien.Size = new Size(86, 21);
        lblGiaoVien.TabIndex = 8;
        lblGiaoVien.Text = "Giáo viên:";
        // 
        // cboGiaoVien
        // 
        cboGiaoVien.Dock = DockStyle.Fill;
        cboGiaoVien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGiaoVien.Font = new Font("Segoe UI", 10F);
        cboGiaoVien.Location = new Point(112, 88);
        cboGiaoVien.Margin = new Padding(8, 4, 18, 4);
        cboGiaoVien.Name = "cboGiaoVien";
        cboGiaoVien.Size = new Size(362, 31);
        cboGiaoVien.TabIndex = 9;
        // 
        // chkHien
        // 
        chkHien.Anchor = AnchorStyles.Left;
        chkHien.AutoSize = true;
        chkHien.Font = new Font("Segoe UI", 9.5F);
        chkHien.ForeColor = Color.FromArgb(35, 61, 36);
        chkHien.Location = new Point(633, 90);
        chkHien.Margin = new Padding(8, 6, 0, 4);
        chkHien.Name = "chkHien";
        chkHien.Size = new Size(133, 25);
        chkHien.TabIndex = 10;
        chkHien.Text = "Hiện mật khẩu";
        // 
        // lblMatKhau
        // 
        lblMatKhau.Anchor = AnchorStyles.Left;
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMatKhau.ForeColor = Color.FromArgb(35, 61, 36);
        lblMatKhau.Location = new Point(15, 128);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(82, 21);
        lblMatKhau.TabIndex = 11;
        lblMatKhau.Text = "Mật khẩu";
        // 
        // txtMatKhau
        // 
        txtMatKhau.Dock = DockStyle.Fill;
        txtMatKhau.Font = new Font("Segoe UI", 10F);
        txtMatKhau.Location = new Point(112, 124);
        txtMatKhau.Margin = new Padding(8, 4, 18, 4);
        txtMatKhau.MaxLength = 100;
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(362, 30);
        txtMatKhau.TabIndex = 12;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // lblXacNhan
        // 
        lblXacNhan.Anchor = AnchorStyles.Left;
        lblXacNhan.AutoSize = true;
        lblXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblXacNhan.ForeColor = Color.FromArgb(35, 61, 36);
        lblXacNhan.Location = new Point(495, 128);
        lblXacNhan.Name = "lblXacNhan";
        lblXacNhan.Size = new Size(113, 21);
        lblXacNhan.TabIndex = 13;
        lblXacNhan.Text = "Xác nhận MK:";
        // 
        // txtXacNhan
        // 
        txtXacNhan.Dock = DockStyle.Fill;
        txtXacNhan.Font = new Font("Segoe UI", 10F);
        txtXacNhan.Location = new Point(633, 124);
        txtXacNhan.Margin = new Padding(8, 4, 0, 4);
        txtXacNhan.MaxLength = 100;
        txtXacNhan.Name = "txtXacNhan";
        txtXacNhan.Size = new Size(381, 30);
        txtXacNhan.TabIndex = 14;
        txtXacNhan.UseSystemPasswordChar = true;
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.Controls.Add(btnThem);
        pnlLenh.Controls.Add(btnSua);
        pnlLenh.Controls.Add(btnDatLaiMk);
        pnlLenh.Controls.Add(btnKhoaMo);
        pnlLenh.Controls.Add(btnLuu);
        pnlLenh.Controls.Add(btnHuy);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(16, 304);
        pnlLenh.Margin = new Padding(0, 0, 0, 8);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(1028, 36);
        pnlLenh.TabIndex = 3;
        // 
        // btnThem
        // 
        btnThem.BackColor = Color.FromArgb(53, 78, 50);
        btnThem.FlatAppearance.BorderSize = 0;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThem.ForeColor = Color.White;
        btnThem.Location = new Point(0, 2);
        btnThem.Margin = new Padding(0, 2, 8, 2);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(148, 32);
        btnThem.TabIndex = 0;
        btnThem.Text = "Thêm tài khoản";
        btnThem.UseVisualStyleBackColor = false;
        // 
        // btnSua
        // 
        btnSua.BackColor = Color.White;
        btnSua.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSua.ForeColor = Color.FromArgb(35, 61, 36);
        btnSua.Location = new Point(156, 2);
        btnSua.Margin = new Padding(0, 2, 8, 2);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(128, 32);
        btnSua.TabIndex = 1;
        btnSua.Text = "Sửa vai trò/GV";
        btnSua.UseVisualStyleBackColor = false;
        // 
        // btnDatLaiMk
        // 
        btnDatLaiMk.BackColor = Color.White;
        btnDatLaiMk.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnDatLaiMk.FlatStyle = FlatStyle.Flat;
        btnDatLaiMk.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDatLaiMk.ForeColor = Color.FromArgb(35, 61, 36);
        btnDatLaiMk.Location = new Point(292, 2);
        btnDatLaiMk.Margin = new Padding(0, 2, 8, 2);
        btnDatLaiMk.Name = "btnDatLaiMk";
        btnDatLaiMk.Size = new Size(108, 32);
        btnDatLaiMk.TabIndex = 2;
        btnDatLaiMk.Text = "Đặt lại MK";
        btnDatLaiMk.UseVisualStyleBackColor = false;
        // 
        // btnKhoaMo
        // 
        btnKhoaMo.BackColor = Color.FromArgb(168, 50, 50);
        btnKhoaMo.FlatAppearance.BorderSize = 0;
        btnKhoaMo.FlatStyle = FlatStyle.Flat;
        btnKhoaMo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnKhoaMo.ForeColor = Color.White;
        btnKhoaMo.Location = new Point(408, 2);
        btnKhoaMo.Margin = new Padding(0, 2, 8, 2);
        btnKhoaMo.Name = "btnKhoaMo";
        btnKhoaMo.Size = new Size(104, 32);
        btnKhoaMo.TabIndex = 3;
        btnKhoaMo.Text = "Khóa TK";
        btnKhoaMo.UseVisualStyleBackColor = false;
        // 
        // btnLuu
        // 
        btnLuu.BackColor = Color.FromArgb(89, 107, 59);
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(520, 2);
        btnLuu.Margin = new Padding(0, 2, 8, 2);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(88, 32);
        btnLuu.TabIndex = 4;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        // 
        // btnHuy
        // 
        btnHuy.BackColor = Color.White;
        btnHuy.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnHuy.ForeColor = Color.FromArgb(35, 61, 36);
        btnHuy.Location = new Point(616, 2);
        btnHuy.Margin = new Padding(0, 2, 8, 2);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(84, 32);
        btnHuy.TabIndex = 5;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        // 
        // dgv
        // 
        dataGridViewCellStyle1.Format = "dd/MM/yyyy";
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 245);
        dataGridViewCellStyle3.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.White;
        dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
        dgv.AutoGenerateColumns = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.FixedSingle;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgv.ColumnHeadersHeight = 36;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaND, colTenDangNhap, colVaiTro, colTrangThai, colMaGV, colHoTenGV, colTinhTrangMatKhau, colNgayTao });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.GridColor = Color.FromArgb(205, 213, 199);
        dgv.Location = new Point(16, 348);
        dgv.Margin = new Padding(0, 0, 0, 8);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 34;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1028, 298);
        dgv.TabIndex = 4;
        // 
        // colMaND
        // 
        colMaND.DataPropertyName = "MaND";
        colMaND.FillWeight = 75F;
        colMaND.HeaderText = "Mã ND";
        colMaND.MinimumWidth = 75;
        colMaND.Name = "colMaND";
        colMaND.ReadOnly = true;
        // 
        // colTenDangNhap
        // 
        colTenDangNhap.DataPropertyName = "TenDangNhap";
        colTenDangNhap.FillWeight = 130F;
        colTenDangNhap.HeaderText = "Tên đăng nhập";
        colTenDangNhap.MinimumWidth = 130;
        colTenDangNhap.Name = "colTenDangNhap";
        colTenDangNhap.ReadOnly = true;
        // 
        // colVaiTro
        // 
        colVaiTro.DataPropertyName = "VaiTro";
        colVaiTro.FillWeight = 105F;
        colVaiTro.HeaderText = "Vai trò";
        colVaiTro.MinimumWidth = 105;
        colVaiTro.Name = "colVaiTro";
        colVaiTro.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 95F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 95;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // colMaGV
        // 
        colMaGV.DataPropertyName = "MaGV";
        colMaGV.FillWeight = 75F;
        colMaGV.HeaderText = "Mã GV";
        colMaGV.MinimumWidth = 75;
        colMaGV.Name = "colMaGV";
        colMaGV.ReadOnly = true;
        // 
        // colHoTenGV
        // 
        colHoTenGV.DataPropertyName = "HoTenGV";
        colHoTenGV.FillWeight = 160F;
        colHoTenGV.HeaderText = "Giáo viên liên kết";
        colHoTenGV.MinimumWidth = 160;
        colHoTenGV.Name = "colHoTenGV";
        colHoTenGV.ReadOnly = true;
        // 
        // colTinhTrangMatKhau
        // 
        colTinhTrangMatKhau.DataPropertyName = "TinhTrangMatKhau";
        colTinhTrangMatKhau.FillWeight = 105F;
        colTinhTrangMatKhau.HeaderText = "Bảo mật MK";
        colTinhTrangMatKhau.MinimumWidth = 105;
        colTinhTrangMatKhau.Name = "colTinhTrangMatKhau";
        colTinhTrangMatKhau.ReadOnly = true;
        // 
        // colNgayTao
        // 
        colNgayTao.DataPropertyName = "NgayTao";
        colNgayTao.DefaultCellStyle = dataGridViewCellStyle1;
        colNgayTao.FillWeight = 95F;
        colNgayTao.HeaderText = "Ngày tạo";
        colNgayTao.MinimumWidth = 95;
        colNgayTao.Name = "colNgayTao";
        colNgayTao.ReadOnly = true;
        // 
        // pnlCuoi
        // 
        pnlCuoi.AutoSize = true;
        pnlCuoi.ColumnCount = 2;
        pnlCuoi.ColumnStyles.Add(new ColumnStyle());
        pnlCuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlCuoi.Controls.Add(pnlTrang, 0, 0);
        pnlCuoi.Controls.Add(lblBao, 1, 0);
        pnlCuoi.Dock = DockStyle.Fill;
        pnlCuoi.Location = new Point(16, 654);
        pnlCuoi.Margin = new Padding(0);
        pnlCuoi.Name = "pnlCuoi";
        pnlCuoi.RowCount = 1;
        pnlCuoi.RowStyles.Add(new RowStyle());
        pnlCuoi.Size = new Size(1028, 34);
        pnlCuoi.TabIndex = 5;
        // 
        // pnlTrang
        // 
        pnlTrang.AutoSize = true;
        pnlTrang.Controls.Add(btnDau);
        pnlTrang.Controls.Add(btnTruoc);
        pnlTrang.Controls.Add(btnSau);
        pnlTrang.Controls.Add(btnCuoi);
        pnlTrang.Controls.Add(cboCo);
        pnlTrang.Controls.Add(lblTrang);
        pnlTrang.Location = new Point(0, 0);
        pnlTrang.Margin = new Padding(0);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(427, 34);
        pnlTrang.TabIndex = 0;
        pnlTrang.WrapContents = false;
        // 
        // btnDau
        // 
        btnDau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDau.Location = new Point(0, 2);
        btnDau.Margin = new Padding(0, 2, 6, 2);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(38, 30);
        btnDau.TabIndex = 0;
        btnDau.Text = "<<";
        // 
        // btnTruoc
        // 
        btnTruoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTruoc.Location = new Point(44, 2);
        btnTruoc.Margin = new Padding(0, 2, 6, 2);
        btnTruoc.Name = "btnTruoc";
        btnTruoc.Size = new Size(38, 30);
        btnTruoc.TabIndex = 1;
        btnTruoc.Text = "<";
        // 
        // btnSau
        // 
        btnSau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSau.Location = new Point(88, 2);
        btnSau.Margin = new Padding(0, 2, 6, 2);
        btnSau.Name = "btnSau";
        btnSau.Size = new Size(38, 30);
        btnSau.TabIndex = 2;
        btnSau.Text = ">";
        // 
        // btnCuoi
        // 
        btnCuoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCuoi.Location = new Point(132, 2);
        btnCuoi.Margin = new Padding(0, 2, 6, 2);
        btnCuoi.Name = "btnCuoi";
        btnCuoi.Size = new Size(38, 30);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = ">>";
        // 
        // cboCo
        // 
        cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCo.Font = new Font("Segoe UI", 9.5F);
        cboCo.Items.AddRange(new object[] { "20", "50", "100" });
        cboCo.Location = new Point(176, 3);
        cboCo.Margin = new Padding(0, 3, 10, 2);
        cboCo.Name = "cboCo";
        cboCo.Size = new Size(64, 29);
        cboCo.TabIndex = 4;
        // 
        // lblTrang
        // 
        lblTrang.AutoSize = true;
        lblTrang.Font = new Font("Segoe UI", 9.5F);
        lblTrang.ForeColor = Color.FromArgb(35, 61, 36);
        lblTrang.Location = new Point(250, 8);
        lblTrang.Margin = new Padding(0, 8, 12, 0);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(165, 21);
        lblTrang.TabIndex = 5;
        lblTrang.Text = "Trang 1/1 · 0 tài khoản";
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Right;
        lblBao.AutoSize = true;
        lblBao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBao.ForeColor = Color.FromArgb(168, 50, 50);
        lblBao.Location = new Point(1028, 10);
        lblBao.Margin = new Padding(8, 8, 0, 0);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 21);
        lblBao.TabIndex = 1;
        lblBao.TextAlign = ContentAlignment.MiddleRight;
        // 
        // UcNguoiDung
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10.5F);
        Name = "UcNguoiDung";
        Size = new Size(1060, 700);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTimVien.ResumeLayout(false);
        pnlTimVien.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        pnlLenh.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlCuoi.ResumeLayout(false);
        pnlCuoi.PerformLayout();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
