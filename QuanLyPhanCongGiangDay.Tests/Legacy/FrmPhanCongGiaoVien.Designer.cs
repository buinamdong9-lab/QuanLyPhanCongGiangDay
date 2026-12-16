namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmPhanCongGiaoVien
{
    private TableLayoutPanel khung = null!;
    private TableLayoutPanel pnlThongTinLop = null!;
    private Label lblTieuDeLop = null!;
    private Label lblChiTietLop = null!;
    private FlowLayoutPanel pnlTimGv = null!;
    private TextBox txtTimGv = null!;
    private CheckBox chkChiDangDay = null!;
    private Button btnTimGv = null!;
    private Button btnGoiY = null!;
    private DataGridView dgvGiaoVien = null!;
    private DataGridViewTextBoxColumn colGvMa = null!;
    private DataGridViewTextBoxColumn colGvTen = null!;
    private DataGridViewTextBoxColumn colGvHocVi = null!;
    private DataGridViewTextBoxColumn colGvChucVu = null!;
    private DataGridViewTextBoxColumn colGvBoMon = null!;
    private DataGridViewTextBoxColumn colGvTai = null!;
    private DataGridViewTextBoxColumn colGvTrangThai = null!;
    private FlowLayoutPanel pnlTrangGv = null!;
    private Button btnDauGv = null!;
    private Button btnTruocGv = null!;
    private Button btnSauGv = null!;
    private Button btnCuoiGv = null!;
    private ComboBox cboCoGv = null!;
    private Label lblTrangGv = null!;
    private TableLayoutPanel pnlNhap = null!;
    private Label lblChonGv = null!;
    private TextBox txtGiaoVien = null!;
    private Label lblVaiTro = null!;
    private ComboBox cboVaiTro = null!;
    private Label lblSoTiet = null!;
    private NumericUpDown nudSoTiet = null!;
    private Label lblNgay = null!;
    private DateTimePicker dtpNgay = null!;
    private Label lblBao = null!;
    private FlowLayoutPanel pnlNut = null!;
    private Button btnXacNhan = null!;
    private Button btnHuy = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        pnlThongTinLop = new TableLayoutPanel();
        lblTieuDeLop = new Label();
        lblChiTietLop = new Label();
        pnlTimGv = new FlowLayoutPanel();
        txtTimGv = new TextBox();
        chkChiDangDay = new CheckBox();
        btnTimGv = new Button();
        btnGoiY = new Button();
        dgvGiaoVien = new DataGridView();
        colGvMa = new DataGridViewTextBoxColumn();
        colGvTen = new DataGridViewTextBoxColumn();
        colGvHocVi = new DataGridViewTextBoxColumn();
        colGvChucVu = new DataGridViewTextBoxColumn();
        colGvBoMon = new DataGridViewTextBoxColumn();
        colGvTai = new DataGridViewTextBoxColumn();
        colGvTrangThai = new DataGridViewTextBoxColumn();
        pnlTrangGv = new FlowLayoutPanel();
        btnDauGv = new Button();
        btnTruocGv = new Button();
        btnSauGv = new Button();
        btnCuoiGv = new Button();
        cboCoGv = new ComboBox();
        lblTrangGv = new Label();
        pnlNhap = new TableLayoutPanel();
        lblChonGv = new Label();
        txtGiaoVien = new TextBox();
        lblVaiTro = new Label();
        cboVaiTro = new ComboBox();
        lblSoTiet = new Label();
        nudSoTiet = new NumericUpDown();
        lblNgay = new Label();
        dtpNgay = new DateTimePicker();
        lblBao = new Label();
        pnlNut = new FlowLayoutPanel();
        btnHuy = new Button();
        btnXacNhan = new Button();
        khung.SuspendLayout();
        pnlThongTinLop.SuspendLayout();
        pnlTimGv.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).BeginInit();
        pnlTrangGv.SuspendLayout();
        pnlNhap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoTiet).BeginInit();
        pnlNut.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(pnlThongTinLop, 0, 0);
        khung.Controls.Add(pnlTimGv, 0, 1);
        khung.Controls.Add(dgvGiaoVien, 0, 2);
        khung.Controls.Add(pnlTrangGv, 0, 3);
        khung.Controls.Add(pnlNhap, 0, 4);
        khung.Controls.Add(lblBao, 0, 5);
        khung.Controls.Add(pnlNut, 0, 6);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 7;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(940, 680);
        khung.TabIndex = 0;
        // 
        // pnlThongTinLop
        // 
        pnlThongTinLop.AutoSize = true;
        pnlThongTinLop.BackColor = Color.White;
        pnlThongTinLop.ColumnCount = 1;
        pnlThongTinLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlThongTinLop.Controls.Add(lblTieuDeLop, 0, 0);
        pnlThongTinLop.Controls.Add(lblChiTietLop, 0, 1);
        pnlThongTinLop.Dock = DockStyle.Fill;
        pnlThongTinLop.Location = new Point(19, 19);
        pnlThongTinLop.Margin = new Padding(3, 3, 3, 8);
        pnlThongTinLop.Name = "pnlThongTinLop";
        pnlThongTinLop.Padding = new Padding(12, 8, 12, 8);
        pnlThongTinLop.RowCount = 2;
        pnlThongTinLop.RowStyles.Add(new RowStyle());
        pnlThongTinLop.RowStyles.Add(new RowStyle());
        pnlThongTinLop.Size = new Size(902, 69);
        pnlThongTinLop.TabIndex = 0;
        // 
        // lblTieuDeLop
        // 
        lblTieuDeLop.AutoSize = true;
        lblTieuDeLop.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTieuDeLop.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDeLop.Location = new Point(15, 8);
        lblTieuDeLop.Name = "lblTieuDeLop";
        lblTieuDeLop.Size = new Size(319, 30);
        lblTieuDeLop.TabIndex = 0;
        lblTieuDeLop.Text = "Phân công giảng viên cho lớp";
        lblTieuDeLop.UseMnemonic = false;
        // 
        // lblChiTietLop
        // 
        lblChiTietLop.AutoSize = true;
        lblChiTietLop.Font = new Font("Segoe UI", 10F);
        lblChiTietLop.ForeColor = Color.FromArgb(62, 76, 60);
        lblChiTietLop.Location = new Point(15, 38);
        lblChiTietLop.Name = "lblChiTietLop";
        lblChiTietLop.Size = new Size(376, 23);
        lblChiTietLop.TabIndex = 1;
        lblChiTietLop.Text = "Chọn giáo viên phù hợp từ danh sách bên dưới.";
        lblChiTietLop.UseMnemonic = false;
        // 
        // pnlTimGv
        // 
        pnlTimGv.AutoSize = true;
        pnlTimGv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTimGv.Controls.Add(txtTimGv);
        pnlTimGv.Controls.Add(chkChiDangDay);
        pnlTimGv.Controls.Add(btnTimGv);
        pnlTimGv.Controls.Add(btnGoiY);
        pnlTimGv.Dock = DockStyle.Fill;
        pnlTimGv.Location = new Point(19, 99);
        pnlTimGv.Name = "pnlTimGv";
        pnlTimGv.Size = new Size(902, 44);
        pnlTimGv.TabIndex = 1;
        // 
        // txtTimGv
        // 
        txtTimGv.AccessibleName = "Tìm giáo viên";
        txtTimGv.Location = new Point(3, 5);
        txtTimGv.Margin = new Padding(3, 5, 6, 4);
        txtTimGv.MaxLength = 100;
        txtTimGv.Name = "txtTimGv";
        txtTimGv.PlaceholderText = "Tìm mã, họ tên hoặc học vị GV...";
        txtTimGv.Size = new Size(250, 32);
        txtTimGv.TabIndex = 0;
        txtTimGv.KeyDown += TimGv_KeyDown;
        // 
        // chkChiDangDay
        // 
        chkChiDangDay.Anchor = AnchorStyles.Left;
        chkChiDangDay.AutoSize = true;
        chkChiDangDay.Checked = true;
        chkChiDangDay.CheckState = CheckState.Checked;
        chkChiDangDay.Location = new Point(265, 7);
        chkChiDangDay.Margin = new Padding(6);
        chkChiDangDay.Name = "chkChiDangDay";
        chkChiDangDay.Size = new Size(145, 29);
        chkChiDangDay.TabIndex = 1;
        chkChiDangDay.Text = "Chỉ đang dạy";
        chkChiDangDay.CheckedChanged += TimGv_Click;
        // 
        // btnTimGv
        // 
        btnTimGv.AutoSize = true;
        btnTimGv.BackColor = Color.White;
        btnTimGv.FlatStyle = FlatStyle.Flat;
        btnTimGv.Location = new Point(419, 3);
        btnTimGv.Name = "btnTimGv";
        btnTimGv.Size = new Size(92, 38);
        btnTimGv.TabIndex = 2;
        btnTimGv.Text = "Lọc GV";
        btnTimGv.UseVisualStyleBackColor = false;
        btnTimGv.Click += TimGv_Click;
        // 
        // btnGoiY
        // 
        btnGoiY.AutoSize = true;
        btnGoiY.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY.FlatAppearance.BorderColor = Color.FromArgb(89, 107, 59);
        btnGoiY.FlatStyle = FlatStyle.Flat;
        btnGoiY.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY.Location = new Point(517, 3);
        btnGoiY.Name = "btnGoiY";
        btnGoiY.Size = new Size(173, 38);
        btnGoiY.TabIndex = 3;
        btnGoiY.Text = "Gợi ý GV phù hợp";
        btnGoiY.UseVisualStyleBackColor = false;
        btnGoiY.Click += GoiY_Click;
        // 
        // dgvGiaoVien
        // 
        dgvGiaoVien.AccessibleName = "Danh sách giáo viên phân công";
        dgvGiaoVien.AllowUserToAddRows = false;
        dgvGiaoVien.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgvGiaoVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGiaoVien.BackgroundColor = Color.White;
        dgvGiaoVien.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvGiaoVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvGiaoVien.ColumnHeadersHeight = 36;
        dgvGiaoVien.Columns.AddRange(new DataGridViewColumn[] { colGvMa, colGvTen, colGvHocVi, colGvChucVu, colGvBoMon, colGvTai, colGvTrangThai });
        dgvGiaoVien.Dock = DockStyle.Fill;
        dgvGiaoVien.EnableHeadersVisualStyles = false;
        dgvGiaoVien.Location = new Point(19, 149);
        dgvGiaoVien.MinimumSize = new Size(0, 220);
        dgvGiaoVien.MultiSelect = false;
        dgvGiaoVien.Name = "dgvGiaoVien";
        dgvGiaoVien.ReadOnly = true;
        dgvGiaoVien.RowHeadersVisible = false;
        dgvGiaoVien.RowHeadersWidth = 51;
        dgvGiaoVien.RowTemplate.Height = 36;
        dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGiaoVien.Size = new Size(902, 280);
        dgvGiaoVien.TabIndex = 2;
        dgvGiaoVien.CellDoubleClick += ChonNhanhGiaoVien;
        dgvGiaoVien.CurrentCellChanged += ChonGiaoVien;
        // 
        // colGvMa
        // 
        colGvMa.DataPropertyName = "MaGV";
        colGvMa.FillWeight = 62F;
        colGvMa.HeaderText = "Mã GV";
        colGvMa.MinimumWidth = 68;
        colGvMa.Name = "colGvMa";
        colGvMa.ReadOnly = true;
        colGvMa.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvTen
        // 
        colGvTen.DataPropertyName = "HoTen";
        colGvTen.FillWeight = 145F;
        colGvTen.HeaderText = "Họ tên";
        colGvTen.MinimumWidth = 130;
        colGvTen.Name = "colGvTen";
        colGvTen.ReadOnly = true;
        colGvTen.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvHocVi
        // 
        colGvHocVi.DataPropertyName = "HocVi";
        colGvHocVi.FillWeight = 65F;
        colGvHocVi.HeaderText = "Học vị";
        colGvHocVi.MinimumWidth = 65;
        colGvHocVi.Name = "colGvHocVi";
        colGvHocVi.ReadOnly = true;
        colGvHocVi.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvChucVu
        // 
        colGvChucVu.DataPropertyName = "ChucVu";
        colGvChucVu.FillWeight = 115F;
        colGvChucVu.HeaderText = "Chức vụ";
        colGvChucVu.MinimumWidth = 110;
        colGvChucVu.Name = "colGvChucVu";
        colGvChucVu.ReadOnly = true;
        colGvChucVu.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvBoMon
        // 
        colGvBoMon.DataPropertyName = "TenBM";
        colGvBoMon.FillWeight = 135F;
        colGvBoMon.HeaderText = "Bộ môn";
        colGvBoMon.MinimumWidth = 110;
        colGvBoMon.Name = "colGvBoMon";
        colGvBoMon.ReadOnly = true;
        colGvBoMon.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvTai
        // 
        colGvTai.DataPropertyName = "TaiGiangDay";
        colGvTai.FillWeight = 78F;
        colGvTai.HeaderText = "Tải HK";
        colGvTai.MinimumWidth = 75;
        colGvTai.Name = "colGvTai";
        colGvTai.ReadOnly = true;
        colGvTai.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvTrangThai
        // 
        colGvTrangThai.DataPropertyName = "TrangThai";
        colGvTrangThai.FillWeight = 105F;
        colGvTrangThai.HeaderText = "Trạng thái";
        colGvTrangThai.MinimumWidth = 100;
        colGvTrangThai.Name = "colGvTrangThai";
        colGvTrangThai.ReadOnly = true;
        colGvTrangThai.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // pnlTrangGv
        // 
        pnlTrangGv.AutoSize = true;
        pnlTrangGv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTrangGv.Controls.Add(btnDauGv);
        pnlTrangGv.Controls.Add(btnTruocGv);
        pnlTrangGv.Controls.Add(btnSauGv);
        pnlTrangGv.Controls.Add(btnCuoiGv);
        pnlTrangGv.Controls.Add(cboCoGv);
        pnlTrangGv.Controls.Add(lblTrangGv);
        pnlTrangGv.Dock = DockStyle.Fill;
        pnlTrangGv.Location = new Point(19, 435);
        pnlTrangGv.Name = "pnlTrangGv";
        pnlTrangGv.Size = new Size(902, 43);
        pnlTrangGv.TabIndex = 3;
        // 
        // btnDauGv
        // 
        btnDauGv.AutoSize = true;
        btnDauGv.BackColor = Color.White;
        btnDauGv.FlatStyle = FlatStyle.Flat;
        btnDauGv.Location = new Point(3, 3);
        btnDauGv.Name = "btnDauGv";
        btnDauGv.Size = new Size(58, 37);
        btnDauGv.TabIndex = 0;
        btnDauGv.Text = "Đầu";
        btnDauGv.UseVisualStyleBackColor = false;
        btnDauGv.Click += TrangGv_Click;
        // 
        // btnTruocGv
        // 
        btnTruocGv.AutoSize = true;
        btnTruocGv.BackColor = Color.White;
        btnTruocGv.FlatStyle = FlatStyle.Flat;
        btnTruocGv.Location = new Point(67, 3);
        btnTruocGv.Name = "btnTruocGv";
        btnTruocGv.Size = new Size(70, 37);
        btnTruocGv.TabIndex = 1;
        btnTruocGv.Text = "Trước";
        btnTruocGv.UseVisualStyleBackColor = false;
        btnTruocGv.Click += TrangGv_Click;
        // 
        // btnSauGv
        // 
        btnSauGv.AutoSize = true;
        btnSauGv.BackColor = Color.White;
        btnSauGv.FlatStyle = FlatStyle.Flat;
        btnSauGv.Location = new Point(143, 3);
        btnSauGv.Name = "btnSauGv";
        btnSauGv.Size = new Size(55, 37);
        btnSauGv.TabIndex = 2;
        btnSauGv.Text = "Sau";
        btnSauGv.UseVisualStyleBackColor = false;
        btnSauGv.Click += TrangGv_Click;
        // 
        // btnCuoiGv
        // 
        btnCuoiGv.AutoSize = true;
        btnCuoiGv.BackColor = Color.White;
        btnCuoiGv.FlatStyle = FlatStyle.Flat;
        btnCuoiGv.Location = new Point(204, 3);
        btnCuoiGv.Name = "btnCuoiGv";
        btnCuoiGv.Size = new Size(63, 37);
        btnCuoiGv.TabIndex = 3;
        btnCuoiGv.Text = "Cuối";
        btnCuoiGv.UseVisualStyleBackColor = false;
        btnCuoiGv.Click += TrangGv_Click;
        // 
        // cboCoGv
        // 
        cboCoGv.AccessibleName = "Số giáo viên mỗi trang";
        cboCoGv.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoGv.Items.AddRange(new object[] { "20", "50", "100" });
        cboCoGv.Location = new Point(273, 3);
        cboCoGv.Name = "cboCoGv";
        cboCoGv.Size = new Size(64, 33);
        cboCoGv.TabIndex = 4;
        cboCoGv.SelectedIndexChanged += CoTrangGv_Changed;
        // 
        // lblTrangGv
        // 
        lblTrangGv.Anchor = AnchorStyles.Left;
        lblTrangGv.AutoSize = true;
        lblTrangGv.Location = new Point(343, 9);
        lblTrangGv.Name = "lblTrangGv";
        lblTrangGv.Size = new Size(145, 25);
        lblTrangGv.TabIndex = 5;
        lblTrangGv.Text = "Trang 1/1 · 0 GV";
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.BackColor = Color.White;
        pnlNhap.ColumnCount = 4;
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        pnlNhap.Controls.Add(lblChonGv, 0, 0);
        pnlNhap.Controls.Add(txtGiaoVien, 1, 0);
        pnlNhap.Controls.Add(lblVaiTro, 2, 0);
        pnlNhap.Controls.Add(cboVaiTro, 3, 0);
        pnlNhap.Controls.Add(lblSoTiet, 0, 1);
        pnlNhap.Controls.Add(nudSoTiet, 1, 1);
        pnlNhap.Controls.Add(lblNgay, 2, 1);
        pnlNhap.Controls.Add(dtpNgay, 3, 1);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(19, 487);
        pnlNhap.Margin = new Padding(3, 6, 3, 4);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.Padding = new Padding(10, 8, 10, 8);
        pnlNhap.RowCount = 2;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(902, 92);
        pnlNhap.TabIndex = 4;
        // 
        // lblChonGv
        // 
        lblChonGv.Anchor = AnchorStyles.Left;
        lblChonGv.AutoSize = true;
        lblChonGv.Location = new Point(13, 14);
        lblChonGv.Name = "lblChonGv";
        lblChonGv.Size = new Size(110, 25);
        lblChonGv.TabIndex = 0;
        lblChonGv.Text = "GV đã chọn";
        // 
        // txtGiaoVien
        // 
        txtGiaoVien.AccessibleName = "Giáo viên đã chọn";
        txtGiaoVien.Dock = DockStyle.Top;
        txtGiaoVien.Location = new Point(129, 11);
        txtGiaoVien.Name = "txtGiaoVien";
        txtGiaoVien.ReadOnly = true;
        txtGiaoVien.Size = new Size(386, 32);
        txtGiaoVien.TabIndex = 0;
        // 
        // lblVaiTro
        // 
        lblVaiTro.Anchor = AnchorStyles.Left;
        lblVaiTro.AutoSize = true;
        lblVaiTro.Location = new Point(521, 14);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(67, 25);
        lblVaiTro.TabIndex = 1;
        lblVaiTro.Text = "Vai trò";
        // 
        // cboVaiTro
        // 
        cboVaiTro.AccessibleName = "Vai trò giảng dạy";
        cboVaiTro.Dock = DockStyle.Top;
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Items.AddRange(new object[] { "Giảng chính", "Trợ giảng" });
        cboVaiTro.Location = new Point(611, 11);
        cboVaiTro.Name = "cboVaiTro";
        cboVaiTro.Size = new Size(278, 33);
        cboVaiTro.TabIndex = 1;
        // 
        // lblSoTiet
        // 
        lblSoTiet.Anchor = AnchorStyles.Left;
        lblSoTiet.AutoSize = true;
        lblSoTiet.Location = new Point(13, 52);
        lblSoTiet.Name = "lblSoTiet";
        lblSoTiet.Size = new Size(65, 25);
        lblSoTiet.TabIndex = 2;
        lblSoTiet.Text = "Số tiết";
        // 
        // nudSoTiet
        // 
        nudSoTiet.AccessibleName = "Số tiết phân công";
        nudSoTiet.Dock = DockStyle.Top;
        nudSoTiet.Location = new Point(129, 49);
        nudSoTiet.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        nudSoTiet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudSoTiet.Name = "nudSoTiet";
        nudSoTiet.Size = new Size(386, 32);
        nudSoTiet.TabIndex = 2;
        nudSoTiet.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblNgay
        // 
        lblNgay.Anchor = AnchorStyles.Left;
        lblNgay.AutoSize = true;
        lblNgay.Location = new Point(521, 52);
        lblNgay.Name = "lblNgay";
        lblNgay.Size = new Size(84, 25);
        lblNgay.TabIndex = 3;
        lblNgay.Text = "Ngày PC";
        // 
        // dtpNgay
        // 
        dtpNgay.AccessibleName = "Ngày phân công";
        dtpNgay.Dock = DockStyle.Top;
        dtpNgay.Format = DateTimePickerFormat.Short;
        dtpNgay.Location = new Point(611, 49);
        dtpNgay.Name = "dtpNgay";
        dtpNgay.Size = new Size(278, 32);
        dtpNgay.TabIndex = 3;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Font = new Font("Segoe UI", 9.5F);
        lblBao.ForeColor = Color.FromArgb(35, 61, 36);
        lblBao.Location = new Point(19, 587);
        lblBao.Margin = new Padding(3, 4, 3, 4);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(399, 21);
        lblBao.TabIndex = 5;
        lblBao.Text = "Nhấp đúp vào giáo viên để chọn nhanh số tiết còn thiếu.";
        lblBao.UseMnemonic = false;
        // 
        // pnlNut
        // 
        pnlNut.AutoSize = true;
        pnlNut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlNut.Controls.Add(btnHuy);
        pnlNut.Controls.Add(btnXacNhan);
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.Location = new Point(19, 615);
        pnlNut.Name = "pnlNut";
        pnlNut.Size = new Size(902, 46);
        pnlNut.TabIndex = 6;
        // 
        // btnHuy
        // 
        btnHuy.AutoSize = true;
        btnHuy.BackColor = Color.White;
        btnHuy.DialogResult = DialogResult.Cancel;
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.ForeColor = Color.FromArgb(35, 61, 36);
        btnHuy.Location = new Point(812, 3);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(87, 40);
        btnHuy.TabIndex = 1;
        btnHuy.Text = "Đóng";
        btnHuy.UseVisualStyleBackColor = false;
        // 
        // btnXacNhan
        // 
        btnXacNhan.AutoSize = true;
        btnXacNhan.BackColor = Color.FromArgb(53, 78, 50);
        btnXacNhan.FlatStyle = FlatStyle.Flat;
        btnXacNhan.ForeColor = Color.White;
        btnXacNhan.Location = new Point(609, 3);
        btnXacNhan.Name = "btnXacNhan";
        btnXacNhan.Size = new Size(197, 40);
        btnXacNhan.TabIndex = 0;
        btnXacNhan.Text = "Xác nhận phân công";
        btnXacNhan.UseVisualStyleBackColor = false;
        btnXacNhan.Click += XacNhan_Click;
        // 
        // FrmPhanCongGiaoVien
        // 
        AcceptButton = btnXacNhan;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnHuy;
        ClientSize = new Size(940, 680);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(860, 600);
        Name = "FrmPhanCongGiaoVien";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Phân công giáo viên giảng dạy";
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlThongTinLop.ResumeLayout(false);
        pnlThongTinLop.PerformLayout();
        pnlTimGv.ResumeLayout(false);
        pnlTimGv.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).EndInit();
        pnlTrangGv.ResumeLayout(false);
        pnlTrangGv.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoTiet).EndInit();
        pnlNut.ResumeLayout(false);
        pnlNut.PerformLayout();
        ResumeLayout(false);
    }
}
