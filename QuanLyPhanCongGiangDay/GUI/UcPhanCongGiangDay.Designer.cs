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
    private Label lblLop = null!;
    private DataGridView dgvLop = null!;
    private DataGridViewTextBoxColumn colLhpMa = null!;
    private DataGridViewTextBoxColumn colLhpTen = null!;
    private DataGridViewTextBoxColumn colLhpMon = null!;
    private DataGridViewTextBoxColumn colLhpBoMon = null!;
    private DataGridViewTextBoxColumn colLhpYeuCau = null!;
    private DataGridViewTextBoxColumn colLhpDaDuyet = null!;
    private DataGridViewTextBoxColumn colLhpConLai = null!;
    private DataGridViewTextBoxColumn colLhpTrangThai = null!;
    private FlowLayoutPanel pnlTrangLop = null!;
    private Button btnDauLop = null!;
    private Button btnTruocLop = null!;
    private Button btnSauLop = null!;
    private Button btnCuoiLop = null!;
    private ComboBox cboCoLop = null!;
    private Label lblTrangLop = null!;
    private TableLayoutPanel pnlTienDo = null!;
    private Label lblTienDo = null!;
    private ProgressBar prgTienDo = null!;
    private FlowLayoutPanel pnlLenhPc = null!;
    private Button btnGiao = null!;
    private Button btnSua = null!;
    private Button btnDuyet = null!;
    private Button btnTuChoi = null!;
    private Button btnHuyPc = null!;
    private DataGridView dgvPhanCong = null!;
    private DataGridViewTextBoxColumn colPcMaGv = null!;
    private DataGridViewTextBoxColumn colPcTenGv = null!;
    private DataGridViewTextBoxColumn colPcBoMon = null!;
    private DataGridViewTextBoxColumn colPcVaiTro = null!;
    private DataGridViewTextBoxColumn colPcSoTiet = null!;
    private DataGridViewTextBoxColumn colPcNgay = null!;
    private DataGridViewTextBoxColumn colPcTrangThai = null!;
    private DataGridViewTextBoxColumn colPcNguoiDuyet = null!;
    private DataGridViewTextBoxColumn colPcLyDo = null!;
    private Label lblBao = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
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
        lblLop = new Label();
        dgvLop = new DataGridView();
        colLhpMa = new DataGridViewTextBoxColumn();
        colLhpTen = new DataGridViewTextBoxColumn();
        colLhpMon = new DataGridViewTextBoxColumn();
        colLhpBoMon = new DataGridViewTextBoxColumn();
        colLhpYeuCau = new DataGridViewTextBoxColumn();
        colLhpDaDuyet = new DataGridViewTextBoxColumn();
        colLhpConLai = new DataGridViewTextBoxColumn();
        colLhpTrangThai = new DataGridViewTextBoxColumn();
        pnlTrangLop = new FlowLayoutPanel();
        btnDauLop = new Button();
        btnTruocLop = new Button();
        btnSauLop = new Button();
        btnCuoiLop = new Button();
        cboCoLop = new ComboBox();
        lblTrangLop = new Label();
        pnlTienDo = new TableLayoutPanel();
        lblTienDo = new Label();
        prgTienDo = new ProgressBar();
        pnlLenhPc = new FlowLayoutPanel();
        btnGiao = new Button();
        btnSua = new Button();
        btnDuyet = new Button();
        btnTuChoi = new Button();
        btnHuyPc = new Button();
        dgvPhanCong = new DataGridView();
        colPcMaGv = new DataGridViewTextBoxColumn();
        colPcTenGv = new DataGridViewTextBoxColumn();
        colPcBoMon = new DataGridViewTextBoxColumn();
        colPcVaiTro = new DataGridViewTextBoxColumn();
        colPcSoTiet = new DataGridViewTextBoxColumn();
        colPcNgay = new DataGridViewTextBoxColumn();
        colPcTrangThai = new DataGridViewTextBoxColumn();
        colPcNguoiDuyet = new DataGridViewTextBoxColumn();
        colPcLyDo = new DataGridViewTextBoxColumn();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).BeginInit();
        pnlTrangLop.SuspendLayout();
        pnlTienDo.SuspendLayout();
        pnlLenhPc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhanCong).BeginInit();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlTim, 0, 1);
        khung.Controls.Add(lblLop, 0, 2);
        khung.Controls.Add(dgvLop, 0, 3);
        khung.Controls.Add(pnlTrangLop, 0, 4);
        khung.Controls.Add(pnlTienDo, 0, 5);
        khung.Controls.Add(pnlLenhPc, 0, 6);
        khung.Controls.Add(dgvPhanCong, 0, 7);
        khung.Controls.Add(lblBao, 0, 8);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 9;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1200, 820);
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
        cboLocHocKy.SelectedIndexChanged += LocNhanh_Changed;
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
        cboLocBoMon.SelectedIndexChanged += LocNhanh_Changed;
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.AccessibleName = "Lọc theo trạng thái phân công";
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ duyệt", "Chưa phân công", "Thiếu tiết", "Đủ tiết", "Vượt tiết" });
        cboLocTrangThai.Location = new Point(737, 3);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(165, 33);
        cboLocTrangThai.TabIndex = 4;
        cboLocTrangThai.SelectedIndexChanged += LocNhanh_Changed;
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
        // lblLop
        // 
        lblLop.Anchor = AnchorStyles.Left;
        lblLop.AutoSize = true;
        lblLop.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblLop.ForeColor = Color.FromArgb(35, 61, 36);
        lblLop.Location = new Point(19, 114);
        lblLop.Margin = new Padding(3, 4, 3, 2);
        lblLop.Name = "lblLop";
        lblLop.Size = new Size(560, 25);
        lblLop.TabIndex = 2;
        lblLop.Text = "Bước 1 · Chọn lớp học phần (nhấp đúp hoặc bấm nút Phân công để chọn giáo viên)";
        lblLop.UseMnemonic = false;
        // 
        // dgvLop
        // 
        dgvLop.AccessibleName = "Danh sách lớp học phần";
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
        dgvLop.ColumnHeadersHeight = 34;
        dgvLop.Columns.AddRange(new DataGridViewColumn[] { colLhpMa, colLhpTen, colLhpMon, colLhpBoMon, colLhpYeuCau, colLhpDaDuyet, colLhpConLai, colLhpTrangThai });
        dgvLop.Dock = DockStyle.Fill;
        dgvLop.EnableHeadersVisualStyles = false;
        dgvLop.Location = new Point(19, 144);
        dgvLop.MinimumSize = new Size(0, 140);
        dgvLop.MultiSelect = false;
        dgvLop.Name = "dgvLop";
        dgvLop.ReadOnly = true;
        dgvLop.RowHeadersVisible = false;
        dgvLop.RowHeadersWidth = 51;
        dgvLop.RowTemplate.Height = 36;
        dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLop.Size = new Size(1162, 260);
        dgvLop.TabIndex = 3;
        dgvLop.CurrentCellChanged += ChonLop;
        dgvLop.CellDoubleClick += Lop_DoubleClick;
        // 
        // colLhpMa
        // 
        colLhpMa.DataPropertyName = "MaLHP";
        colLhpMa.FillWeight = 80F;
        colLhpMa.HeaderText = "Mã LHP";
        colLhpMa.MinimumWidth = 85;
        colLhpMa.Name = "colLhpMa";
        colLhpMa.ReadOnly = true;
        colLhpMa.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpTen
        // 
        colLhpTen.DataPropertyName = "TenLop";
        colLhpTen.FillWeight = 165F;
        colLhpTen.HeaderText = "Tên lớp học phần";
        colLhpTen.MinimumWidth = 140;
        colLhpTen.Name = "colLhpTen";
        colLhpTen.ReadOnly = true;
        colLhpTen.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpMon
        // 
        colLhpMon.DataPropertyName = "TenMH";
        colLhpMon.FillWeight = 140F;
        colLhpMon.HeaderText = "Môn học";
        colLhpMon.MinimumWidth = 120;
        colLhpMon.Name = "colLhpMon";
        colLhpMon.ReadOnly = true;
        colLhpMon.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpBoMon
        // 
        colLhpBoMon.DataPropertyName = "TenBM";
        colLhpBoMon.FillWeight = 125F;
        colLhpBoMon.HeaderText = "Bộ môn";
        colLhpBoMon.MinimumWidth = 110;
        colLhpBoMon.Name = "colLhpBoMon";
        colLhpBoMon.ReadOnly = true;
        colLhpBoMon.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpYeuCau
        // 
        colLhpYeuCau.DataPropertyName = "SoTietYeuCau";
        colLhpYeuCau.FillWeight = 58F;
        colLhpYeuCau.HeaderText = "Yêu cầu";
        colLhpYeuCau.MinimumWidth = 65;
        colLhpYeuCau.Name = "colLhpYeuCau";
        colLhpYeuCau.ReadOnly = true;
        colLhpYeuCau.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpDaDuyet
        // 
        colLhpDaDuyet.DataPropertyName = "TietGiangChinh";
        colLhpDaDuyet.FillWeight = 62F;
        colLhpDaDuyet.HeaderText = "Đã duyệt";
        colLhpDaDuyet.MinimumWidth = 70;
        colLhpDaDuyet.Name = "colLhpDaDuyet";
        colLhpDaDuyet.ReadOnly = true;
        colLhpDaDuyet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpConLai
        // 
        colLhpConLai.DataPropertyName = "SoTietConLai";
        colLhpConLai.FillWeight = 60F;
        colLhpConLai.HeaderText = "Còn thiếu";
        colLhpConLai.MinimumWidth = 70;
        colLhpConLai.Name = "colLhpConLai";
        colLhpConLai.ReadOnly = true;
        colLhpConLai.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colLhpTrangThai
        // 
        colLhpTrangThai.DataPropertyName = "TrangThaiPhanCong";
        colLhpTrangThai.FillWeight = 98F;
        colLhpTrangThai.HeaderText = "Trạng thái";
        colLhpTrangThai.MinimumWidth = 110;
        colLhpTrangThai.Name = "colLhpTrangThai";
        colLhpTrangThai.ReadOnly = true;
        colLhpTrangThai.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        pnlTrangLop.Location = new Point(19, 410);
        pnlTrangLop.Name = "pnlTrangLop";
        pnlTrangLop.Size = new Size(1162, 43);
        pnlTrangLop.TabIndex = 4;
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
        // pnlTienDo
        // 
        pnlTienDo.AutoSize = true;
        pnlTienDo.ColumnCount = 2;
        pnlTienDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlTienDo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
        pnlTienDo.Controls.Add(lblTienDo, 0, 0);
        pnlTienDo.Controls.Add(prgTienDo, 1, 0);
        pnlTienDo.Dock = DockStyle.Fill;
        pnlTienDo.Location = new Point(19, 460);
        pnlTienDo.Margin = new Padding(3, 6, 3, 2);
        pnlTienDo.Name = "pnlTienDo";
        pnlTienDo.RowCount = 1;
        pnlTienDo.RowStyles.Add(new RowStyle());
        pnlTienDo.Size = new Size(1162, 28);
        pnlTienDo.TabIndex = 5;
        // 
        // lblTienDo
        // 
        lblTienDo.Anchor = AnchorStyles.Left;
        lblTienDo.AutoSize = true;
        lblTienDo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTienDo.ForeColor = Color.FromArgb(35, 61, 36);
        lblTienDo.Location = new Point(3, 1);
        lblTienDo.Name = "lblTienDo";
        lblTienDo.Size = new Size(420, 25);
        lblTienDo.TabIndex = 0;
        lblTienDo.Text = "Bước 2 · Chi tiết phân công của lớp đang chọn";
        lblTienDo.UseMnemonic = false;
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
        // pnlLenhPc
        // 
        pnlLenhPc.AutoSize = true;
        pnlLenhPc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLenhPc.Controls.Add(btnGiao);
        pnlLenhPc.Controls.Add(btnSua);
        pnlLenhPc.Controls.Add(btnDuyet);
        pnlLenhPc.Controls.Add(btnTuChoi);
        pnlLenhPc.Controls.Add(btnHuyPc);
        pnlLenhPc.Dock = DockStyle.Fill;
        pnlLenhPc.Location = new Point(19, 494);
        pnlLenhPc.Name = "pnlLenhPc";
        pnlLenhPc.Size = new Size(1162, 44);
        pnlLenhPc.TabIndex = 6;
        // 
        // btnGiao
        // 
        btnGiao.AutoSize = true;
        btnGiao.BackColor = Color.FromArgb(53, 78, 50);
        btnGiao.FlatStyle = FlatStyle.Flat;
        btnGiao.ForeColor = Color.White;
        btnGiao.Location = new Point(3, 3);
        btnGiao.Name = "btnGiao";
        btnGiao.Size = new Size(182, 38);
        btnGiao.TabIndex = 0;
        btnGiao.Text = "+ Giao phân công";
        btnGiao.UseVisualStyleBackColor = false;
        btnGiao.Click += Giao_Click;
        // 
        // btnSua
        // 
        btnSua.AutoSize = true;
        btnSua.BackColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;
        btnSua.Location = new Point(191, 3);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(115, 38);
        btnSua.TabIndex = 1;
        btnSua.Text = "Điều chỉnh";
        btnSua.UseVisualStyleBackColor = false;
        btnSua.Click += Sua_Click;
        // 
        // btnDuyet
        // 
        btnDuyet.AutoSize = true;
        btnDuyet.BackColor = Color.FromArgb(46, 111, 64);
        btnDuyet.FlatStyle = FlatStyle.Flat;
        btnDuyet.ForeColor = Color.White;
        btnDuyet.Location = new Point(312, 3);
        btnDuyet.Name = "btnDuyet";
        btnDuyet.Size = new Size(105, 38);
        btnDuyet.TabIndex = 2;
        btnDuyet.Text = "Duyệt PC";
        btnDuyet.UseVisualStyleBackColor = false;
        btnDuyet.Click += Duyet_Click;
        // 
        // btnTuChoi
        // 
        btnTuChoi.AutoSize = true;
        btnTuChoi.BackColor = Color.White;
        btnTuChoi.FlatStyle = FlatStyle.Flat;
        btnTuChoi.ForeColor = Color.FromArgb(168, 50, 50);
        btnTuChoi.Location = new Point(423, 3);
        btnTuChoi.Name = "btnTuChoi";
        btnTuChoi.Size = new Size(96, 38);
        btnTuChoi.TabIndex = 3;
        btnTuChoi.Text = "Từ chối";
        btnTuChoi.UseVisualStyleBackColor = false;
        btnTuChoi.Click += TuChoi_Click;
        // 
        // btnHuyPc
        // 
        btnHuyPc.AutoSize = true;
        btnHuyPc.BackColor = Color.White;
        btnHuyPc.FlatStyle = FlatStyle.Flat;
        btnHuyPc.ForeColor = Color.FromArgb(168, 50, 50);
        btnHuyPc.Location = new Point(525, 3);
        btnHuyPc.Name = "btnHuyPc";
        btnHuyPc.Size = new Size(152, 38);
        btnHuyPc.TabIndex = 4;
        btnHuyPc.Text = "Hủy phân công";
        btnHuyPc.UseVisualStyleBackColor = false;
        btnHuyPc.Click += HuyPc_Click;
        // 
        // dgvPhanCong
        // 
        dgvPhanCong.AccessibleName = "Danh sách phân công của lớp";
        dgvPhanCong.AllowUserToAddRows = false;
        dgvPhanCong.AllowUserToDeleteRows = false;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(243, 245, 239);
        dgvPhanCong.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgvPhanCong.AutoGenerateColumns = false;
        dgvPhanCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhanCong.BackgroundColor = Color.White;
        dgvPhanCong.BorderStyle = BorderStyle.None;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = Color.White;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgvPhanCong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvPhanCong.ColumnHeadersHeight = 34;
        dgvPhanCong.Columns.AddRange(new DataGridViewColumn[] { colPcMaGv, colPcTenGv, colPcBoMon, colPcVaiTro, colPcSoTiet, colPcNgay, colPcTrangThai, colPcNguoiDuyet, colPcLyDo });
        dgvPhanCong.Dock = DockStyle.Fill;
        dgvPhanCong.EnableHeadersVisualStyles = false;
        dgvPhanCong.Location = new Point(19, 544);
        dgvPhanCong.MinimumSize = new Size(0, 120);
        dgvPhanCong.MultiSelect = false;
        dgvPhanCong.Name = "dgvPhanCong";
        dgvPhanCong.ReadOnly = true;
        dgvPhanCong.RowHeadersVisible = false;
        dgvPhanCong.RowHeadersWidth = 51;
        dgvPhanCong.RowTemplate.Height = 36;
        dgvPhanCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhanCong.Size = new Size(1162, 224);
        dgvPhanCong.TabIndex = 7;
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
        // colPcNguoiDuyet
        // 
        colPcNguoiDuyet.DataPropertyName = "NguoiDuyet";
        colPcNguoiDuyet.FillWeight = 85F;
        colPcNguoiDuyet.HeaderText = "Người duyệt";
        colPcNguoiDuyet.MinimumWidth = 90;
        colPcNguoiDuyet.Name = "colPcNguoiDuyet";
        colPcNguoiDuyet.ReadOnly = true;
        colPcNguoiDuyet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPcLyDo
        // 
        colPcLyDo.DataPropertyName = "LyDoTuChoi";
        colPcLyDo.FillWeight = 130F;
        colPcLyDo.HeaderText = "Lý do từ chối";
        colPcLyDo.MinimumWidth = 110;
        colPcLyDo.Name = "colPcLyDo";
        colPcLyDo.ReadOnly = true;
        colPcLyDo.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(19, 776);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 8;
        lblBao.UseMnemonic = false;
        // 
        // UcPhanCongGiangDay
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        Name = "UcPhanCongGiangDay";
        Size = new Size(1200, 820);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlTim.ResumeLayout(false);
        pnlTim.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).EndInit();
        pnlTrangLop.ResumeLayout(false);
        pnlTrangLop.PerformLayout();
        pnlTienDo.ResumeLayout(false);
        pnlTienDo.PerformLayout();
        pnlLenhPc.ResumeLayout(false);
        pnlLenhPc.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhanCong).EndInit();
        ResumeLayout(false);
    }
}
