namespace QuanLyPhanCongGiangDay.GUI;

partial class UcGiaoVien
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlNhap = null!;
    private Label lblMa = null!;
    private TextBox txtMa = null!;
    private Label lblTen = null!;
    private TextBox txtTen = null!;
    private Label lblBoMon = null!;
    private ComboBox cboBoMon = null!;
    private ComboBox cboLocBoMon = null!;
    private DataGridViewTextBoxColumn colBoMon = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaGV = null!;
    private DataGridViewTextBoxColumn colHoTen = null!;
    private FlowLayoutPanel pnlTrang = null!;
    private Button btnDau = null!;
    private Button btnTruoc = null!;
    private Button btnSau = null!;
    private Button btnCuoi = null!;
    private ComboBox cboCo = null!;
    private Label lblTrang = null!;
    private Label lblBao = null!;

    private Label lblNgaySinh = null!;
    private TextBox txtNgaySinh = null!;
    private Label lblGioiTinh = null!;
    private ComboBox cboGioiTinh = null!;
    private Label lblHocVi = null!;
    private TextBox txtHocVi = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblSDT = null!;
    private TextBox txtSDT = null!;
    private Label lblTrangThai = null!;
    private ComboBox cboTrangThai = null!;
    private Label lblDinhMuc = null!;
    private NumericUpDown nudDinhMuc = null!;
    private ComboBox cboLocTrangThai = null!;
    private ComboBox cboLocVaiTro = null!;
    private DataGridViewTextBoxColumn colVaiTro = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private DataGridViewTextBoxColumn colEmail = null!;
    private DataGridViewTextBoxColumn colDinhMucTiet = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        lblNgaySinh = new Label();
        txtNgaySinh = new TextBox();
        lblGioiTinh = new Label();
        cboGioiTinh = new ComboBox();
        lblHocVi = new Label();
        txtHocVi = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblSDT = new Label();
        txtSDT = new TextBox();
        lblTrangThai = new Label();
        cboTrangThai = new ComboBox();
        lblDinhMuc = new Label();
        nudDinhMuc = new NumericUpDown();
        cboLocTrangThai = new ComboBox();
        cboLocVaiTro = new ComboBox();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocBoMon = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblBoMon = new Label();
        cboBoMon = new ComboBox();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaGV = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colVaiTro = new DataGridViewTextBoxColumn();
        colBoMon = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colDinhMucTiet = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        pnlTrang = new FlowLayoutPanel();
        btnDau = new Button();
        btnTruoc = new Button();
        btnSau = new Button();
        btnCuoi = new Button();
        cboCo = new ComboBox();
        lblTrang = new Label();
        lblBao = new Label();
        ((System.ComponentModel.ISupportInitialize)nudDinhMuc).BeginInit();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        pnlNhap.SuspendLayout();
        pnlLenh.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        pnlTrang.SuspendLayout();
        SuspendLayout();
        // 
        // lblNgaySinh
        // 
        lblNgaySinh.Anchor = AnchorStyles.Left;
        lblNgaySinh.AutoSize = true;
        lblNgaySinh.Location = new Point(3, 44);
        lblNgaySinh.Name = "lblNgaySinh";
        lblNgaySinh.Size = new Size(96, 25);
        lblNgaySinh.TabIndex = 8;
        lblNgaySinh.Text = "Ngày sinh";
        // 
        // txtNgaySinh
        // 
        txtNgaySinh.AccessibleName = "Ngày sinh";
        txtNgaySinh.Dock = DockStyle.Top;
        txtNgaySinh.Location = new Point(134, 41);
        txtNgaySinh.MaxLength = 10;
        txtNgaySinh.Name = "txtNgaySinh";
        txtNgaySinh.PlaceholderText = "dd/MM/yyyy";
        txtNgaySinh.Size = new Size(410, 32);
        txtNgaySinh.TabIndex = 9;
        // 
        // lblGioiTinh
        // 
        lblGioiTinh.Anchor = AnchorStyles.Left;
        lblGioiTinh.AutoSize = true;
        lblGioiTinh.Location = new Point(550, 44);
        lblGioiTinh.Name = "lblGioiTinh";
        lblGioiTinh.Size = new Size(84, 25);
        lblGioiTinh.TabIndex = 10;
        lblGioiTinh.Text = "Giới tính";
        // 
        // cboGioiTinh
        // 
        cboGioiTinh.AccessibleName = "Giới tính";
        cboGioiTinh.Dock = DockStyle.Top;
        cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGioiTinh.Items.AddRange(new object[] { "", "Nam", "Nữ" });
        cboGioiTinh.Location = new Point(652, 41);
        cboGioiTinh.Name = "cboGioiTinh";
        cboGioiTinh.Size = new Size(410, 33);
        cboGioiTinh.TabIndex = 11;
        // 
        // lblHocVi
        // 
        lblHocVi.Anchor = AnchorStyles.Left;
        lblHocVi.AutoSize = true;
        lblHocVi.Location = new Point(3, 82);
        lblHocVi.Name = "lblHocVi";
        lblHocVi.Size = new Size(64, 25);
        lblHocVi.TabIndex = 12;
        lblHocVi.Text = "Học vị";
        // 
        // txtHocVi
        // 
        txtHocVi.AccessibleName = "Học vị";
        txtHocVi.Dock = DockStyle.Top;
        txtHocVi.Location = new Point(134, 79);
        txtHocVi.MaxLength = 30;
        txtHocVi.Name = "txtHocVi";
        txtHocVi.Size = new Size(410, 32);
        txtHocVi.TabIndex = 13;
        // 
        // lblEmail
        // 
        lblEmail.Anchor = AnchorStyles.Left;
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(550, 82);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(58, 25);
        lblEmail.TabIndex = 14;
        lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        txtEmail.AccessibleName = "Email";
        txtEmail.Dock = DockStyle.Top;
        txtEmail.Location = new Point(652, 79);
        txtEmail.MaxLength = 100;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(410, 32);
        txtEmail.TabIndex = 15;
        // 
        // lblSDT
        // 
        lblSDT.Anchor = AnchorStyles.Left;
        lblSDT.AutoSize = true;
        lblSDT.Location = new Point(3, 120);
        lblSDT.Name = "lblSDT";
        lblSDT.Size = new Size(99, 25);
        lblSDT.TabIndex = 16;
        lblSDT.Text = "Điện thoại";
        // 
        // txtSDT
        // 
        txtSDT.AccessibleName = "Điện thoại";
        txtSDT.Dock = DockStyle.Top;
        txtSDT.Location = new Point(134, 117);
        txtSDT.MaxLength = 15;
        txtSDT.Name = "txtSDT";
        txtSDT.Size = new Size(410, 32);
        txtSDT.TabIndex = 17;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Left;
        lblTrangThai.AutoSize = true;
        lblTrangThai.Location = new Point(550, 120);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(96, 25);
        lblTrangThai.TabIndex = 18;
        lblTrangThai.Text = "Trạng thái";
        // 
        // cboTrangThai
        // 
        cboTrangThai.AccessibleName = "Trạng thái";
        cboTrangThai.Dock = DockStyle.Top;
        cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTrangThai.Items.AddRange(new object[] { "Đang giảng dạy", "Tạm nghỉ", "Đã nghỉ việc" });
        cboTrangThai.Location = new Point(652, 117);
        cboTrangThai.Name = "cboTrangThai";
        cboTrangThai.Size = new Size(410, 33);
        cboTrangThai.TabIndex = 19;
        // 
        // lblDinhMuc
        // 
        lblDinhMuc.Anchor = AnchorStyles.Left;
        lblDinhMuc.AutoSize = true;
        lblDinhMuc.Location = new Point(3, 158);
        lblDinhMuc.Name = "lblDinhMuc";
        lblDinhMuc.Size = new Size(125, 25);
        lblDinhMuc.TabIndex = 20;
        lblDinhMuc.Text = "Định mức tiết";
        // 
        // nudDinhMuc
        // 
        nudDinhMuc.AccessibleName = "Định mức tiết";
        nudDinhMuc.Dock = DockStyle.Top;
        nudDinhMuc.Location = new Point(134, 155);
        nudDinhMuc.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudDinhMuc.Font = new Font("Segoe UI", 12F);
        nudDinhMuc.Name = "nudDinhMuc";
        nudDinhMuc.Size = new Size(410, 32);
        nudDinhMuc.TabIndex = 21;
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.AccessibleName = "Lọc theo trạng thái";
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang giảng dạy", "Tạm nghỉ", "Đã nghỉ việc" });
        cboLocTrangThai.Location = new Point(554, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(152, 33);
        cboLocTrangThai.TabIndex = 3;
        cboLocTrangThai.SelectedIndexChanged += LocNhanh_Changed;
        // 
        // cboLocVaiTro
        // 
        cboLocVaiTro.AccessibleName = "Lọc theo chức vụ";
        cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocVaiTro.Items.AddRange(new object[] { "Tất cả chức vụ", "Trưởng khoa", "Chủ nhiệm bộ môn", "Giảng viên", "Chưa cấp TK" });
        cboLocVaiTro.Location = new Point(380, 3);
        cboLocVaiTro.Name = "cboLocVaiTro";
        cboLocVaiTro.Size = new Size(168, 33);
        cboLocVaiTro.TabIndex = 2;
        cboLocVaiTro.SelectedIndexChanged += LocNhanh_Changed;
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
        khung.Size = new Size(1103, 567);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(336, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Danh mục giáo viên";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocBoMon);
        pnlTim.Controls.Add(cboLocVaiTro);
        pnlTim.Controls.Add(cboLocTrangThai);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 65);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(1065, 46);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(3, 3);
        txtTim.MaxLength = 100;
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã, họ tên hoặc email";
        txtTim.Size = new Size(190, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Lọc theo bộ môn";
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(199, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(175, 33);
        cboLocBoMon.TabIndex = 1;
        cboLocBoMon.ValueMember = "MaBM";
        cboLocBoMon.SelectedIndexChanged += LocNhanh_Changed;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(712, 3);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 40);
        btnTim.TabIndex = 4;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        btnTim.Click += Tim_Click;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Location = new Point(818, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 40);
        btnMoi.TabIndex = 5;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        btnMoi.Click += Moi_Click;
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.ColumnCount = 4;
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlNhap.Controls.Add(lblMa, 0, 0);
        pnlNhap.Controls.Add(txtMa, 1, 0);
        pnlNhap.Controls.Add(lblTen, 2, 0);
        pnlNhap.Controls.Add(txtTen, 3, 0);
        pnlNhap.Controls.Add(lblNgaySinh, 0, 1);
        pnlNhap.Controls.Add(txtNgaySinh, 1, 1);
        pnlNhap.Controls.Add(lblGioiTinh, 2, 1);
        pnlNhap.Controls.Add(cboGioiTinh, 3, 1);
        pnlNhap.Controls.Add(lblHocVi, 0, 2);
        pnlNhap.Controls.Add(txtHocVi, 1, 2);
        pnlNhap.Controls.Add(lblEmail, 2, 2);
        pnlNhap.Controls.Add(txtEmail, 3, 2);
        pnlNhap.Controls.Add(lblSDT, 0, 3);
        pnlNhap.Controls.Add(txtSDT, 1, 3);
        pnlNhap.Controls.Add(lblTrangThai, 2, 3);
        pnlNhap.Controls.Add(cboTrangThai, 3, 3);
        pnlNhap.Controls.Add(lblDinhMuc, 0, 4);
        pnlNhap.Controls.Add(nudDinhMuc, 1, 4);
        pnlNhap.Controls.Add(lblBoMon, 2, 4);
        pnlNhap.Controls.Add(cboBoMon, 3, 4);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 117);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 5;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(1065, 190);
        pnlNhap.TabIndex = 2;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Location = new Point(3, 6);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(121, 25);
        lblMa.TabIndex = 4;
        lblMa.Text = "Mã giáo viên";
        // 
        // txtMa
        // 
        txtMa.AccessibleName = "Mã giáo viên";
        txtMa.Dock = DockStyle.Top;
        txtMa.Location = new Point(134, 3);
        txtMa.MaxLength = 10;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(410, 32);
        txtMa.TabIndex = 5;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Location = new Point(550, 6);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(92, 25);
        lblTen.TabIndex = 6;
        lblTen.Text = "Họ và tên";
        // 
        // txtTen
        // 
        txtTen.AccessibleName = "Họ và tên";
        txtTen.Dock = DockStyle.Top;
        txtTen.Location = new Point(652, 3);
        txtTen.MaxLength = 100;
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(410, 32);
        txtTen.TabIndex = 7;
        // 
        // lblBoMon
        // 
        lblBoMon.AutoSize = true;
        lblBoMon.Location = new Point(550, 152);
        lblBoMon.Name = "lblBoMon";
        lblBoMon.Size = new Size(77, 25);
        lblBoMon.TabIndex = 0;
        lblBoMon.Text = "Bộ môn";
        // 
        // cboBoMon
        // 
        cboBoMon.AccessibleName = "Bộ môn";
        cboBoMon.DisplayMember = "TenBM";
        cboBoMon.Dock = DockStyle.Top;
        cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBoMon.Location = new Point(652, 155);
        cboBoMon.Name = "cboBoMon";
        cboBoMon.Size = new Size(410, 33);
        cboBoMon.TabIndex = 1;
        cboBoMon.ValueMember = "MaBM";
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
        pnlLenh.Location = new Point(19, 313);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(1065, 46);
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
        dataGridViewCellStyle3.BackColor = Color.FromArgb(243, 245, 239);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgv.AutoGenerateColumns = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyle4.ForeColor = Color.White;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgv.ColumnHeadersHeight = 29;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaGV, colHoTen, colVaiTro, colBoMon, colEmail, colDinhMucTiet, colTrangThai });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Location = new Point(19, 365);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 36;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1065, 106);
        dgv.TabIndex = 4;
        dgv.SelectionChanged += ChonGiaoVien;
        // 
        // colMaGV
        // 
        colMaGV.DataPropertyName = "MaGV";
        colMaGV.HeaderText = "Mã GV";
        colMaGV.Name = "colMaGV";
        // 
        // colHoTen
        // 
        colHoTen.DataPropertyName = "HoTen";
        colHoTen.HeaderText = "Họ tên";
        colHoTen.Name = "colHoTen";
        // 
        // colVaiTro
        // 
        colVaiTro.DataPropertyName = "VaiTro";
        colVaiTro.HeaderText = "Chức vụ";
        colVaiTro.Name = "colVaiTro";
        // 
        // colBoMon
        // 
        colBoMon.DataPropertyName = "TenBM";
        colBoMon.HeaderText = "Bộ môn";
        colBoMon.Name = "colBoMon";
        // 
        // colEmail
        // 
        colEmail.DataPropertyName = "Email";
        colEmail.HeaderText = "Email";
        colEmail.Name = "colEmail";
        // 
        // colDinhMucTiet
        // 
        colDinhMucTiet.DataPropertyName = "DinhMucTiet";
        colDinhMucTiet.HeaderText = "Định mức tiết";
        colDinhMucTiet.Name = "colDinhMucTiet";
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.Name = "colTrangThai";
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
        pnlTrang.Location = new Point(19, 477);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(1065, 46);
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
        lblBao.Location = new Point(19, 526);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 6;
        // 
        // UcGiaoVien
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcGiaoVien";
        Size = new Size(1103, 567);
        ((System.ComponentModel.ISupportInitialize)nudDinhMuc).EndInit();
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
