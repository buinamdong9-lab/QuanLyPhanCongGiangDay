namespace QuanLyPhanCongGiangDay.GUI;

partial class UcLopHocPhan
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocHocKy = null!;
    private ComboBox cboLocBoMon = null!;
    private ComboBox cboLocMonHoc = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlNhap = null!;
    private TableLayoutPanel pnlThongTin = null!;
    private Label lblMa = null!;
    private TextBox txtMa = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Label lblMonHoc = null!;
    private ComboBox cboMonHoc = null!;
    private Label lblPhuTrach = null!;
    private TextBox txtPhuTrach = null!;
    private Label lblHocKy = null!;
    private ComboBox cboHocKy = null!;
    private Label lblSiSo = null!;
    private NumericUpDown nudSiSo = null!;
    private Label lblTrangThai = null!;
    private ComboBox cboTrangThai = null!;
    private TableLayoutPanel pnlGhep = null!;
    private Label lblTongSiSo = null!;
    private Label lblCoTheGhep = null!;
    private Label lblDaGhep = null!;
    private ListBox lstCoTheGhep = null!;
    private FlowLayoutPanel pnlChuyenLop = null!;
    private Button btnGhepThem = null!;
    private Button btnGhepBo = null!;
    private ListBox lstDaGhep = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaLHP = null!;
    private DataGridViewTextBoxColumn colTenLop = null!;
    private DataGridViewTextBoxColumn colMonHoc = null!;
    private DataGridViewTextBoxColumn colBoMon = null!;
    private DataGridViewTextBoxColumn colKhoa = null!;
    private DataGridViewTextBoxColumn colHocKy = null!;
    private DataGridViewTextBoxColumn colTongGhep = null!;
    private DataGridViewTextBoxColumn colSiSoToiDa = null!;
    private DataGridViewTextBoxColumn colSoLop = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private FlowLayoutPanel pnlTrang = null!;
    private Button btnDau = null!;
    private Button btnTruoc = null!;
    private Button btnSau = null!;
    private Button btnCuoi = null!;
    private ComboBox cboCo = null!;
    private Label lblTrang = null!;
    private Label lblBao = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocHocKy = new ComboBox();
        cboLocBoMon = new ComboBox();
        cboLocMonHoc = new ComboBox();
        cboLocTrangThai = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        pnlThongTin = new TableLayoutPanel();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblMonHoc = new Label();
        cboMonHoc = new ComboBox();
        lblPhuTrach = new Label();
        txtPhuTrach = new TextBox();
        lblHocKy = new Label();
        cboHocKy = new ComboBox();
        lblSiSo = new Label();
        nudSiSo = new NumericUpDown();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        pnlGhep = new TableLayoutPanel();
        lblTongSiSo = new Label();
        lblCoTheGhep = new Label();
        lblDaGhep = new Label();
        lstCoTheGhep = new ListBox();
        pnlChuyenLop = new FlowLayoutPanel();
        btnGhepThem = new Button();
        btnGhepBo = new Button();
        lstDaGhep = new ListBox();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaLHP = new DataGridViewTextBoxColumn();
        colTenLop = new DataGridViewTextBoxColumn();
        colMonHoc = new DataGridViewTextBoxColumn();
        colBoMon = new DataGridViewTextBoxColumn();
        colKhoa = new DataGridViewTextBoxColumn();
        colHocKy = new DataGridViewTextBoxColumn();
        colSiSoToiDa = new DataGridViewTextBoxColumn();
        colTongGhep = new DataGridViewTextBoxColumn();
        colSoLop = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        pnlTrang = new FlowLayoutPanel();
        btnDau = new Button();
        btnTruoc = new Button();
        btnSau = new Button();
        btnCuoi = new Button();
        cboCo = new ComboBox();
        lblTrang = new Label();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        pnlNhap.SuspendLayout();
        pnlThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSiSo).BeginInit();
        pnlGhep.SuspendLayout();
        pnlChuyenLop.SuspendLayout();
        pnlLenh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        pnlTrang.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlTim, 0, 1);
        khung.Controls.Add(pnlNhap, 0, 2);
        khung.Controls.Add(pnlLenh, 0, 3);
        khung.Controls.Add(dgv, 0, 4);
        khung.Controls.Add(pnlTrang, 0, 5);
        khung.Controls.Add(lblBao, 0, 6);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 7;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1160, 760);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(428, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Lớp học phần và ghép lớp";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocHocKy);
        pnlTim.Controls.Add(cboLocBoMon);
        pnlTim.Controls.Add(cboLocMonHoc);
        pnlTim.Controls.Add(cboLocTrangThai);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 65);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(1122, 46);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(3, 3);
        txtTim.MaxLength = 100;
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã, tên lớp, môn hoặc bộ môn";
        txtTim.Size = new Size(180, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.AccessibleName = "Lọc theo học kỳ";
        cboLocHocKy.DisplayMember = "HienThi";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(189, 3);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(160, 33);
        cboLocHocKy.TabIndex = 1;
        cboLocHocKy.ValueMember = "MaHK";
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Lọc theo bộ môn phụ trách";
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(355, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(175, 33);
        cboLocBoMon.TabIndex = 2;
        cboLocBoMon.ValueMember = "MaBM";
        cboLocBoMon.SelectedIndexChanged += LocBoMon_Changed;
        // 
        // cboLocMonHoc
        // 
        cboLocMonHoc.AccessibleName = "Lọc theo môn học";
        cboLocMonHoc.DisplayMember = "HienThi";
        cboLocMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocMonHoc.Location = new Point(536, 3);
        cboLocMonHoc.Name = "cboLocMonHoc";
        cboLocMonHoc.Size = new Size(185, 33);
        cboLocMonHoc.TabIndex = 3;
        cboLocMonHoc.ValueMember = "MaMH";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.AccessibleName = "Lọc theo trạng thái";
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang mở", "Đã đóng", "Đã hủy" });
        cboLocTrangThai.Location = new Point(727, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(145, 33);
        cboLocTrangThai.TabIndex = 4;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(878, 3);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 40);
        btnTim.TabIndex = 5;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        btnTim.Click += Tim_Click;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Location = new Point(984, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 40);
        btnMoi.TabIndex = 6;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        btnMoi.Click += Moi_Click;
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.ColumnCount = 2;
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        pnlNhap.Controls.Add(pnlThongTin, 0, 0);
        pnlNhap.Controls.Add(pnlGhep, 1, 0);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 117);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 1;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(1122, 272);
        pnlNhap.TabIndex = 2;
        // 
        // pnlThongTin
        // 
        pnlThongTin.AutoSize = true;
        pnlThongTin.ColumnCount = 2;
        pnlThongTin.ColumnStyles.Add(new ColumnStyle());
        pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlThongTin.Controls.Add(lblMa, 0, 0);
        pnlThongTin.Controls.Add(txtMa, 1, 0);
        pnlThongTin.Controls.Add(lblTen, 0, 1);
        pnlThongTin.Controls.Add(txtTen, 1, 1);
        pnlThongTin.Controls.Add(lblMonHoc, 0, 2);
        pnlThongTin.Controls.Add(cboMonHoc, 1, 2);
        pnlThongTin.Controls.Add(lblPhuTrach, 0, 3);
        pnlThongTin.Controls.Add(txtPhuTrach, 1, 3);
        pnlThongTin.Controls.Add(lblHocKy, 0, 4);
        pnlThongTin.Controls.Add(cboHocKy, 1, 4);
        pnlThongTin.Controls.Add(lblSiSo, 0, 5);
        pnlThongTin.Controls.Add(nudSiSo, 1, 5);
        pnlThongTin.Controls.Add(lblTrangThai, 0, 6);
        pnlThongTin.Controls.Add(cboTrangThai, 1, 6);
        pnlThongTin.Dock = DockStyle.Fill;
        pnlThongTin.Location = new Point(3, 3);
        pnlThongTin.Name = "pnlThongTin";
        pnlThongTin.Padding = new Padding(0, 0, 12, 0);
        pnlThongTin.RowCount = 7;
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.Size = new Size(510, 266);
        pnlThongTin.TabIndex = 0;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Location = new Point(3, 6);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(77, 25);
        lblMa.TabIndex = 0;
        lblMa.Text = "Mã LHP";
        // 
        // txtMa
        // 
        txtMa.AccessibleName = "Mã lớp học phần";
        txtMa.Dock = DockStyle.Top;
        txtMa.Location = new Point(113, 3);
        txtMa.MaxLength = 15;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(382, 32);
        txtMa.TabIndex = 1;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Location = new Point(3, 44);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(73, 25);
        lblTen.TabIndex = 2;
        lblTen.Text = "Tên lớp";
        // 
        // txtTen
        // 
        txtTen.AccessibleName = "Tên lớp học phần";
        txtTen.Dock = DockStyle.Top;
        txtTen.Location = new Point(113, 41);
        txtTen.MaxLength = 200;
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(382, 32);
        txtTen.TabIndex = 3;
        // 
        // lblMonHoc
        // 
        lblMonHoc.Anchor = AnchorStyles.Left;
        lblMonHoc.AutoSize = true;
        lblMonHoc.Location = new Point(3, 83);
        lblMonHoc.Name = "lblMonHoc";
        lblMonHoc.Size = new Size(87, 25);
        lblMonHoc.TabIndex = 4;
        lblMonHoc.Text = "Môn học";
        // 
        // cboMonHoc
        // 
        cboMonHoc.AccessibleName = "Môn học";
        cboMonHoc.DisplayMember = "HienThi";
        cboMonHoc.Dock = DockStyle.Top;
        cboMonHoc.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMonHoc.Location = new Point(113, 79);
        cboMonHoc.Name = "cboMonHoc";
        cboMonHoc.Size = new Size(382, 33);
        cboMonHoc.TabIndex = 5;
        cboMonHoc.ValueMember = "MaMH";
        cboMonHoc.SelectedIndexChanged += MonHoc_Changed;
        // 
        // lblPhuTrach
        // 
        lblPhuTrach.Anchor = AnchorStyles.Left;
        lblPhuTrach.AutoSize = true;
        lblPhuTrach.Location = new Point(3, 121);
        lblPhuTrach.Name = "lblPhuTrach";
        lblPhuTrach.Size = new Size(93, 25);
        lblPhuTrach.TabIndex = 6;
        lblPhuTrach.Text = "Phụ trách";
        // 
        // txtPhuTrach
        // 
        txtPhuTrach.AccessibleName = "Bộ môn và khoa phụ trách";
        txtPhuTrach.BackColor = Color.FromArgb(245, 247, 242);
        txtPhuTrach.Dock = DockStyle.Top;
        txtPhuTrach.Location = new Point(113, 118);
        txtPhuTrach.Name = "txtPhuTrach";
        txtPhuTrach.ReadOnly = true;
        txtPhuTrach.Size = new Size(382, 32);
        txtPhuTrach.TabIndex = 7;
        txtPhuTrach.TabStop = false;
        // 
        // lblHocKy
        // 
        lblHocKy.Anchor = AnchorStyles.Left;
        lblHocKy.AutoSize = true;
        lblHocKy.Location = new Point(3, 160);
        lblHocKy.Name = "lblHocKy";
        lblHocKy.Size = new Size(68, 25);
        lblHocKy.TabIndex = 6;
        lblHocKy.Text = "Học kỳ";
        // 
        // cboHocKy
        // 
        cboHocKy.AccessibleName = "Học kỳ";
        cboHocKy.DisplayMember = "HienThi";
        cboHocKy.Dock = DockStyle.Top;
        cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHocKy.Location = new Point(113, 156);
        cboHocKy.Name = "cboHocKy";
        cboHocKy.Size = new Size(382, 33);
        cboHocKy.TabIndex = 7;
        cboHocKy.ValueMember = "MaHK";
        // 
        // lblSiSo
        // 
        lblSiSo.Anchor = AnchorStyles.Left;
        lblSiSo.AutoSize = true;
        lblSiSo.Location = new Point(3, 199);
        lblSiSo.Name = "lblSiSo";
        lblSiSo.Size = new Size(104, 25);
        lblSiSo.TabIndex = 8;
        lblSiSo.Text = "Sĩ số tối đa";
        // 
        // nudSiSo
        // 
        nudSiSo.AccessibleName = "Sĩ số tối đa";
        nudSiSo.Dock = DockStyle.Top;
        nudSiSo.Font = new Font("Segoe UI", 12F);
        nudSiSo.Location = new Point(113, 195);
        nudSiSo.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudSiSo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSiSo.Name = "nudSiSo";
        nudSiSo.Size = new Size(382, 34);
        nudSiSo.TabIndex = 9;
        nudSiSo.Value = new decimal(new int[] { 50, 0, 0, 0 });
        nudSiSo.ValueChanged += SiSoToiDa_Changed;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Left;
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(3, 236);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(96, 25);
        lblTrangThai.TabIndex = 10;
        lblTrangThai.Text = "Trạng thái";
        // 
        // cboTrangThai
        // 
        cboTrangThai.AccessibleName = "Trạng thái";
        cboTrangThai.Dock = DockStyle.Top;
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Items.AddRange(new object[] { "Đang mở", "Đã đóng", "Đã hủy" });
        cboTrangThai.Location = new Point(113, 235);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(382, 33);
        cboTrangThai.TabIndex = 11;
        // 
        // pnlGhep
        // 
        pnlGhep.ColumnCount = 3;
        pnlGhep.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlGhep.ColumnStyles.Add(new ColumnStyle());
        pnlGhep.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlGhep.Controls.Add(lblTongSiSo, 0, 0);
        pnlGhep.Controls.Add(lblCoTheGhep, 0, 1);
        pnlGhep.Controls.Add(lblDaGhep, 2, 1);
        pnlGhep.Controls.Add(lstCoTheGhep, 0, 2);
        pnlGhep.Controls.Add(pnlChuyenLop, 1, 2);
        pnlGhep.Controls.Add(lstDaGhep, 2, 2);
        pnlGhep.Dock = DockStyle.Fill;
        pnlGhep.Location = new Point(519, 3);
        pnlGhep.Name = "pnlGhep";
        pnlGhep.RowCount = 3;
        pnlGhep.RowStyles.Add(new RowStyle());
        pnlGhep.RowStyles.Add(new RowStyle());
        pnlGhep.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlGhep.Size = new Size(600, 266);
        pnlGhep.TabIndex = 1;
        // 
        // lblTongSiSo
        // 
        lblTongSiSo.AutoSize = true;
        pnlGhep.SetColumnSpan(lblTongSiSo, 3);
        lblTongSiSo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTongSiSo.ForeColor = Color.FromArgb(35, 61, 36);
        lblTongSiSo.Location = new Point(3, 0);
        lblTongSiSo.Name = "lblTongSiSo";
        lblTongSiSo.Size = new Size(341, 25);
        lblTongSiSo.TabIndex = 0;
        lblTongSiSo.Text = "Ghép lớp chuyên ngành · Sĩ số: 0 / 50";
        // 
        // lblCoTheGhep
        // 
        lblCoTheGhep.AutoSize = true;
        lblCoTheGhep.Location = new Point(3, 25);
        lblCoTheGhep.Name = "lblCoTheGhep";
        lblCoTheGhep.Size = new Size(148, 25);
        lblCoTheGhep.TabIndex = 1;
        lblCoTheGhep.Text = "Lớp có thể ghép";
        // 
        // lblDaGhep
        // 
        lblDaGhep.AutoSize = true;
        lblDaGhep.Location = new Point(355, 25);
        lblDaGhep.Name = "lblDaGhep";
        lblDaGhep.Size = new Size(117, 25);
        lblDaGhep.TabIndex = 2;
        lblDaGhep.Text = "Lớp đã ghép";
        // 
        // lstCoTheGhep
        // 
        lstCoTheGhep.AccessibleName = "Lớp chuyên ngành có thể ghép";
        lstCoTheGhep.Dock = DockStyle.Fill;
        lstCoTheGhep.FormattingEnabled = true;
        lstCoTheGhep.Location = new Point(3, 53);
        lstCoTheGhep.Name = "lstCoTheGhep";
        lstCoTheGhep.SelectionMode = SelectionMode.MultiExtended;
        lstCoTheGhep.Size = new Size(242, 210);
        lstCoTheGhep.TabIndex = 3;
        lstCoTheGhep.DoubleClick += GhepThem_Click;
        // 
        // pnlChuyenLop
        // 
        pnlChuyenLop.Anchor = AnchorStyles.None;
        pnlChuyenLop.AutoSize = true;
        pnlChuyenLop.Controls.Add(btnGhepThem);
        pnlChuyenLop.Controls.Add(btnGhepBo);
        pnlChuyenLop.FlowDirection = FlowDirection.TopDown;
        pnlChuyenLop.Location = new Point(251, 114);
        pnlChuyenLop.Name = "pnlChuyenLop";
        pnlChuyenLop.Size = new Size(98, 88);
        pnlChuyenLop.TabIndex = 4;
        // 
        // btnGhepThem
        // 
        btnGhepThem.AccessibleName = "Ghép lớp đã chọn";
        btnGhepThem.BackColor = Color.White;
        btnGhepThem.FlatStyle = FlatStyle.Flat;
        btnGhepThem.Location = new Point(3, 3);
        btnGhepThem.Name = "btnGhepThem";
        btnGhepThem.Size = new Size(92, 38);
        btnGhepThem.TabIndex = 0;
        btnGhepThem.Text = "Ghép >";
        btnGhepThem.UseVisualStyleBackColor = false;
        btnGhepThem.Click += GhepThem_Click;
        // 
        // btnGhepBo
        // 
        btnGhepBo.AccessibleName = "Bỏ lớp đã ghép";
        btnGhepBo.BackColor = Color.White;
        btnGhepBo.FlatStyle = FlatStyle.Flat;
        btnGhepBo.Location = new Point(3, 47);
        btnGhepBo.Name = "btnGhepBo";
        btnGhepBo.Size = new Size(92, 38);
        btnGhepBo.TabIndex = 1;
        btnGhepBo.Text = "< Bỏ";
        btnGhepBo.UseVisualStyleBackColor = false;
        btnGhepBo.Click += GhepBo_Click;
        // 
        // lstDaGhep
        // 
        lstDaGhep.AccessibleName = "Lớp chuyên ngành đã ghép";
        lstDaGhep.Dock = DockStyle.Fill;
        lstDaGhep.FormattingEnabled = true;
        lstDaGhep.Location = new Point(355, 53);
        lstDaGhep.Name = "lstDaGhep";
        lstDaGhep.SelectionMode = SelectionMode.MultiExtended;
        lstDaGhep.Size = new Size(242, 210);
        lstDaGhep.TabIndex = 5;
        lstDaGhep.DoubleClick += GhepBo_Click;
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLenh.Controls.Add(btnThem);
        pnlLenh.Controls.Add(btnSua);
        pnlLenh.Controls.Add(btnXoa);
        pnlLenh.Controls.Add(btnLuu);
        pnlLenh.Controls.Add(btnHuy);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(19, 395);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(1122, 46);
        pnlLenh.TabIndex = 3;
        // 
        // btnThem
        // 
        btnThem.AutoSize = true;
        btnThem.BackColor = Color.White;
        btnThem.FlatStyle = FlatStyle.Flat;
        btnThem.Location = new Point(3, 3);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(75, 40);
        btnThem.TabIndex = 0;
        btnThem.Text = "Thêm";
        btnThem.UseVisualStyleBackColor = false;
        btnThem.Click += Them_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.BackColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Location = new Point(84, 3);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(75, 40);
        btnSua.TabIndex = 1;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += Sua_Click;
        // 
        // btnXoa
        // 
        btnXoa.AutoSize = true;
        btnXoa.BackColor = Color.White;
        btnXoa.FlatStyle = FlatStyle.Flat;
        btnXoa.Location = new Point(165, 3);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(75, 40);
        btnXoa.TabIndex = 2;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = false;
        btnXoa.Click += Xoa_Click;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.BackColor = Color.White;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Location = new Point(246, 3);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(75, 40);
        btnLuu.TabIndex = 3;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += Luu_Click;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.BackColor = Color.White;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Location = new Point(327, 3);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(75, 40);
        btnHuy.TabIndex = 4;
        btnHuy.Text = "Hủy";
        btnHuy.UseVisualStyleBackColor = false;
        btnHuy.Click += Huy_Click;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgv.ColumnHeadersHeight = 29;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaLHP, colTenLop, colMonHoc, colBoMon, colKhoa, colHocKy, colSiSoToiDa, colTongGhep, colSoLop, colTrangThai });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Location = new Point(19, 447);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 36;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1122, 217);
        dgv.TabIndex = 4;
        dgv.CurrentCellChanged += ChonLopHocPhan;
        // 
        // colMaLHP
        // 
        colMaLHP.DataPropertyName = "MaLHP";
        colMaLHP.FillWeight = 78F;
        colMaLHP.HeaderText = "Mã LHP";
        colMaLHP.MinimumWidth = 6;
        colMaLHP.Name = "colMaLHP";
        colMaLHP.ReadOnly = true;
        // 
        // colTenLop
        // 
        colTenLop.DataPropertyName = "TenLop";
        colTenLop.FillWeight = 165F;
        colTenLop.HeaderText = "Tên lớp";
        colTenLop.MinimumWidth = 6;
        colTenLop.Name = "colTenLop";
        colTenLop.ReadOnly = true;
        // 
        // colMonHoc
        // 
        colMonHoc.DataPropertyName = "TenMH";
        colMonHoc.FillWeight = 145F;
        colMonHoc.HeaderText = "Môn học";
        colMonHoc.MinimumWidth = 6;
        colMonHoc.Name = "colMonHoc";
        colMonHoc.ReadOnly = true;
        // 
        // colBoMon
        // 
        colBoMon.DataPropertyName = "TenBM";
        colBoMon.FillWeight = 140F;
        colBoMon.HeaderText = "Bộ môn";
        colBoMon.MinimumWidth = 6;
        colBoMon.Name = "colBoMon";
        colBoMon.ReadOnly = true;
        // 
        // colKhoa
        // 
        colKhoa.DataPropertyName = "TenKhoa";
        colKhoa.FillWeight = 115F;
        colKhoa.HeaderText = "Khoa";
        colKhoa.MinimumWidth = 6;
        colKhoa.Name = "colKhoa";
        colKhoa.ReadOnly = true;
        // 
        // colHocKy
        // 
        colHocKy.DataPropertyName = "TenHK";
        colHocKy.FillWeight = 115F;
        colHocKy.HeaderText = "Học kỳ";
        colHocKy.MinimumWidth = 6;
        colHocKy.Name = "colHocKy";
        colHocKy.ReadOnly = true;
        // 
        // colSiSoToiDa
        // 
        colSiSoToiDa.DataPropertyName = "SiSoToiDa";
        colSiSoToiDa.FillWeight = 58F;
        colSiSoToiDa.HeaderText = "Tối đa";
        colSiSoToiDa.MinimumWidth = 6;
        colSiSoToiDa.Name = "colSiSoToiDa";
        colSiSoToiDa.ReadOnly = true;
        // 
        // colTongGhep
        // 
        colTongGhep.DataPropertyName = "TongSiSoGhep";
        colTongGhep.FillWeight = 62F;
        colTongGhep.HeaderText = "Đã ghép";
        colTongGhep.MinimumWidth = 6;
        colTongGhep.Name = "colTongGhep";
        colTongGhep.ReadOnly = true;
        // 
        // colSoLop
        // 
        colSoLop.DataPropertyName = "SoLopGhep";
        colSoLop.FillWeight = 56F;
        colSoLop.HeaderText = "Số lớp";
        colSoLop.MinimumWidth = 6;
        colSoLop.Name = "colSoLop";
        colSoLop.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 86F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 6;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // pnlTrang
        // 
        pnlTrang.AutoSize = true;
        pnlTrang.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTrang.Controls.Add(btnDau);
        pnlTrang.Controls.Add(btnTruoc);
        pnlTrang.Controls.Add(btnSau);
        pnlTrang.Controls.Add(btnCuoi);
        pnlTrang.Controls.Add(cboCo);
        pnlTrang.Controls.Add(lblTrang);
        pnlTrang.Dock = DockStyle.Fill;
        pnlTrang.Location = new Point(19, 670);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(1122, 46);
        pnlTrang.TabIndex = 5;
        // 
        // btnDau
        // 
        btnDau.AutoSize = true;
        btnDau.BackColor = Color.White;
        btnDau.FlatStyle = FlatStyle.Flat;
        btnDau.Location = new Point(3, 3);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(75, 40);
        btnDau.TabIndex = 0;
        btnDau.Text = "Đầu";
        btnDau.UseVisualStyleBackColor = false;
        btnDau.Click += Trang_Click;
        // 
        // btnTruoc
        // 
        btnTruoc.AutoSize = true;
        btnTruoc.BackColor = Color.White;
        btnTruoc.FlatStyle = FlatStyle.Flat;
        btnTruoc.Location = new Point(84, 3);
        btnTruoc.Name = "btnTruoc";
        btnTruoc.Size = new Size(75, 40);
        btnTruoc.TabIndex = 1;
        btnTruoc.Text = "Trước";
        btnTruoc.UseVisualStyleBackColor = false;
        btnTruoc.Click += Trang_Click;
        // 
        // btnSau
        // 
        btnSau.AutoSize = true;
        btnSau.BackColor = Color.White;
        btnSau.FlatStyle = FlatStyle.Flat;
        btnSau.Location = new Point(165, 3);
        btnSau.Name = "btnSau";
        btnSau.Size = new Size(75, 40);
        btnSau.TabIndex = 2;
        btnSau.Text = "Sau";
        btnSau.UseVisualStyleBackColor = false;
        btnSau.Click += Trang_Click;
        // 
        // btnCuoi
        // 
        btnCuoi.AutoSize = true;
        btnCuoi.BackColor = Color.White;
        btnCuoi.FlatStyle = FlatStyle.Flat;
        btnCuoi.Location = new Point(246, 3);
        btnCuoi.Name = "btnCuoi";
        btnCuoi.Size = new Size(75, 40);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = "Cuối";
        btnCuoi.UseVisualStyleBackColor = false;
        btnCuoi.Click += Trang_Click;
        // 
        // cboCo
        // 
        cboCo.AccessibleName = "Số dòng mỗi trang";
        cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCo.Items.AddRange(new object[] { "20", "50", "100" });
        cboCo.Location = new Point(327, 3);
        cboCo.Name = "cboCo";
        cboCo.Size = new Size(66, 33);
        cboCo.TabIndex = 4;
        cboCo.SelectedIndexChanged += CoTrang_Changed;
        // 
        // lblTrang
        // 
        lblTrang.Anchor = AnchorStyles.Left;
        lblTrang.AutoSize = true;
        lblTrang.Location = new Point(399, 10);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(0, 25);
        lblTrang.TabIndex = 5;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(19, 719);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 6;
        // 
        // UcLopHocPhan
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcLopHocPhan";
        Size = new Size(1160, 760);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        pnlThongTin.ResumeLayout(false);
        pnlThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSiSo).EndInit();
        pnlGhep.ResumeLayout(false);
        pnlGhep.PerformLayout();
        pnlChuyenLop.ResumeLayout(false);
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
