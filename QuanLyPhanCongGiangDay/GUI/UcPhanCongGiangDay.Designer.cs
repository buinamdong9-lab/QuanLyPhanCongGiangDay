namespace QuanLyPhanCongGiangDay.GUI;

partial class UcPhanCongGiangDay
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private FlowLayoutPanel pnlTim = null!;
    private TextBox txtTim = null!;
    private ComboBox cboLocHocKy = null!;
    private ComboBox cboLocKhoa = null!;
    private ComboBox cboLocBoMon = null!;
    private ComboBox cboLocTrangThai = null!;
    private Button btnTim = null!;
    private Button btnMoi = null!;
    private TableLayoutPanel pnlGiua = null!;
    private TableLayoutPanel pnlLop = null!;
    private Label lblLop = null!;
    private DataGridView dgvLop = null!;
    private DataGridViewTextBoxColumn colLhpMa = null!;
    private DataGridViewTextBoxColumn colLhpTen = null!;
    private DataGridViewTextBoxColumn colLhpYeuCau = null!;
    private DataGridViewTextBoxColumn colLhpConLai = null!;
    private FlowLayoutPanel pnlTrangLop = null!;
    private Button btnDauLop = null!;
    private Button btnTruocLop = null!;
    private Button btnSauLop = null!;
    private Button btnCuoiLop = null!;
    private ComboBox cboCoLop = null!;
    private Label lblTrangLop = null!;
    private TableLayoutPanel pnlPhai = null!;
    private FlowLayoutPanel pnlTimGv = null!;
    private Label lblGiaoVien = null!;
    private TextBox txtTimGv = null!;
    private CheckBox chkChiDangDay = null!;
    private Button btnTimGv = null!;
    private DataGridView dgvGiaoVien = null!;
    private DataGridViewTextBoxColumn colGvMa = null!;
    private DataGridViewTextBoxColumn colGvTen = null!;
    private DataGridViewTextBoxColumn colGvBoMon = null!;
    private DataGridViewTextBoxColumn colGvDaGiao = null!;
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
    private FlowLayoutPanel pnlLenh = null!;
    private Button btnGiao = null!;
    private Button btnSua = null!;
    private Button btnLuu = null!;
    private Button btnHuySua = null!;
    private Button btnHuyPc = null!;
    private Button btnGoiY = null!;
    private TableLayoutPanel pnlTienDo = null!;
    private Label lblTienDo = null!;
    private ProgressBar prgTienDo = null!;
    private DataGridView dgvPhanCong = null!;
    private DataGridViewTextBoxColumn colPcMaGv = null!;
    private DataGridViewTextBoxColumn colPcTenGv = null!;
    private DataGridViewTextBoxColumn colPcBoMon = null!;
    private DataGridViewTextBoxColumn colPcVaiTro = null!;
    private DataGridViewTextBoxColumn colPcSoTiet = null!;
    private DataGridViewTextBoxColumn colPcNgay = null!;
    private DataGridViewTextBoxColumn colPcTrangThai = null!;
    private Label lblBao = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlTim = new FlowLayoutPanel();
        txtTim = new TextBox();
        cboLocHocKy = new ComboBox();
        cboLocKhoa = new ComboBox();
        cboLocBoMon = new ComboBox();
        cboLocTrangThai = new ComboBox();
        btnTim = new Button();
        btnMoi = new Button();
        pnlGiua = new TableLayoutPanel();
        pnlLop = new TableLayoutPanel();
        lblLop = new Label();
        dgvLop = new DataGridView();
        colLhpMa = new DataGridViewTextBoxColumn();
        colLhpTen = new DataGridViewTextBoxColumn();
        colLhpYeuCau = new DataGridViewTextBoxColumn();
        colLhpConLai = new DataGridViewTextBoxColumn();
        pnlTrangLop = new FlowLayoutPanel();
        btnDauLop = new Button();
        btnTruocLop = new Button();
        btnSauLop = new Button();
        btnCuoiLop = new Button();
        cboCoLop = new ComboBox();
        lblTrangLop = new Label();
        pnlPhai = new TableLayoutPanel();
        lblGiaoVien = new Label();
        pnlTimGv = new FlowLayoutPanel();
        txtTimGv = new TextBox();
        chkChiDangDay = new CheckBox();
        btnTimGv = new Button();
        dgvGiaoVien = new DataGridView();
        colGvMa = new DataGridViewTextBoxColumn();
        colGvTen = new DataGridViewTextBoxColumn();
        colGvBoMon = new DataGridViewTextBoxColumn();
        colGvDaGiao = new DataGridViewTextBoxColumn();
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
        pnlLenh = new FlowLayoutPanel();
        btnGiao = new Button();
        btnSua = new Button();
        btnLuu = new Button();
        btnHuySua = new Button();
        btnHuyPc = new Button();
        btnGoiY = new Button();
        pnlTienDo = new TableLayoutPanel();
        lblTienDo = new Label();
        prgTienDo = new ProgressBar();
        dgvPhanCong = new DataGridView();
        colPcMaGv = new DataGridViewTextBoxColumn();
        colPcTenGv = new DataGridViewTextBoxColumn();
        colPcBoMon = new DataGridViewTextBoxColumn();
        colPcVaiTro = new DataGridViewTextBoxColumn();
        colPcSoTiet = new DataGridViewTextBoxColumn();
        colPcNgay = new DataGridViewTextBoxColumn();
        colPcTrangThai = new DataGridViewTextBoxColumn();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        pnlGiua.SuspendLayout();
        pnlLop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).BeginInit();
        pnlTrangLop.SuspendLayout();
        pnlPhai.SuspendLayout();
        pnlTimGv.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).BeginInit();
        pnlTrangGv.SuspendLayout();
        pnlNhap.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoTiet).BeginInit();
        pnlLenh.SuspendLayout();
        pnlTienDo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhanCong).BeginInit();
        SuspendLayout();
        // 
        // khung
        // 
        khung.AutoScroll = true;
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlTim, 0, 1);
        khung.Controls.Add(pnlGiua, 0, 2);
        khung.Controls.Add(pnlTienDo, 0, 3);
        khung.Controls.Add(dgvPhanCong, 0, 4);
        khung.Controls.Add(lblBao, 0, 5);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 6;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1200, 920);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(354, 46);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Phân công giảng dạy";
        // 
        // pnlTim
        // 
        pnlTim.AutoSize = true;
        pnlTim.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTim.Controls.Add(txtTim);
        pnlTim.Controls.Add(cboLocHocKy);
        pnlTim.Controls.Add(cboLocKhoa);
        pnlTim.Controls.Add(cboLocBoMon);
        pnlTim.Controls.Add(cboLocTrangThai);
        pnlTim.Controls.Add(btnTim);
        pnlTim.Controls.Add(btnMoi);
        pnlTim.Dock = DockStyle.Fill;
        pnlTim.Location = new Point(19, 65);
        pnlTim.Name = "pnlTim";
        pnlTim.Size = new Size(1162, 44);
        pnlTim.TabIndex = 1;
        // 
        // txtTim
        // 
        txtTim.Location = new Point(3, 3);
        txtTim.MaxLength = 100;
        txtTim.Name = "txtTim";
        txtTim.PlaceholderText = "Mã, tên lớp HP hoặc môn";
        txtTim.Size = new Size(185, 32);
        txtTim.TabIndex = 0;
        txtTim.KeyDown += Tim_KeyDown;
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.AccessibleName = "Lọc theo học kỳ";
        cboLocHocKy.DisplayMember = "HienThi";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(194, 3);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(175, 33);
        cboLocHocKy.TabIndex = 1;
        cboLocHocKy.ValueMember = "MaHK";
        // 
        // cboLocKhoa
        // 
        cboLocKhoa.AccessibleName = "Lọc theo khoa";
        cboLocKhoa.DisplayMember = "TenKhoa";
        cboLocKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKhoa.Location = new Point(375, 3);
        cboLocKhoa.Name = "cboLocKhoa";
        cboLocKhoa.Size = new Size(170, 33);
        cboLocKhoa.TabIndex = 2;
        cboLocKhoa.ValueMember = "MaKhoa";
        cboLocKhoa.SelectedIndexChanged += LocKhoa_Changed;
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Lọc theo bộ môn";
        cboLocBoMon.DisplayMember = "TenBM";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(551, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(180, 33);
        cboLocBoMon.TabIndex = 3;
        cboLocBoMon.ValueMember = "MaBM";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.AccessibleName = "Lọc theo trạng thái phân công";
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Chưa phân công", "Thiếu tiết", "Đủ tiết", "Vượt tiết" });
        cboLocTrangThai.Location = new Point(737, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(165, 33);
        cboLocTrangThai.TabIndex = 4;
        // 
        // btnTim
        // 
        btnTim.AutoSize = true;
        btnTim.BackColor = Color.White;
        btnTim.FlatStyle = FlatStyle.Flat;
        btnTim.Location = new Point(908, 3);
        btnTim.Name = "btnTim";
        btnTim.Size = new Size(100, 38);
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
        btnMoi.Location = new Point(1014, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(96, 38);
        btnMoi.TabIndex = 6;
        btnMoi.Text = "Làm mới";
        btnMoi.UseVisualStyleBackColor = false;
        btnMoi.Click += Moi_Click;
        // 
        // pnlGiua
        // 
        pnlGiua.ColumnCount = 2;
        pnlGiua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlGiua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlGiua.Controls.Add(pnlLop, 0, 0);
        pnlGiua.Controls.Add(pnlPhai, 1, 0);
        pnlGiua.Dock = DockStyle.Fill;
        pnlGiua.Location = new Point(19, 115);
        pnlGiua.Name = "pnlGiua";
        pnlGiua.RowCount = 1;
        pnlGiua.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlGiua.Size = new Size(1162, 492);
        pnlGiua.TabIndex = 2;
        // 
        // pnlLop
        // 
        pnlLop.ColumnCount = 1;
        pnlLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlLop.Controls.Add(lblLop, 0, 0);
        pnlLop.Controls.Add(dgvLop, 0, 1);
        pnlLop.Controls.Add(pnlTrangLop, 0, 2);
        pnlLop.Dock = DockStyle.Fill;
        pnlLop.Location = new Point(0, 0);
        pnlLop.Margin = new Padding(0, 0, 8, 0);
        pnlLop.Name = "pnlLop";
        pnlLop.RowCount = 3;
        pnlLop.RowStyles.Add(new RowStyle());
        pnlLop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlLop.RowStyles.Add(new RowStyle());
        pnlLop.Size = new Size(573, 492);
        pnlLop.TabIndex = 0;
        // 
        // lblLop
        // 
        lblLop.AutoSize = true;
        lblLop.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblLop.ForeColor = Color.FromArgb(35, 61, 36);
        lblLop.Location = new Point(3, 0);
        lblLop.Name = "lblLop";
        lblLop.Size = new Size(223, 25);
        lblLop.TabIndex = 0;
        lblLop.Text = "Danh sách lớp học phần";
        // 
        // dgvLop
        // 
        dgvLop.AllowUserToAddRows = false;
        dgvLop.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgvLop.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvLop.AutoGenerateColumns = false;
        dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLop.BackgroundColor = Color.White;
        dgvLop.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvLop.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvLop.ColumnHeadersHeight = 32;
        dgvLop.Columns.AddRange(new DataGridViewColumn[] { colLhpMa, colLhpTen, colLhpYeuCau, colLhpConLai });
        dgvLop.Dock = DockStyle.Fill;
        dgvLop.EnableHeadersVisualStyles = false;
        dgvLop.Location = new Point(3, 28);
        dgvLop.MinimumSize = new Size(0, 120);
        dgvLop.MultiSelect = false;
        dgvLop.Name = "dgvLop";
        dgvLop.ReadOnly = true;
        dgvLop.RowHeadersVisible = false;
        dgvLop.RowHeadersWidth = 51;
        dgvLop.RowTemplate.Height = 36;
        dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLop.Size = new Size(567, 412);
        dgvLop.TabIndex = 1;
        dgvLop.CurrentCellChanged += ChonLop;
        // 
        // colLhpMa
        // 
        colLhpMa.DataPropertyName = "MaLHP";
        colLhpMa.FillWeight = 85F;
        colLhpMa.HeaderText = "Mã LHP";
        colLhpMa.MinimumWidth = 80;
        colLhpMa.Name = "colLhpMa";
        colLhpMa.ReadOnly = true;
        colLhpMa.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpTen
        // 
        colLhpTen.DataPropertyName = "TenLop";
        colLhpTen.FillWeight = 135F;
        colLhpTen.HeaderText = "Tên lớp";
        colLhpTen.MinimumWidth = 120;
        colLhpTen.Name = "colLhpTen";
        colLhpTen.ReadOnly = true;
        colLhpTen.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpYeuCau
        // 
        colLhpYeuCau.DataPropertyName = "SoTietYeuCau";
        colLhpYeuCau.FillWeight = 65F;
        colLhpYeuCau.HeaderText = "Yêu cầu";
        colLhpYeuCau.MinimumWidth = 70;
        colLhpYeuCau.Name = "colLhpYeuCau";
        colLhpYeuCau.ReadOnly = true;
        colLhpYeuCau.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpConLai
        // 
        colLhpConLai.DataPropertyName = "SoTietConLai";
        colLhpConLai.FillWeight = 65F;
        colLhpConLai.HeaderText = "Còn lại";
        colLhpConLai.MinimumWidth = 70;
        colLhpConLai.Name = "colLhpConLai";
        colLhpConLai.ReadOnly = true;
        colLhpConLai.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // pnlTrangLop
        // 
        pnlTrangLop.AutoSize = true;
        pnlTrangLop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTrangLop.Controls.Add(btnDauLop);
        pnlTrangLop.Controls.Add(btnTruocLop);
        pnlTrangLop.Controls.Add(btnSauLop);
        pnlTrangLop.Controls.Add(btnCuoiLop);
        pnlTrangLop.Controls.Add(cboCoLop);
        pnlTrangLop.Controls.Add(lblTrangLop);
        pnlTrangLop.Dock = DockStyle.Fill;
        pnlTrangLop.Location = new Point(3, 446);
        pnlTrangLop.Name = "pnlTrangLop";
        pnlTrangLop.Size = new Size(567, 43);
        pnlTrangLop.TabIndex = 2;
        // 
        // btnDauLop
        // 
        btnDauLop.AutoSize = true;
        btnDauLop.BackColor = Color.White;
        btnDauLop.FlatStyle = FlatStyle.Flat;
        btnDauLop.Location = new Point(3, 3);
        btnDauLop.Name = "btnDauLop";
        btnDauLop.Size = new Size(58, 37);
        btnDauLop.TabIndex = 0;
        btnDauLop.Text = "Đầu";
        btnDauLop.UseVisualStyleBackColor = false;
        btnDauLop.Click += TrangLop_Click;
        // 
        // btnTruocLop
        // 
        btnTruocLop.AutoSize = true;
        btnTruocLop.BackColor = Color.White;
        btnTruocLop.FlatStyle = FlatStyle.Flat;
        btnTruocLop.Location = new Point(67, 3);
        btnTruocLop.Name = "btnTruocLop";
        btnTruocLop.Size = new Size(70, 37);
        btnTruocLop.TabIndex = 1;
        btnTruocLop.Text = "Trước";
        btnTruocLop.UseVisualStyleBackColor = false;
        btnTruocLop.Click += TrangLop_Click;
        // 
        // btnSauLop
        // 
        btnSauLop.AutoSize = true;
        btnSauLop.BackColor = Color.White;
        btnSauLop.FlatStyle = FlatStyle.Flat;
        btnSauLop.Location = new Point(143, 3);
        btnSauLop.Name = "btnSauLop";
        btnSauLop.Size = new Size(55, 37);
        btnSauLop.TabIndex = 2;
        btnSauLop.Text = "Sau";
        btnSauLop.UseVisualStyleBackColor = false;
        btnSauLop.Click += TrangLop_Click;
        // 
        // btnCuoiLop
        // 
        btnCuoiLop.AutoSize = true;
        btnCuoiLop.BackColor = Color.White;
        btnCuoiLop.FlatStyle = FlatStyle.Flat;
        btnCuoiLop.Location = new Point(204, 3);
        btnCuoiLop.Name = "btnCuoiLop";
        btnCuoiLop.Size = new Size(63, 37);
        btnCuoiLop.TabIndex = 3;
        btnCuoiLop.Text = "Cuối";
        btnCuoiLop.UseVisualStyleBackColor = false;
        btnCuoiLop.Click += TrangLop_Click;
        // 
        // cboCoLop
        // 
        cboCoLop.AccessibleName = "Số lớp mỗi trang";
        cboCoLop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoLop.Items.AddRange(new object[] { "20", "50", "100" });
        cboCoLop.Location = new Point(273, 3);
        cboCoLop.Name = "cboCoLop";
        cboCoLop.Size = new Size(64, 33);
        cboCoLop.TabIndex = 4;
        cboCoLop.SelectedIndexChanged += CoTrangLop_Changed;
        // 
        // lblTrangLop
        // 
        lblTrangLop.Anchor = AnchorStyles.Left;
        lblTrangLop.AutoSize = true;
        lblTrangLop.Location = new Point(343, 9);
        lblTrangLop.Name = "lblTrangLop";
        lblTrangLop.Size = new Size(0, 25);
        lblTrangLop.TabIndex = 5;
        // 
        // pnlPhai
        // 
        pnlPhai.ColumnCount = 1;
        pnlPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlPhai.Controls.Add(lblGiaoVien, 0, 0);
        pnlPhai.Controls.Add(pnlTimGv, 0, 1);
        pnlPhai.Controls.Add(dgvGiaoVien, 0, 2);
        pnlPhai.Controls.Add(pnlTrangGv, 0, 3);
        pnlPhai.Controls.Add(pnlNhap, 0, 4);
        pnlPhai.Controls.Add(pnlLenh, 0, 5);
        pnlPhai.Dock = DockStyle.Fill;
        pnlPhai.Location = new Point(589, 0);
        pnlPhai.Margin = new Padding(8, 0, 0, 0);
        pnlPhai.Name = "pnlPhai";
        pnlPhai.RowCount = 6;
        pnlPhai.RowStyles.Add(new RowStyle());
        pnlPhai.RowStyles.Add(new RowStyle());
        pnlPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlPhai.RowStyles.Add(new RowStyle());
        pnlPhai.RowStyles.Add(new RowStyle());
        pnlPhai.RowStyles.Add(new RowStyle());
        pnlPhai.Size = new Size(573, 492);
        pnlPhai.TabIndex = 1;
        // 
        // lblGiaoVien
        // 
        lblGiaoVien.Anchor = AnchorStyles.Left;
        lblGiaoVien.AutoSize = true;
        lblGiaoVien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblGiaoVien.ForeColor = Color.FromArgb(35, 61, 36);
        lblGiaoVien.Location = new Point(3, 0);
        lblGiaoVien.Name = "lblGiaoVien";
        lblGiaoVien.Size = new Size(95, 25);
        lblGiaoVien.TabIndex = 0;
        lblGiaoVien.Text = "Giáo viên";
        // 
        // pnlTimGv
        // 
        pnlTimGv.AutoSize = true;
        pnlTimGv.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTimGv.Controls.Add(txtTimGv);
        pnlTimGv.Controls.Add(chkChiDangDay);
        pnlTimGv.Controls.Add(btnTimGv);
        pnlTimGv.Dock = DockStyle.Fill;
        pnlTimGv.Location = new Point(3, 28);
        pnlTimGv.Name = "pnlTimGv";
        pnlTimGv.Size = new Size(567, 43);
        pnlTimGv.TabIndex = 0;
        // 
        // txtTimGv
        // 
        txtTimGv.Location = new Point(3, 4);
        txtTimGv.Margin = new Padding(3, 4, 3, 4);
        txtTimGv.MaxLength = 100;
        txtTimGv.Name = "txtTimGv";
        txtTimGv.PlaceholderText = "Mã, tên hoặc học vị";
        txtTimGv.Size = new Size(165, 32);
        txtTimGv.TabIndex = 1;
        txtTimGv.KeyDown += TimGv_KeyDown;
        // 
        // chkChiDangDay
        // 
        chkChiDangDay.Anchor = AnchorStyles.Left;
        chkChiDangDay.AutoSize = true;
        chkChiDangDay.Location = new Point(177, 7);
        chkChiDangDay.Margin = new Padding(6);
        chkChiDangDay.Name = "chkChiDangDay";
        chkChiDangDay.Size = new Size(145, 29);
        chkChiDangDay.TabIndex = 2;
        chkChiDangDay.Text = "Chỉ đang dạy";
        chkChiDangDay.CheckedChanged += TimGv_Click;
        // 
        // btnTimGv
        // 
        btnTimGv.AutoSize = true;
        btnTimGv.BackColor = Color.White;
        btnTimGv.FlatStyle = FlatStyle.Flat;
        btnTimGv.Location = new Point(331, 3);
        btnTimGv.Name = "btnTimGv";
        btnTimGv.Size = new Size(83, 37);
        btnTimGv.TabIndex = 3;
        btnTimGv.Text = "Lọc GV";
        btnTimGv.UseVisualStyleBackColor = false;
        btnTimGv.Click += TimGv_Click;
        // 
        // dgvGiaoVien
        // 
        dgvGiaoVien.AllowUserToAddRows = false;
        dgvGiaoVien.AllowUserToDeleteRows = false;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(243, 245, 239);
        dgvGiaoVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgvGiaoVien.AutoGenerateColumns = false;
        dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvGiaoVien.BackgroundColor = Color.White;
        dgvGiaoVien.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = Color.White;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgvGiaoVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvGiaoVien.ColumnHeadersHeight = 32;
        dgvGiaoVien.Columns.AddRange(new DataGridViewColumn[] { colGvMa, colGvTen, colGvBoMon, colGvDaGiao });
        dgvGiaoVien.Dock = DockStyle.Fill;
        dgvGiaoVien.EnableHeadersVisualStyles = false;
        dgvGiaoVien.Location = new Point(3, 77);
        dgvGiaoVien.MinimumSize = new Size(0, 90);
        dgvGiaoVien.MultiSelect = false;
        dgvGiaoVien.Name = "dgvGiaoVien";
        dgvGiaoVien.ReadOnly = true;
        dgvGiaoVien.RowHeadersVisible = false;
        dgvGiaoVien.RowHeadersWidth = 51;
        dgvGiaoVien.RowTemplate.Height = 36;
        dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvGiaoVien.Size = new Size(567, 187);
        dgvGiaoVien.TabIndex = 1;
        dgvGiaoVien.CurrentCellChanged += ChonGiaoVien;
        // 
        // colGvMa
        // 
        colGvMa.DataPropertyName = "MaGV";
        colGvMa.FillWeight = 65F;
        colGvMa.HeaderText = "Mã GV";
        colGvMa.MinimumWidth = 80;
        colGvMa.Name = "colGvMa";
        colGvMa.ReadOnly = true;
        colGvMa.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvTen
        // 
        colGvTen.DataPropertyName = "HoTen";
        colGvTen.FillWeight = 180F;
        colGvTen.HeaderText = "Họ tên";
        colGvTen.MinimumWidth = 162;
        colGvTen.Name = "colGvTen";
        colGvTen.ReadOnly = true;
        colGvTen.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvBoMon
        // 
        colGvBoMon.DataPropertyName = "TenBM";
        colGvBoMon.FillWeight = 130F;
        colGvBoMon.HeaderText = "Bộ môn";
        colGvBoMon.MinimumWidth = 135;
        colGvBoMon.Name = "colGvBoMon";
        colGvBoMon.ReadOnly = true;
        colGvBoMon.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colGvDaGiao
        // 
        colGvDaGiao.DataPropertyName = "TongTietHK";
        colGvDaGiao.FillWeight = 70F;
        colGvDaGiao.HeaderText = "Tiết đã giao";
        colGvDaGiao.MinimumWidth = 112;
        colGvDaGiao.Name = "colGvDaGiao";
        colGvDaGiao.ReadOnly = true;
        colGvDaGiao.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        pnlTrangGv.Location = new Point(3, 270);
        pnlTrangGv.Name = "pnlTrangGv";
        pnlTrangGv.Size = new Size(567, 43);
        pnlTrangGv.TabIndex = 2;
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
        lblTrangGv.Size = new Size(0, 25);
        lblTrangGv.TabIndex = 5;
        // 
        // pnlNhap
        // 
        pnlNhap.AutoSize = true;
        pnlNhap.ColumnCount = 4;
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        pnlNhap.ColumnStyles.Add(new ColumnStyle());
        pnlNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        pnlNhap.Controls.Add(lblChonGv, 0, 0);
        pnlNhap.Controls.Add(txtGiaoVien, 1, 0);
        pnlNhap.Controls.Add(lblVaiTro, 2, 0);
        pnlNhap.Controls.Add(cboVaiTro, 3, 0);
        pnlNhap.Controls.Add(lblSoTiet, 0, 1);
        pnlNhap.Controls.Add(nudSoTiet, 1, 1);
        pnlNhap.Controls.Add(lblNgay, 2, 1);
        pnlNhap.Controls.Add(dtpNgay, 3, 1);
        pnlNhap.Dock = DockStyle.Fill;
        pnlNhap.Location = new Point(3, 319);
        pnlNhap.Name = "pnlNhap";
        pnlNhap.RowCount = 2;
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.RowStyles.Add(new RowStyle());
        pnlNhap.Size = new Size(567, 76);
        pnlNhap.TabIndex = 3;
        // 
        // lblChonGv
        // 
        lblChonGv.Anchor = AnchorStyles.Left;
        lblChonGv.AutoSize = true;
        lblChonGv.Location = new Point(3, 6);
        lblChonGv.Name = "lblChonGv";
        lblChonGv.Size = new Size(84, 25);
        lblChonGv.TabIndex = 0;
        lblChonGv.Text = "GV chọn";
        // 
        // txtGiaoVien
        // 
        txtGiaoVien.AccessibleName = "Giáo viên đang chọn";
        txtGiaoVien.Dock = DockStyle.Top;
        txtGiaoVien.Location = new Point(93, 3);
        txtGiaoVien.Name = "txtGiaoVien";
        txtGiaoVien.ReadOnly = true;
        txtGiaoVien.Size = new Size(206, 32);
        txtGiaoVien.TabIndex = 0;
        // 
        // lblVaiTro
        // 
        lblVaiTro.Anchor = AnchorStyles.Left;
        lblVaiTro.AutoSize = true;
        lblVaiTro.Location = new Point(305, 6);
        lblVaiTro.Name = "lblVaiTro";
        lblVaiTro.Size = new Size(67, 25);
        lblVaiTro.TabIndex = 1;
        lblVaiTro.Text = "Vai trò";
        // 
        // cboVaiTro
        // 
        cboVaiTro.AccessibleName = "Vai trò phân công";
        cboVaiTro.Dock = DockStyle.Top;
        cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        cboVaiTro.Items.AddRange(new object[] { "Giảng chính", "Trợ giảng" });
        cboVaiTro.Location = new Point(395, 3);
        cboVaiTro.Name = "cboVaiTro";
        cboVaiTro.Size = new Size(169, 33);
        cboVaiTro.TabIndex = 1;
        // 
        // lblSoTiet
        // 
        lblSoTiet.Anchor = AnchorStyles.Left;
        lblSoTiet.AutoSize = true;
        lblSoTiet.Location = new Point(3, 44);
        lblSoTiet.Name = "lblSoTiet";
        lblSoTiet.Size = new Size(65, 25);
        lblSoTiet.TabIndex = 2;
        lblSoTiet.Text = "Số tiết";
        // 
        // nudSoTiet
        // 
        nudSoTiet.AccessibleName = "Số tiết phân công";
        nudSoTiet.Dock = DockStyle.Top;
        nudSoTiet.Location = new Point(93, 41);
        nudSoTiet.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        nudSoTiet.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
        nudSoTiet.Name = "nudSoTiet";
        nudSoTiet.Size = new Size(206, 32);
        nudSoTiet.TabIndex = 2;
        nudSoTiet.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblNgay
        // 
        lblNgay.Anchor = AnchorStyles.Left;
        lblNgay.AutoSize = true;
        lblNgay.Location = new Point(305, 44);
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
        dtpNgay.Location = new Point(395, 41);
        dtpNgay.Name = "dtpNgay";
        dtpNgay.Size = new Size(169, 32);
        dtpNgay.TabIndex = 3;
        // 
        // pnlLenh
        // 
        pnlLenh.AutoSize = true;
        pnlLenh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLenh.Controls.Add(btnGiao);
        pnlLenh.Controls.Add(btnSua);
        pnlLenh.Controls.Add(btnLuu);
        pnlLenh.Controls.Add(btnHuySua);
        pnlLenh.Controls.Add(btnHuyPc);
        pnlLenh.Controls.Add(btnGoiY);
        pnlLenh.Dock = DockStyle.Fill;
        pnlLenh.Location = new Point(3, 401);
        pnlLenh.Name = "pnlLenh";
        pnlLenh.Size = new Size(567, 88);
        pnlLenh.TabIndex = 4;
        // 
        // btnGiao
        // 
        btnGiao.AutoSize = true;
        btnGiao.BackColor = Color.FromArgb(53, 78, 50);
        btnGiao.FlatStyle = FlatStyle.Flat;
        btnGiao.ForeColor = Color.White;
        btnGiao.Location = new Point(3, 3);
        btnGiao.Name = "btnGiao";
        btnGiao.Size = new Size(158, 38);
        btnGiao.TabIndex = 0;
        btnGiao.Text = "Giao phân công";
        btnGiao.UseVisualStyleBackColor = false;
        btnGiao.Click += Giao_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.BackColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Location = new Point(167, 3);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(115, 38);
        btnSua.TabIndex = 1;
        btnSua.Text = "Điều chỉnh";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += Sua_Click;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.BackColor = Color.White;
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Location = new Point(288, 3);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(89, 38);
        btnLuu.TabIndex = 2;
        btnLuu.Text = "Lưu sửa";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += Luu_Click;
        // 
        // btnHuySua
        // 
        btnHuySua.AutoSize = true;
        btnHuySua.BackColor = Color.White;
        btnHuySua.FlatStyle = FlatStyle.Flat;
        btnHuySua.Location = new Point(383, 3);
        btnHuySua.Name = "btnHuySua";
        btnHuySua.Size = new Size(91, 38);
        btnHuySua.TabIndex = 3;
        btnHuySua.Text = "Hủy sửa";
        btnHuySua.UseVisualStyleBackColor = false;
        btnHuySua.Click += HuySua_Click;
        // 
        // btnHuyPc
        // 
        btnHuyPc.AutoSize = true;
        btnHuyPc.BackColor = Color.White;
        btnHuyPc.FlatStyle = FlatStyle.Flat;
        btnHuyPc.ForeColor = Color.FromArgb(168, 50, 50);
        btnHuyPc.Location = new Point(3, 47);
        btnHuyPc.Name = "btnHuyPc";
        btnHuyPc.Size = new Size(152, 38);
        btnHuyPc.TabIndex = 4;
        btnHuyPc.Text = "Hủy phân công";
        btnHuyPc.UseVisualStyleBackColor = false;
        btnHuyPc.Click += HuyPc_Click;
        // 
        // btnGoiY
        // 
        btnGoiY.AutoSize = true;
        btnGoiY.BackColor = Color.FromArgb(248, 250, 245);
        btnGoiY.FlatAppearance.BorderColor = Color.FromArgb(89, 107, 59);
        btnGoiY.FlatStyle = FlatStyle.Flat;
        btnGoiY.ForeColor = Color.FromArgb(35, 61, 36);
        btnGoiY.Location = new Point(161, 47);
        btnGoiY.Name = "btnGoiY";
        btnGoiY.Size = new Size(110, 38);
        btnGoiY.TabIndex = 5;
        btnGoiY.Text = "Gợi ý GV";
        btnGoiY.UseVisualStyleBackColor = false;
        btnGoiY.Click += GoiY_Click;
        // 
        // pnlTienDo
        // 
        pnlTienDo.AutoSize = true;
        pnlTienDo.ColumnCount = 2;
        pnlTienDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlTienDo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
        pnlTienDo.Controls.Add(lblTienDo, 0, 0);
        pnlTienDo.Controls.Add(prgTienDo, 1, 0);
        pnlTienDo.Dock = DockStyle.Fill;
        pnlTienDo.Location = new Point(19, 613);
        pnlTienDo.Name = "pnlTienDo";
        pnlTienDo.RowCount = 1;
        pnlTienDo.RowStyles.Add(new RowStyle());
        pnlTienDo.Size = new Size(1162, 28);
        pnlTienDo.TabIndex = 3;
        // 
        // lblTienDo
        // 
        lblTienDo.Anchor = AnchorStyles.Left;
        lblTienDo.AutoSize = true;
        lblTienDo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTienDo.ForeColor = Color.FromArgb(35, 61, 36);
        lblTienDo.Location = new Point(3, 1);
        lblTienDo.Name = "lblTienDo";
        lblTienDo.Size = new Size(350, 25);
        lblTienDo.TabIndex = 0;
        lblTienDo.Text = "Kết quả phân công của lớp đang chọn";
        // 
        // prgTienDo
        // 
        prgTienDo.AccessibleName = "Tiến độ số tiết giảng chính";
        prgTienDo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        prgTienDo.Location = new Point(935, 3);
        prgTienDo.Name = "prgTienDo";
        prgTienDo.Size = new Size(224, 22);
        prgTienDo.TabIndex = 1;
        // 
        // dgvPhanCong
        // 
        dgvPhanCong.AllowUserToAddRows = false;
        dgvPhanCong.AllowUserToDeleteRows = false;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(243, 245, 239);
        dgvPhanCong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        dgvPhanCong.AutoGenerateColumns = false;
        dgvPhanCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhanCong.BackgroundColor = Color.White;
        dgvPhanCong.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = Color.White;
        dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        dgvPhanCong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvPhanCong.ColumnHeadersHeight = 32;
        dgvPhanCong.Columns.AddRange(new DataGridViewColumn[] { colPcMaGv, colPcTenGv, colPcBoMon, colPcVaiTro, colPcSoTiet, colPcNgay, colPcTrangThai });
        dgvPhanCong.Dock = DockStyle.Fill;
        dgvPhanCong.EnableHeadersVisualStyles = false;
        dgvPhanCong.Location = new Point(19, 647);
        dgvPhanCong.MinimumSize = new Size(0, 120);
        dgvPhanCong.MultiSelect = false;
        dgvPhanCong.Name = "dgvPhanCong";
        dgvPhanCong.ReadOnly = true;
        dgvPhanCong.RowHeadersVisible = false;
        dgvPhanCong.RowHeadersWidth = 51;
        dgvPhanCong.RowTemplate.Height = 36;
        dgvPhanCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhanCong.Size = new Size(1162, 228);
        dgvPhanCong.TabIndex = 4;
        dgvPhanCong.CurrentCellChanged += ChonPhanCong;
        // 
        // colPcMaGv
        // 
        colPcMaGv.DataPropertyName = "MaGV";
        colPcMaGv.FillWeight = 75F;
        colPcMaGv.HeaderText = "Mã GV";
        colPcMaGv.MinimumWidth = 80;
        colPcMaGv.Name = "colPcMaGv";
        colPcMaGv.ReadOnly = true;
        colPcMaGv.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcTenGv
        // 
        colPcTenGv.DataPropertyName = "HoTen";
        colPcTenGv.FillWeight = 150F;
        colPcTenGv.HeaderText = "Giáo viên";
        colPcTenGv.MinimumWidth = 140;
        colPcTenGv.Name = "colPcTenGv";
        colPcTenGv.ReadOnly = true;
        colPcTenGv.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcBoMon
        // 
        colPcBoMon.DataPropertyName = "TenBM";
        colPcBoMon.FillWeight = 115F;
        colPcBoMon.HeaderText = "Bộ môn";
        colPcBoMon.MinimumWidth = 110;
        colPcBoMon.Name = "colPcBoMon";
        colPcBoMon.ReadOnly = true;
        colPcBoMon.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcVaiTro
        // 
        colPcVaiTro.DataPropertyName = "VaiTro";
        colPcVaiTro.FillWeight = 95F;
        colPcVaiTro.HeaderText = "Vai trò";
        colPcVaiTro.MinimumWidth = 90;
        colPcVaiTro.Name = "colPcVaiTro";
        colPcVaiTro.ReadOnly = true;
        colPcVaiTro.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcSoTiet
        // 
        colPcSoTiet.DataPropertyName = "SoTietPhanCong";
        colPcSoTiet.FillWeight = 70F;
        colPcSoTiet.HeaderText = "Số tiết";
        colPcSoTiet.MinimumWidth = 70;
        colPcSoTiet.Name = "colPcSoTiet";
        colPcSoTiet.ReadOnly = true;
        colPcSoTiet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcNgay
        // 
        colPcNgay.DataPropertyName = "NgayPhanCong";
        colPcNgay.DefaultCellStyle.Format = "dd/MM/yyyy";
        colPcNgay.FillWeight = 100F;
        colPcNgay.HeaderText = "Ngày phân công";
        colPcNgay.MinimumWidth = 105;
        colPcNgay.Name = "colPcNgay";
        colPcNgay.ReadOnly = true;
        colPcNgay.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcTrangThai
        // 
        colPcTrangThai.DataPropertyName = "TrangThai";
        colPcTrangThai.FillWeight = 95F;
        colPcTrangThai.HeaderText = "Trạng thái";
        colPcTrangThai.MinimumWidth = 95;
        colPcTrangThai.Name = "colPcTrangThai";
        colPcTrangThai.ReadOnly = true;
        colPcTrangThai.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(19, 878);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 5;
        // 
        // UcPhanCongGiangDay
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcPhanCongGiangDay";
        Size = new Size(1200, 920);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        pnlGiua.ResumeLayout(false);
        pnlLop.ResumeLayout(false);
        pnlLop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).EndInit();
        pnlTrangLop.ResumeLayout(false);
        pnlTrangLop.PerformLayout();
        pnlPhai.ResumeLayout(false);
        pnlPhai.PerformLayout();
        pnlTimGv.ResumeLayout(false);
        pnlTimGv.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).EndInit();
        pnlTrangGv.ResumeLayout(false);
        pnlTrangGv.PerformLayout();
        pnlNhap.ResumeLayout(false);
        pnlNhap.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSoTiet).EndInit();
        pnlLenh.ResumeLayout(false);
        pnlLenh.PerformLayout();
        pnlTienDo.ResumeLayout(false);
        pnlTienDo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhanCong).EndInit();
        ResumeLayout(false);
    }
}
