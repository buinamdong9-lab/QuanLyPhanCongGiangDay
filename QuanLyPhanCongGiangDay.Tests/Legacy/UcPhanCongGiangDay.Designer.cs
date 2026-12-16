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
    private TableLayoutPanel pnlPhieuBoMon = null!;
    private Label lblTieuDeBm = null!;
    private FlowLayoutPanel pnlLocBm = null!;
    private Label lblLocHkBm = null!;
    private ComboBox cboLocHkBm = null!;
    private Label lblLocTrangThaiBm = null!;
    private ComboBox cboLocTrangThaiBm = null!;
    private Button btnTaiLaiBm = null!;
    private FlowLayoutPanel pnlLenhBm = null!;
    private Button btnBmPhanCongGv = null!;
    private Button btnBmBoGv = null!;
    private Button btnBmNopKhoa = null!;
    private Button btnBmXuatExcel = null!;
    private Button btnBmInPhieu = null!;
    private Label lblDanhSachPhieuBm = null!;
    private DataGridView dgvPhieuBm = null!;
    private DataGridViewTextBoxColumn colBmMaPhieu = null!;
    private DataGridViewTextBoxColumn colBmHocKy = null!;
    private DataGridViewTextBoxColumn colBmBoMon = null!;
    private DataGridViewTextBoxColumn colBmTienDoGv = null!;
    private DataGridViewTextBoxColumn colBmTienDoTiet = null!;
    private DataGridViewTextBoxColumn colBmHanNop = null!;
    private DataGridViewTextBoxColumn colBmTrangThai = null!;
    private DataGridViewTextBoxColumn colBmLyDo = null!;
    private Label lblChiTietPhieuBm = null!;
    private DataGridView dgvChiTietPhieuBm = null!;
    private DataGridViewTextBoxColumn colBmCtMaMon = null!;
    private DataGridViewTextBoxColumn colBmCtTenMon = null!;
    private DataGridViewTextBoxColumn colBmCtSoTinChi = null!;
    private DataGridViewTextBoxColumn colBmCtTietLt = null!;
    private DataGridViewTextBoxColumn colBmCtTietTh = null!;
    private DataGridViewTextBoxColumn colBmCtSoTietMon = null!;
    private DataGridViewTextBoxColumn colBmCtGiaoVien = null!;
    private DataGridViewTextBoxColumn colBmCtVaiTro = null!;
    private DataGridViewTextBoxColumn colBmCtSoTietPc = null!;
    private DataGridViewTextBoxColumn colBmCtGhiChu = null!;
    private Label lblBaoBm = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle bmAltRowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle bmHeaderStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle bmCellStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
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
        pnlPhieuBoMon = new TableLayoutPanel();
        lblTieuDeBm = new Label();
        pnlLocBm = new FlowLayoutPanel();
        lblLocHkBm = new Label();
        cboLocHkBm = new ComboBox();
        lblLocTrangThaiBm = new Label();
        cboLocTrangThaiBm = new ComboBox();
        btnTaiLaiBm = new Button();
        pnlLenhBm = new FlowLayoutPanel();
        btnBmPhanCongGv = new Button();
        btnBmBoGv = new Button();
        btnBmNopKhoa = new Button();
        btnBmXuatExcel = new Button();
        btnBmInPhieu = new Button();
        lblDanhSachPhieuBm = new Label();
        dgvPhieuBm = new DataGridView();
        colBmMaPhieu = new DataGridViewTextBoxColumn();
        colBmHocKy = new DataGridViewTextBoxColumn();
        colBmBoMon = new DataGridViewTextBoxColumn();
        colBmTienDoGv = new DataGridViewTextBoxColumn();
        colBmTienDoTiet = new DataGridViewTextBoxColumn();
        colBmHanNop = new DataGridViewTextBoxColumn();
        colBmTrangThai = new DataGridViewTextBoxColumn();
        colBmLyDo = new DataGridViewTextBoxColumn();
        lblChiTietPhieuBm = new Label();
        dgvChiTietPhieuBm = new DataGridView();
        colBmCtMaMon = new DataGridViewTextBoxColumn();
        colBmCtTenMon = new DataGridViewTextBoxColumn();
        colBmCtSoTinChi = new DataGridViewTextBoxColumn();
        colBmCtTietLt = new DataGridViewTextBoxColumn();
        colBmCtTietTh = new DataGridViewTextBoxColumn();
        colBmCtSoTietMon = new DataGridViewTextBoxColumn();
        colBmCtGiaoVien = new DataGridViewTextBoxColumn();
        colBmCtVaiTro = new DataGridViewTextBoxColumn();
        colBmCtSoTietPc = new DataGridViewTextBoxColumn();
        colBmCtGhiChu = new DataGridViewTextBoxColumn();
        lblBaoBm = new Label();
        khung.SuspendLayout();
        pnlTim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).BeginInit();
        pnlTrangLop.SuspendLayout();
        pnlTienDo.SuspendLayout();
        pnlLenhPc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhanCong).BeginInit();
        pnlPhieuBoMon.SuspendLayout();
        pnlLocBm.SuspendLayout();
        pnlLenhBm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPhieuBm).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuBm).BeginInit();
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
        lblLop.Location = new Point(19, 116);
        lblLop.Margin = new Padding(3, 4, 3, 2);
        lblLop.Name = "lblLop";
        lblLop.Size = new Size(751, 25);
        lblLop.TabIndex = 2;
        lblLop.Text = "Danh sách lớp học phần";
        lblLop.UseMnemonic = false;
        // 
        // dgvLop
        // 
        dgvLop.AccessibleName = "Danh sách lớp học phần";
        dgvLop.AllowUserToAddRows = false;
        dgvLop.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 245, 239);
        dgvLop.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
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
        dgvLop.Location = new Point(19, 146);
        dgvLop.MinimumSize = new Size(0, 140);
        dgvLop.MultiSelect = false;
        dgvLop.Name = "dgvLop";
        dgvLop.ReadOnly = true;
        dgvLop.RowHeadersVisible = false;
        dgvLop.RowHeadersWidth = 51;
        dgvLop.RowTemplate.Height = 36;
        dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLop.Size = new Size(1162, 274);
        dgvLop.TabIndex = 3;
        dgvLop.CellDoubleClick += Lop_DoubleClick;
        dgvLop.CurrentCellChanged += ChonLop;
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
        pnlTrangLop.Location = new Point(19, 426);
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
        pnlTienDo.Location = new Point(19, 478);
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
        lblTienDo.Size = new Size(421, 25);
        lblTienDo.TabIndex = 0;
        lblTienDo.Text = "Chi tiết phân công";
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
        pnlLenhPc.Location = new Point(19, 511);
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
        dgvPhanCong.Location = new Point(19, 561);
        dgvPhanCong.MinimumSize = new Size(0, 120);
        dgvPhanCong.MultiSelect = false;
        dgvPhanCong.Name = "dgvPhanCong";
        dgvPhanCong.ReadOnly = true;
        dgvPhanCong.RowHeadersVisible = false;
        dgvPhanCong.RowHeadersWidth = 51;
        dgvPhanCong.RowTemplate.Height = 36;
        dgvPhanCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhanCong.Size = new Size(1162, 214);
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
        dataGridViewCellStyle5.Format = "dd/MM/yyyy";
        colPcNgay.DefaultCellStyle = dataGridViewCellStyle5;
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
        lblBao.Location = new Point(19, 778);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 25);
        lblBao.TabIndex = 8;
        lblBao.UseMnemonic = false;
        // 
        // pnlPhieuBoMon
        // 
        pnlPhieuBoMon.BackColor = Color.FromArgb(243, 245, 239);
        pnlPhieuBoMon.ColumnCount = 1;
        pnlPhieuBoMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlPhieuBoMon.Controls.Add(lblTieuDeBm, 0, 0);
        pnlPhieuBoMon.Controls.Add(pnlLocBm, 0, 1);
        pnlPhieuBoMon.Controls.Add(pnlLenhBm, 0, 2);
        pnlPhieuBoMon.Controls.Add(lblDanhSachPhieuBm, 0, 3);
        pnlPhieuBoMon.Controls.Add(dgvPhieuBm, 0, 4);
        pnlPhieuBoMon.Controls.Add(lblChiTietPhieuBm, 0, 5);
        pnlPhieuBoMon.Controls.Add(dgvChiTietPhieuBm, 0, 6);
        pnlPhieuBoMon.Controls.Add(lblBaoBm, 0, 7);
        pnlPhieuBoMon.Dock = DockStyle.Fill;
        pnlPhieuBoMon.Location = new Point(0, 0);
        pnlPhieuBoMon.Name = "pnlPhieuBoMon";
        pnlPhieuBoMon.Padding = new Padding(16);
        pnlPhieuBoMon.RowCount = 8;
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        pnlPhieuBoMon.RowStyles.Add(new RowStyle());
        pnlPhieuBoMon.Size = new Size(1200, 820);
        pnlPhieuBoMon.TabIndex = 1;
        pnlPhieuBoMon.Visible = false;
        // 
        // lblTieuDeBm
        // 
        lblTieuDeBm.AutoSize = true;
        lblTieuDeBm.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTieuDeBm.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDeBm.Location = new Point(16, 16);
        lblTieuDeBm.Margin = new Padding(0, 0, 0, 8);
        lblTieuDeBm.Name = "lblTieuDeBm";
        lblTieuDeBm.Size = new Size(422, 46);
        lblTieuDeBm.TabIndex = 0;
        lblTieuDeBm.Text = "PHÂN CÔNG GIẢNG DẠY";
        // 
        // pnlLocBm
        // 
        pnlLocBm.AutoSize = true;
        pnlLocBm.Controls.Add(lblLocHkBm);
        pnlLocBm.Controls.Add(cboLocHkBm);
        pnlLocBm.Controls.Add(lblLocTrangThaiBm);
        pnlLocBm.Controls.Add(cboLocTrangThaiBm);
        pnlLocBm.Controls.Add(btnTaiLaiBm);
        pnlLocBm.Dock = DockStyle.Fill;
        pnlLocBm.Location = new Point(16, 70);
        pnlLocBm.Margin = new Padding(0, 0, 0, 6);
        pnlLocBm.Name = "pnlLocBm";
        pnlLocBm.Size = new Size(1168, 45);
        pnlLocBm.TabIndex = 1;
        // 
        // lblLocHkBm
        // 
        lblLocHkBm.AutoSize = true;
        lblLocHkBm.Font = new Font("Segoe UI", 11F);
        lblLocHkBm.Location = new Point(0, 7);
        lblLocHkBm.Margin = new Padding(0, 7, 4, 0);
        lblLocHkBm.Name = "lblLocHkBm";
        lblLocHkBm.Size = new Size(72, 25);
        lblLocHkBm.TabIndex = 0;
        lblLocHkBm.Text = "Học kỳ:";
        // 
        // cboLocHkBm
        // 
        cboLocHkBm.DisplayMember = "HienThi";
        cboLocHkBm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHkBm.Font = new Font("Segoe UI", 11F);
        cboLocHkBm.Location = new Point(76, 3);
        cboLocHkBm.Margin = new Padding(0, 3, 14, 3);
        cboLocHkBm.Name = "cboLocHkBm";
        cboLocHkBm.Size = new Size(210, 33);
        cboLocHkBm.TabIndex = 1;
        cboLocHkBm.ValueMember = "MaHK";
        cboLocHkBm.SelectedIndexChanged += BmLoc_SelectedIndexChanged;
        // 
        // lblLocTrangThaiBm
        // 
        lblLocTrangThaiBm.AutoSize = true;
        lblLocTrangThaiBm.Font = new Font("Segoe UI", 11F);
        lblLocTrangThaiBm.Location = new Point(300, 7);
        lblLocTrangThaiBm.Margin = new Padding(0, 7, 4, 0);
        lblLocTrangThaiBm.Name = "lblLocTrangThaiBm";
        lblLocTrangThaiBm.Size = new Size(100, 25);
        lblLocTrangThaiBm.TabIndex = 2;
        lblLocTrangThaiBm.Text = "Trạng thái:";
        // 
        // cboLocTrangThaiBm
        // 
        cboLocTrangThaiBm.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThaiBm.Font = new Font("Segoe UI", 11F);
        cboLocTrangThaiBm.Items.AddRange(new object[] { "Tất cả trạng thái", "Chờ duyệt", "Cần chỉnh sửa", "Đã duyệt" });
        cboLocTrangThaiBm.Location = new Point(404, 3);
        cboLocTrangThaiBm.Margin = new Padding(0, 3, 14, 3);
        cboLocTrangThaiBm.Name = "cboLocTrangThaiBm";
        cboLocTrangThaiBm.Size = new Size(185, 33);
        cboLocTrangThaiBm.TabIndex = 3;
        cboLocTrangThaiBm.SelectedIndexChanged += BmLoc_SelectedIndexChanged;
        // 
        // btnTaiLaiBm
        // 
        btnTaiLaiBm.FlatStyle = FlatStyle.Flat;
        btnTaiLaiBm.Font = new Font("Segoe UI", 11F);
        btnTaiLaiBm.Location = new Point(603, 2);
        btnTaiLaiBm.Margin = new Padding(0, 2, 0, 2);
        btnTaiLaiBm.Name = "btnTaiLaiBm";
        btnTaiLaiBm.Size = new Size(96, 34);
        btnTaiLaiBm.TabIndex = 4;
        btnTaiLaiBm.Text = "Tải lại";
        btnTaiLaiBm.Click += BmTaiLai_Click;
        // 
        // pnlLenhBm
        // 
        pnlLenhBm.AutoSize = true;
        pnlLenhBm.Controls.Add(btnBmPhanCongGv);
        pnlLenhBm.Controls.Add(btnBmBoGv);
        pnlLenhBm.Controls.Add(btnBmNopKhoa);
        pnlLenhBm.Controls.Add(btnBmXuatExcel);
        pnlLenhBm.Controls.Add(btnBmInPhieu);
        pnlLenhBm.Dock = DockStyle.Fill;
        pnlLenhBm.Location = new Point(16, 121);
        pnlLenhBm.Margin = new Padding(0, 0, 0, 8);
        pnlLenhBm.Name = "pnlLenhBm";
        pnlLenhBm.Size = new Size(1168, 42);
        pnlLenhBm.TabIndex = 2;
        // 
        // btnBmPhanCongGv
        // 
        btnBmPhanCongGv.BackColor = Color.FromArgb(53, 78, 50);
        btnBmPhanCongGv.FlatStyle = FlatStyle.Flat;
        btnBmPhanCongGv.Font = new Font("Segoe UI", 11F);
        btnBmPhanCongGv.ForeColor = Color.White;
        btnBmPhanCongGv.Location = new Point(0, 2);
        btnBmPhanCongGv.Margin = new Padding(0, 2, 6, 2);
        btnBmPhanCongGv.Name = "btnBmPhanCongGv";
        btnBmPhanCongGv.Size = new Size(152, 36);
        btnBmPhanCongGv.TabIndex = 0;
        btnBmPhanCongGv.Text = "Phân công GV";
        btnBmPhanCongGv.UseVisualStyleBackColor = false;
        btnBmPhanCongGv.Click += BmPhanCongGv_Click;
        // 
        // btnBmBoGv
        // 
        btnBmBoGv.FlatStyle = FlatStyle.Flat;
        btnBmBoGv.Font = new Font("Segoe UI", 11F);
        btnBmBoGv.Location = new Point(146, 2);
        btnBmBoGv.Margin = new Padding(0, 2, 6, 2);
        btnBmBoGv.Name = "btnBmBoGv";
        btnBmBoGv.Size = new Size(96, 36);
        btnBmBoGv.TabIndex = 1;
        btnBmBoGv.Text = "Bỏ GV";
        btnBmBoGv.Click += BmBoGv_Click;
        // 
        // btnBmNopKhoa
        // 
        btnBmNopKhoa.BackColor = Color.FromArgb(46, 108, 72);
        btnBmNopKhoa.FlatStyle = FlatStyle.Flat;
        btnBmNopKhoa.Font = new Font("Segoe UI", 11F);
        btnBmNopKhoa.ForeColor = Color.White;
        btnBmNopKhoa.Location = new Point(244, 2);
        btnBmNopKhoa.Margin = new Padding(0, 2, 6, 2);
        btnBmNopKhoa.Name = "btnBmNopKhoa";
        btnBmNopKhoa.Size = new Size(142, 36);
        btnBmNopKhoa.TabIndex = 2;
        btnBmNopKhoa.Text = "Nộp lên Khoa";
        btnBmNopKhoa.UseVisualStyleBackColor = false;
        btnBmNopKhoa.Click += BmNopKhoa_Click;
        // 
        // btnBmXuatExcel
        // 
        btnBmXuatExcel.FlatStyle = FlatStyle.Flat;
        btnBmXuatExcel.Font = new Font("Segoe UI", 11F);
        btnBmXuatExcel.Location = new Point(380, 2);
        btnBmXuatExcel.Margin = new Padding(0, 2, 6, 2);
        btnBmXuatExcel.Name = "btnBmXuatExcel";
        btnBmXuatExcel.Size = new Size(116, 36);
        btnBmXuatExcel.TabIndex = 3;
        btnBmXuatExcel.Text = "Xuất Excel";
        btnBmXuatExcel.Click += BmXuatExcel_Click;
        // 
        // btnBmInPhieu
        // 
        btnBmInPhieu.FlatStyle = FlatStyle.Flat;
        btnBmInPhieu.Font = new Font("Segoe UI", 11F);
        btnBmInPhieu.Location = new Point(481, 2);
        btnBmInPhieu.Margin = new Padding(0, 2, 0, 2);
        btnBmInPhieu.Name = "btnBmInPhieu";
        btnBmInPhieu.Size = new Size(104, 36);
        btnBmInPhieu.TabIndex = 4;
        btnBmInPhieu.Text = "In phiếu";
        btnBmInPhieu.Click += BmInPhieu_Click;
        // 
        // lblDanhSachPhieuBm
        // 
        lblDanhSachPhieuBm.AutoSize = true;
        lblDanhSachPhieuBm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDanhSachPhieuBm.ForeColor = Color.FromArgb(35, 61, 36);
        lblDanhSachPhieuBm.Location = new Point(16, 173);
        lblDanhSachPhieuBm.Margin = new Padding(0, 2, 0, 4);
        lblDanhSachPhieuBm.Name = "lblDanhSachPhieuBm";
        lblDanhSachPhieuBm.Size = new Size(503, 25);
        lblDanhSachPhieuBm.TabIndex = 3;
        lblDanhSachPhieuBm.Text = "Danh sách Phiếu phân công";
        // 
        // dgvPhieuBm
        // 
        bmAltRowStyle.BackColor = Color.FromArgb(248, 250, 245);
        bmHeaderStyle.BackColor = Color.FromArgb(53, 78, 50);
        bmHeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        bmHeaderStyle.ForeColor = Color.White;
        bmHeaderStyle.Padding = new Padding(6, 0, 6, 0);
        bmHeaderStyle.SelectionBackColor = Color.FromArgb(53, 78, 50);
        bmHeaderStyle.SelectionForeColor = Color.White;
        bmCellStyle.BackColor = Color.White;
        bmCellStyle.ForeColor = Color.FromArgb(30, 38, 29);
        bmCellStyle.Padding = new Padding(6, 2, 6, 2);
        bmCellStyle.SelectionBackColor = Color.FromArgb(222, 233, 207);
        bmCellStyle.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dgvPhieuBm.AllowUserToAddRows = false;
        dgvPhieuBm.AllowUserToDeleteRows = false;
        dgvPhieuBm.AlternatingRowsDefaultCellStyle = bmAltRowStyle;
        dgvPhieuBm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPhieuBm.BackgroundColor = Color.White;
        dgvPhieuBm.BorderStyle = BorderStyle.FixedSingle;
        dgvPhieuBm.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvPhieuBm.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvPhieuBm.ColumnHeadersDefaultCellStyle = bmHeaderStyle;
        dgvPhieuBm.ColumnHeadersHeight = 38;
        dgvPhieuBm.Columns.AddRange(new DataGridViewColumn[] { colBmMaPhieu, colBmHocKy, colBmBoMon, colBmTienDoGv, colBmTienDoTiet, colBmHanNop, colBmTrangThai, colBmLyDo });
        dgvPhieuBm.DefaultCellStyle = bmCellStyle;
        dgvPhieuBm.Dock = DockStyle.Fill;
        dgvPhieuBm.EnableHeadersVisualStyles = false;
        dgvPhieuBm.Font = new Font("Segoe UI", 11F);
        dgvPhieuBm.GridColor = Color.FromArgb(205, 213, 199);
        dgvPhieuBm.Location = new Point(16, 202);
        dgvPhieuBm.Margin = new Padding(0, 0, 0, 8);
        dgvPhieuBm.MultiSelect = false;
        dgvPhieuBm.Name = "dgvPhieuBm";
        dgvPhieuBm.ReadOnly = true;
        dgvPhieuBm.RowHeadersVisible = false;
        dgvPhieuBm.RowHeadersWidth = 51;
        dgvPhieuBm.RowTemplate.Height = 36;
        dgvPhieuBm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPhieuBm.Size = new Size(1168, 218);
        dgvPhieuBm.TabIndex = 4;
        dgvPhieuBm.SelectionChanged += BmPhieu_SelectionChanged;
        // 
        // colBmMaPhieu
        // 
        colBmMaPhieu.DataPropertyName = "MaPhieu";
        colBmMaPhieu.FillWeight = 38F;
        colBmMaPhieu.HeaderText = "Mã";
        colBmMaPhieu.MinimumWidth = 6;
        colBmMaPhieu.Name = "colBmMaPhieu";
        colBmMaPhieu.ReadOnly = true;
        // 
        // colBmHocKy
        // 
        colBmHocKy.DataPropertyName = "TenHK";
        colBmHocKy.FillWeight = 95F;
        colBmHocKy.HeaderText = "Học kỳ";
        colBmHocKy.MinimumWidth = 6;
        colBmHocKy.Name = "colBmHocKy";
        colBmHocKy.ReadOnly = true;
        // 
        // colBmBoMon
        // 
        colBmBoMon.DataPropertyName = "TenBM";
        colBmBoMon.FillWeight = 125F;
        colBmBoMon.HeaderText = "Bộ môn";
        colBmBoMon.MinimumWidth = 6;
        colBmBoMon.Name = "colBmBoMon";
        colBmBoMon.ReadOnly = true;
        // 
        // colBmTienDoGv
        // 
        colBmTienDoGv.DataPropertyName = "TienDoBoMon";
        colBmTienDoGv.FillWeight = 75F;
        colBmTienDoGv.HeaderText = "Đã gán GV";
        colBmTienDoGv.MinimumWidth = 6;
        colBmTienDoGv.Name = "colBmTienDoGv";
        colBmTienDoGv.ReadOnly = true;
        // 
        // colBmTienDoTiet
        // 
        colBmTienDoTiet.DataPropertyName = "TienDoTiet";
        colBmTienDoTiet.FillWeight = 75F;
        colBmTienDoTiet.HeaderText = "Tiết PC/Môn";
        colBmTienDoTiet.MinimumWidth = 6;
        colBmTienDoTiet.Name = "colBmTienDoTiet";
        colBmTienDoTiet.ReadOnly = true;
        // 
        // colBmHanNop
        // 
        colBmHanNop.DataPropertyName = "HanNopHienThi";
        colBmHanNop.FillWeight = 72F;
        colBmHanNop.HeaderText = "Hạn nộp";
        colBmHanNop.MinimumWidth = 6;
        colBmHanNop.Name = "colBmHanNop";
        colBmHanNop.ReadOnly = true;
        // 
        // colBmTrangThai
        // 
        colBmTrangThai.DataPropertyName = "TrangThai";
        colBmTrangThai.FillWeight = 120F;
        colBmTrangThai.HeaderText = "Trạng thái";
        colBmTrangThai.MinimumWidth = 6;
        colBmTrangThai.Name = "colBmTrangThai";
        colBmTrangThai.ReadOnly = true;
        // 
        // colBmLyDo
        // 
        colBmLyDo.DataPropertyName = "GhiChu";
        colBmLyDo.FillWeight = 130F;
        colBmLyDo.HeaderText = "Ghi chú";
        colBmLyDo.MinimumWidth = 6;
        colBmLyDo.Name = "colBmLyDo";
        colBmLyDo.ReadOnly = true;
        // 
        // lblChiTietPhieuBm
        // 
        lblChiTietPhieuBm.AutoSize = true;
        lblChiTietPhieuBm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblChiTietPhieuBm.ForeColor = Color.FromArgb(35, 61, 36);
        lblChiTietPhieuBm.Location = new Point(16, 430);
        lblChiTietPhieuBm.Margin = new Padding(0, 2, 0, 4);
        lblChiTietPhieuBm.Name = "lblChiTietPhieuBm";
        lblChiTietPhieuBm.Size = new Size(668, 25);
        lblChiTietPhieuBm.TabIndex = 5;
        lblChiTietPhieuBm.Text = "Chi tiết phân công";
        // 
        // dgvChiTietPhieuBm
        // 
        dgvChiTietPhieuBm.AllowUserToAddRows = false;
        dgvChiTietPhieuBm.AllowUserToDeleteRows = false;
        dgvChiTietPhieuBm.AlternatingRowsDefaultCellStyle = bmAltRowStyle;
        dgvChiTietPhieuBm.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietPhieuBm.BackgroundColor = Color.White;
        dgvChiTietPhieuBm.BorderStyle = BorderStyle.FixedSingle;
        dgvChiTietPhieuBm.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvChiTietPhieuBm.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvChiTietPhieuBm.ColumnHeadersDefaultCellStyle = bmHeaderStyle;
        dgvChiTietPhieuBm.ColumnHeadersHeight = 38;
        dgvChiTietPhieuBm.Columns.AddRange(new DataGridViewColumn[] { colBmCtMaMon, colBmCtTenMon, colBmCtSoTinChi, colBmCtTietLt, colBmCtTietTh, colBmCtSoTietMon, colBmCtGiaoVien, colBmCtVaiTro, colBmCtSoTietPc, colBmCtGhiChu });
        dgvChiTietPhieuBm.DefaultCellStyle = bmCellStyle;
        dgvChiTietPhieuBm.Dock = DockStyle.Fill;
        dgvChiTietPhieuBm.EnableHeadersVisualStyles = false;
        dgvChiTietPhieuBm.Font = new Font("Segoe UI", 11F);
        dgvChiTietPhieuBm.GridColor = Color.FromArgb(205, 213, 199);
        dgvChiTietPhieuBm.Location = new Point(16, 459);
        dgvChiTietPhieuBm.Margin = new Padding(0);
        dgvChiTietPhieuBm.MultiSelect = false;
        dgvChiTietPhieuBm.Name = "dgvChiTietPhieuBm";
        dgvChiTietPhieuBm.ReadOnly = true;
        dgvChiTietPhieuBm.RowHeadersVisible = false;
        dgvChiTietPhieuBm.RowHeadersWidth = 51;
        dgvChiTietPhieuBm.RowTemplate.Height = 36;
        dgvChiTietPhieuBm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietPhieuBm.Size = new Size(1168, 313);
        dgvChiTietPhieuBm.TabIndex = 6;
        dgvChiTietPhieuBm.CellDoubleClick += BmChiTiet_CellDoubleClick;
        dgvChiTietPhieuBm.SelectionChanged += BmChiTiet_SelectionChanged;
        // 
        // colBmCtMaMon
        // 
        colBmCtMaMon.DataPropertyName = "MaMH";
        colBmCtMaMon.FillWeight = 58F;
        colBmCtMaMon.HeaderText = "Mã môn";
        colBmCtMaMon.MinimumWidth = 6;
        colBmCtMaMon.Name = "colBmCtMaMon";
        colBmCtMaMon.ReadOnly = true;
        // 
        // colBmCtTenMon
        // 
        colBmCtTenMon.DataPropertyName = "TenMH";
        colBmCtTenMon.FillWeight = 175F;
        colBmCtTenMon.HeaderText = "Tên môn học";
        colBmCtTenMon.MinimumWidth = 6;
        colBmCtTenMon.Name = "colBmCtTenMon";
        colBmCtTenMon.ReadOnly = true;
        // 
        // colBmCtSoTinChi
        // 
        colBmCtSoTinChi.DataPropertyName = "SoTinChi";
        colBmCtSoTinChi.FillWeight = 38F;
        colBmCtSoTinChi.HeaderText = "TC";
        colBmCtSoTinChi.MinimumWidth = 6;
        colBmCtSoTinChi.Name = "colBmCtSoTinChi";
        colBmCtSoTinChi.ReadOnly = true;
        // 
        // colBmCtTietLt
        // 
        colBmCtTietLt.DataPropertyName = "SoTietLT";
        colBmCtTietLt.FillWeight = 40F;
        colBmCtTietLt.HeaderText = "LT";
        colBmCtTietLt.MinimumWidth = 6;
        colBmCtTietLt.Name = "colBmCtTietLt";
        colBmCtTietLt.ReadOnly = true;
        // 
        // colBmCtTietTh
        // 
        colBmCtTietTh.DataPropertyName = "SoTietTH";
        colBmCtTietTh.FillWeight = 40F;
        colBmCtTietTh.HeaderText = "TH";
        colBmCtTietTh.MinimumWidth = 6;
        colBmCtTietTh.Name = "colBmCtTietTh";
        colBmCtTietTh.ReadOnly = true;
        // 
        // colBmCtSoTietMon
        // 
        colBmCtSoTietMon.DataPropertyName = "SoTietMon";
        colBmCtSoTietMon.FillWeight = 58F;
        colBmCtSoTietMon.HeaderText = "Tiết môn";
        colBmCtSoTietMon.MinimumWidth = 6;
        colBmCtSoTietMon.Name = "colBmCtSoTietMon";
        colBmCtSoTietMon.ReadOnly = true;
        // 
        // colBmCtGiaoVien
        // 
        colBmCtGiaoVien.DataPropertyName = "GiaoVienHienThi";
        colBmCtGiaoVien.FillWeight = 175F;
        colBmCtGiaoVien.HeaderText = "Giảng viên phân công";
        colBmCtGiaoVien.MinimumWidth = 6;
        colBmCtGiaoVien.Name = "colBmCtGiaoVien";
        colBmCtGiaoVien.ReadOnly = true;
        // 
        // colBmCtVaiTro
        // 
        colBmCtVaiTro.DataPropertyName = "VaiTro";
        colBmCtVaiTro.FillWeight = 78F;
        colBmCtVaiTro.HeaderText = "Vai trò";
        colBmCtVaiTro.MinimumWidth = 6;
        colBmCtVaiTro.Name = "colBmCtVaiTro";
        colBmCtVaiTro.ReadOnly = true;
        // 
        // colBmCtSoTietPc
        // 
        colBmCtSoTietPc.DataPropertyName = "SoTietPhanCong";
        colBmCtSoTietPc.FillWeight = 58F;
        colBmCtSoTietPc.HeaderText = "Tiết PC";
        colBmCtSoTietPc.MinimumWidth = 6;
        colBmCtSoTietPc.Name = "colBmCtSoTietPc";
        colBmCtSoTietPc.ReadOnly = true;
        // 
        // colBmCtGhiChu
        // 
        colBmCtGhiChu.DataPropertyName = "GhiChu";
        colBmCtGhiChu.FillWeight = 105F;
        colBmCtGhiChu.HeaderText = "Ghi chú";
        colBmCtGhiChu.MinimumWidth = 6;
        colBmCtGhiChu.Name = "colBmCtGhiChu";
        colBmCtGhiChu.ReadOnly = true;
        // 
        // lblBaoBm
        // 
        lblBaoBm.AutoSize = true;
        lblBaoBm.Dock = DockStyle.Fill;
        lblBaoBm.Font = new Font("Segoe UI", 11F);
        lblBaoBm.Location = new Point(16, 778);
        lblBaoBm.Margin = new Padding(0, 6, 0, 0);
        lblBaoBm.Name = "lblBaoBm";
        lblBaoBm.Size = new Size(1168, 26);
        lblBaoBm.TabIndex = 7;
        // 
        // UcPhanCongGiangDay
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(pnlPhieuBoMon);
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
        pnlPhieuBoMon.ResumeLayout(false);
        pnlPhieuBoMon.PerformLayout();
        pnlLocBm.ResumeLayout(false);
        pnlLocBm.PerformLayout();
        pnlLenhBm.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPhieuBm).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietPhieuBm).EndInit();
        ResumeLayout(false);
    }
}
