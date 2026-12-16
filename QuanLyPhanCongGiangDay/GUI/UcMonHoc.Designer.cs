namespace QuanLyPhanCongGiangDay.GUI;

partial class UcMonHoc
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
    private Label lblTinChi = null!;
    private NumericUpDown nudTinChi = null!;
    private Label lblTH = null!;
    private NumericUpDown nudTH = null!;
    private DataGridViewTextBoxColumn colTH = null!;
    private DataGridViewTextBoxColumn colTong = null!;
    private Label lblBoMon = null!;
    private ComboBox cboBoMon = null!;
    private ComboBox cboLocBoMon = null!;
    private DataGridViewTextBoxColumn colBoMon = null!;
    private Label lblLT = null!;
    private NumericUpDown nudLT = null!;
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;
    private DataGridView dgv = null!;
    private DataGridViewTextBoxColumn colMaMH = null!;
    private DataGridViewTextBoxColumn colTenMH = null!;
    private DataGridViewTextBoxColumn colTinChi = null!;
    private DataGridViewTextBoxColumn colLT = null!;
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
        cboLocBoMon = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlNhap = new TableLayoutPanel();
        lblBoMon = new Label();
        cboBoMon = new ComboBox();
        lblTH = new Label();
        nudTH = new NumericUpDown();
        lblMa = new Label();
        txtMa = new TextBox();
        lblTen = new Label();
        txtTen = new TextBox();
        lblTinChi = new Label();
        nudTinChi = new NumericUpDown();
        lblLT = new Label();
        nudLT = new NumericUpDown();
        pnlLenh = new FlowLayoutPanel();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLuu = new Button();
        btnHuy = new Button();
        dgv = new DataGridView();
        colMaMH = new DataGridViewTextBoxColumn();
        colTenMH = new DataGridViewTextBoxColumn();
        colBoMon = new DataGridViewTextBoxColumn();
        colTinChi = new DataGridViewTextBoxColumn();
        colLT = new DataGridViewTextBoxColumn();
        colTH = new DataGridViewTextBoxColumn();
        colTong = new DataGridViewTextBoxColumn();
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
        ((System.ComponentModel.ISupportInitialize)nudTH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTinChi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudLT).BeginInit();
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
        lblTieuDe.Size = new Size(329, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Danh mục môn học";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocBoMon);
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
        txtTim.PlaceholderText = "Mã hoặc tên môn học";
        txtTim.Size = new Size(220, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Lọc theo bộ môn";
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(229, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(180, 33);
        cboLocBoMon.TabIndex = 1;
        cboLocBoMon.ValueMember = "MaBM";
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(415, 3);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 40);
        btnTim.TabIndex = 2;
        btnTim.Text = "Tìm kiếm";
        btnTim.UseVisualStyleBackColor = false;
        btnTim.Click += Tim_Click;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Location = new Point(521, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 40);
        btnMoi.TabIndex = 3;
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
        pnlNhap.Controls.Add(lblBoMon, 0, 2);
        pnlNhap.Controls.Add(cboBoMon, 1, 2);
        pnlNhap.Controls.Add(lblTH, 2, 2);
        pnlNhap.Controls.Add(nudTH, 3, 2);
        pnlNhap.Controls.Add(lblMa, 0, 0);
        pnlNhap.Controls.Add(txtMa, 1, 0);
        pnlNhap.Controls.Add(lblTen, 2, 0);
        pnlNhap.Controls.Add(txtTen, 3, 0);
        pnlNhap.Controls.Add(lblTinChi, 0, 1);
        pnlNhap.Controls.Add(nudTinChi, 1, 1);
        pnlNhap.Controls.Add(lblLT, 2, 1);
        pnlNhap.Controls.Add(nudLT, 3, 1);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 117);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 3;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(1065, 118);
        pnlNhap.TabIndex = 2;
        // 
        // lblBoMon
        // 
        lblBoMon.AutoSize = true;
        lblBoMon.Location = new Point(3, 78);
        lblBoMon.Name = "lblBoMon";
        lblBoMon.Size = new Size(163, 25);
        lblBoMon.TabIndex = 0;
        lblBoMon.Text = "Bộ môn phụ trách";
        // 
        // cboBoMon
        // 
        cboBoMon.AccessibleName = "Bộ môn phụ trách";
        cboBoMon.DisplayMember = "TenBM";
        cboBoMon.Dock = DockStyle.Top;
        cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBoMon.Location = new Point(172, 81);
        cboBoMon.Name = "cboBoMon";
        cboBoMon.Size = new Size(372, 33);
        cboBoMon.TabIndex = 1;
        cboBoMon.ValueMember = "MaBM";
        // 
        // lblTH
        // 
        lblTH.AutoSize = true;
        lblTH.Location = new Point(550, 78);
        lblTH.Name = "lblTH";
        lblTH.Size = new Size(133, 25);
        lblTH.TabIndex = 2;
        lblTH.Text = "Tiết thực hành";
        // 
        // nudTH
        // 
        nudTH.AccessibleName = "Tiết thực hành";
        nudTH.Dock = DockStyle.Top;
        nudTH.Font = new Font("Segoe UI", 12F);
        nudTH.Location = new Point(689, 81);
        nudTH.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudTH.Name = "nudTH";
        nudTH.Size = new Size(373, 34);
        nudTH.TabIndex = 3;
        // 
        // lblMa
        // 
        lblMa.Anchor = AnchorStyles.Left;
        lblMa.AutoSize = true;
        lblMa.Location = new Point(3, 6);
        lblMa.Name = "lblMa";
        lblMa.Size = new Size(118, 25);
        lblMa.TabIndex = 4;
        lblMa.Text = "Mã môn học";
        // 
        // txtMa
        // 
        txtMa.AccessibleName = "Mã môn học";
        txtMa.Dock = DockStyle.Top;
        txtMa.Location = new Point(172, 3);
        txtMa.MaxLength = 10;
        txtMa.Name = "txtMa";
        txtMa.Size = new Size(372, 32);
        txtMa.TabIndex = 5;
        // 
        // lblTen
        // 
        lblTen.Anchor = AnchorStyles.Left;
        lblTen.AutoSize = true;
        lblTen.Location = new Point(550, 6);
        lblTen.Name = "lblTen";
        lblTen.Size = new Size(120, 25);
        lblTen.TabIndex = 6;
        lblTen.Text = "Tên môn học";
        // 
        // txtTen
        // 
        txtTen.AccessibleName = "Tên môn học";
        txtTen.Dock = DockStyle.Top;
        txtTen.Location = new Point(689, 3);
        txtTen.MaxLength = 150;
        txtTen.Name = "txtTen";
        txtTen.Size = new Size(373, 32);
        txtTen.TabIndex = 7;
        // 
        // lblTinChi
        // 
        lblTinChi.Anchor = AnchorStyles.Left;
        lblTinChi.AutoSize = true;
        lblTinChi.Location = new Point(3, 45);
        lblTinChi.Name = "lblTinChi";
        lblTinChi.Size = new Size(68, 25);
        lblTinChi.TabIndex = 8;
        lblTinChi.Text = "Tín chỉ";
        // 
        // nudTinChi
        // 
        nudTinChi.AccessibleName = "Tín chỉ";
        nudTinChi.Dock = DockStyle.Top;
        nudTinChi.Font = new Font("Segoe UI", 12F);
        nudTinChi.Location = new Point(172, 41);
        nudTinChi.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
        nudTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudTinChi.Name = "nudTinChi";
        nudTinChi.Size = new Size(372, 34);
        nudTinChi.TabIndex = 9;
        nudTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblLT
        // 
        lblLT.Anchor = AnchorStyles.Left;
        lblLT.AutoSize = true;
        lblLT.Location = new Point(550, 45);
        lblLT.Name = "lblLT";
        lblLT.Size = new Size(120, 25);
        lblLT.TabIndex = 10;
        lblLT.Text = "Tiết lý thuyết";
        // 
        // nudLT
        // 
        nudLT.AccessibleName = "Tiết lý thuyết";
        nudLT.Dock = DockStyle.Top;
        nudLT.Font = new Font("Segoe UI", 12F);
        nudLT.Location = new Point(689, 41);
        nudLT.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
        nudLT.Name = "nudLT";
        nudLT.Size = new Size(373, 34);
        nudLT.TabIndex = 11;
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
        pnlLenh.Location = new Point(19, 241);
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
        dgv.Columns.AddRange(new DataGridViewColumn[] { colMaMH, colTenMH, colBoMon, colTinChi, colLT, colTH, colTong });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.Location = new Point(19, 293);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.RowHeadersWidth = 51;
        dgv.RowTemplate.Height = 36;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1065, 178);
        dgv.TabIndex = 4;
        dgv.SelectionChanged += ChonMonHoc;
        // 
        // colMaMH
        // 
        colMaMH.DataPropertyName = "MaMH";
        colMaMH.HeaderText = "Mã môn";
        colMaMH.MinimumWidth = 6;
        colMaMH.Name = "colMaMH";
        colMaMH.ReadOnly = true;
        // 
        // colTenMH
        // 
        colTenMH.DataPropertyName = "TenMH";
        colTenMH.HeaderText = "Tên môn học";
        colTenMH.MinimumWidth = 6;
        colTenMH.Name = "colTenMH";
        colTenMH.ReadOnly = true;
        // 
        // colBoMon
        // 
        colBoMon.DataPropertyName = "TenBM";
        colBoMon.HeaderText = "Bộ môn";
        colBoMon.MinimumWidth = 6;
        colBoMon.Name = "colBoMon";
        colBoMon.ReadOnly = true;
        // 
        // colTinChi
        // 
        colTinChi.DataPropertyName = "SoTinChi";
        colTinChi.HeaderText = "Tín chỉ";
        colTinChi.MinimumWidth = 6;
        colTinChi.Name = "colTinChi";
        colTinChi.ReadOnly = true;
        // 
        // colLT
        // 
        colLT.DataPropertyName = "SoTietLT";
        colLT.HeaderText = "Tiết LT";
        colLT.MinimumWidth = 6;
        colLT.Name = "colLT";
        colLT.ReadOnly = true;
        // 
        // colTH
        // 
        colTH.DataPropertyName = "SoTietTH";
        colTH.HeaderText = "Tiết TH";
        colTH.MinimumWidth = 6;
        colTH.Name = "colTH";
        colTH.ReadOnly = true;
        // 
        // colTong
        // 
        colTong.DataPropertyName = "TongSoTiet";
        colTong.HeaderText = "Tổng tiết";
        colTong.MinimumWidth = 6;
        colTong.Name = "colTong";
        colTong.ReadOnly = true;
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
        // UcMonHoc
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcMonHoc";
        Size = new Size(1103, 567);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudTH).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTinChi).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudLT).EndInit();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
