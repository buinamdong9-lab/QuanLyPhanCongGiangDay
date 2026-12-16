namespace QuanLyPhanCongGiangDay.GUI;

partial class UcThongKe
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private Panel pnlLocVien = null!;
    private FlowLayoutPanel pnlLoc = null!;
    private ComboBox cboLocHocKy = null!;
    private ComboBox cboLocKhoa = null!;
    private ComboBox cboLocBoMon = null!;
    private ComboBox cboLocGiaoVien = null!;
    private Button btnLoc = null!;
    private Button btnMoi = null!;
    private Button btnXuatExcel = null!;
    private Button btnIn = null!;
    private Button btnPhanTichAi = null!;
    private FlowLayoutPanel pnlLoai = null!;
    private Button btnBcTongQuan = null!;
    private Button btnBcKhoiLuong = null!;
    private Button btnBcThieuTiet = null!;
    private Button btnBcPhong = null!;
    private Button btnBcMon = null!;
    private Button btnBcTongHop = null!;
    private Button btnDinhMuc = null!;
    private FlowLayoutPanel pnlKpi = null!;
    private Label lblKpiGv = null!;
    private Label lblKpiTiet = null!;
    private Label lblKpiTb = null!;
    private Panel pnlBieuDo = null!;
    private Panel pnlNoiDungBang = null!;
    private UcDashboard ucDashboard = null!;
    private DataGridView dgvBaoCao = null!;
    private DataGridViewTextBoxColumn colMaGV = null!;
    private DataGridViewTextBoxColumn colHoTen = null!;
    private DataGridViewTextBoxColumn colHocVi = null!;
    private DataGridViewTextBoxColumn colTenBM = null!;
    private DataGridViewTextBoxColumn colTrangThai = null!;
    private DataGridViewTextBoxColumn colSoLop = null!;
    private DataGridViewTextBoxColumn colTietGC = null!;
    private DataGridViewTextBoxColumn colTietTG = null!;
    private DataGridViewTextBoxColumn colTongTiet = null!;
    private DataGridViewTextBoxColumn colDinhMuc = null!;
    private TableLayoutPanel pnlCuoi = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlLocVien = new Panel();
        pnlLoc = new FlowLayoutPanel();
        cboLocHocKy = new ComboBox();
        cboLocKhoa = new ComboBox();
        cboLocBoMon = new ComboBox();
        cboLocGiaoVien = new ComboBox();
        btnLoc = new Button();
        btnMoi = new Button();
        btnXuatExcel = new Button();
        btnIn = new Button();
        btnPhanTichAi = new Button();
        pnlLoai = new FlowLayoutPanel();
        btnBcTongQuan = new Button();
        btnBcKhoiLuong = new Button();
        btnBcThieuTiet = new Button();
        btnBcPhong = new Button();
        btnBcMon = new Button();
        btnBcTongHop = new Button();
        btnDinhMuc = new Button();
        pnlKpi = new FlowLayoutPanel();
        lblKpiGv = new Label();
        lblKpiTiet = new Label();
        lblKpiTb = new Label();
        pnlBieuDo = new Panel();
        pnlNoiDungBang = new Panel();
        ucDashboard = new UcDashboard();
        dgvBaoCao = new DataGridView();
        colMaGV = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colHocVi = new DataGridViewTextBoxColumn();
        colTenBM = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colSoLop = new DataGridViewTextBoxColumn();
        colTietGC = new DataGridViewTextBoxColumn();
        colTietTG = new DataGridViewTextBoxColumn();
        colTongTiet = new DataGridViewTextBoxColumn();
        colDinhMuc = new DataGridViewTextBoxColumn();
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
        pnlLocVien.SuspendLayout();
        pnlLoc.SuspendLayout();
        pnlLoai.SuspendLayout();
        pnlKpi.SuspendLayout();
        pnlBieuDo.SuspendLayout();
        pnlNoiDungBang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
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
        khung.Controls.Add(pnlLocVien, 0, 1);
        khung.Controls.Add(pnlLoai, 0, 2);
        khung.Controls.Add(pnlKpi, 0, 3);
        khung.Controls.Add(pnlBieuDo, 0, 4);
        khung.Controls.Add(pnlNoiDungBang, 0, 5);
        khung.Controls.Add(pnlCuoi, 0, 6);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 7;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 158F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(1060, 720);
        khung.TabIndex = 0;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Location = new Point(19, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(289, 40);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "Thống kê giảng dạy";
        // 
        // pnlLocVien
        // 
        pnlLocVien.AutoSize = true;
        pnlLocVien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLocVien.BackColor = Color.White;
        pnlLocVien.BorderStyle = BorderStyle.FixedSingle;
        pnlLocVien.Controls.Add(pnlLoc);
        pnlLocVien.Dock = DockStyle.Fill;
        pnlLocVien.Location = new Point(19, 59);
        pnlLocVien.Margin = new Padding(0, 0, 0, 8);
        pnlLocVien.Name = "pnlLocVien";
        pnlLocVien.Padding = new Padding(10, 6, 10, 6);
        pnlLocVien.Size = new Size(1022, 41);
        pnlLocVien.TabIndex = 1;
        // 
        // pnlLoc
        // 
        pnlLoc.AutoSize = true;
        pnlLoc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLoc.Controls.Add(cboLocHocKy);
        pnlLoc.Controls.Add(cboLocKhoa);
        pnlLoc.Controls.Add(cboLocBoMon);
        pnlLoc.Controls.Add(cboLocGiaoVien);
        pnlLoc.Controls.Add(btnLoc);
        pnlLoc.Controls.Add(btnMoi);
        pnlLoc.Controls.Add(btnXuatExcel);
        pnlLoc.Controls.Add(btnIn);
        pnlLoc.Controls.Add(btnPhanTichAi);
        pnlLoc.Dock = DockStyle.Fill;
        pnlLoc.Location = new Point(0, 0);
        pnlLoc.Name = "pnlLoc";
        pnlLoc.Size = new Size(1022, 41);
        pnlLoc.TabIndex = 0;
        // 
        // cboLocHocKy
        // 
        cboLocHocKy.AccessibleName = "Học kỳ";
        cboLocHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocHocKy.Location = new Point(3, 3);
        cboLocHocKy.Name = "cboLocHocKy";
        cboLocHocKy.Size = new Size(155, 31);
        cboLocHocKy.TabIndex = 0;
        // 
        // cboLocKhoa
        // 
        cboLocKhoa.AccessibleName = "Khoa";
        cboLocKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocKhoa.Location = new Point(164, 3);
        cboLocKhoa.Name = "cboLocKhoa";
        cboLocKhoa.Size = new Size(155, 31);
        cboLocKhoa.TabIndex = 1;
        // 
        // cboLocBoMon
        // 
        cboLocBoMon.AccessibleName = "Bộ môn";
        cboLocBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocBoMon.Location = new Point(325, 3);
        cboLocBoMon.Name = "cboLocBoMon";
        cboLocBoMon.Size = new Size(155, 31);
        cboLocBoMon.TabIndex = 2;
        // 
        // cboLocGiaoVien
        // 
        cboLocGiaoVien.AccessibleName = "Giáo viên";
        cboLocGiaoVien.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocGiaoVien.Location = new Point(486, 3);
        cboLocGiaoVien.Name = "cboLocGiaoVien";
        cboLocGiaoVien.Size = new Size(155, 31);
        cboLocGiaoVien.TabIndex = 3;
        // 
        // btnLoc
        // 
        btnLoc.AutoSize = true;
        btnLoc.BackColor = Color.FromArgb(53, 78, 50);
        btnLoc.FlatAppearance.BorderSize = 0;
        btnLoc.FlatStyle = FlatStyle.Flat;
        btnLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLoc.ForeColor = Color.White;
        btnLoc.Location = new Point(647, 3);
        btnLoc.Name = "btnLoc";
        btnLoc.Size = new Size(88, 35);
        btnLoc.TabIndex = 4;
        btnLoc.Text = "Áp dụng";
        btnLoc.UseVisualStyleBackColor = false;
        // 
        // btnMoi
        // 
        btnMoi.AutoSize = true;
        btnMoi.BackColor = Color.White;
        btnMoi.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnMoi.FlatStyle = FlatStyle.Flat;
        btnMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMoi.ForeColor = Color.FromArgb(35, 61, 36);
        btnMoi.Location = new Point(741, 3);
        btnMoi.Name = "btnMoi";
        btnMoi.Size = new Size(75, 35);
        btnMoi.TabIndex = 5;
        btnMoi.Text = "Đặt lại";
        btnMoi.UseVisualStyleBackColor = false;
        // 
        // btnXuatExcel
        // 
        btnXuatExcel.AutoSize = true;
        btnXuatExcel.BackColor = Color.White;
        btnXuatExcel.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnXuatExcel.FlatStyle = FlatStyle.Flat;
        btnXuatExcel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnXuatExcel.ForeColor = Color.FromArgb(35, 61, 36);
        btnXuatExcel.Location = new Point(822, 3);
        btnXuatExcel.Name = "btnXuatExcel";
        btnXuatExcel.Size = new Size(102, 35);
        btnXuatExcel.TabIndex = 6;
        btnXuatExcel.Text = "Xuất Excel";
        btnXuatExcel.UseVisualStyleBackColor = false;
        // 
        // btnIn
        // 
        btnIn.AutoSize = true;
        btnIn.BackColor = Color.White;
        btnIn.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnIn.FlatStyle = FlatStyle.Flat;
        btnIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnIn.ForeColor = Color.FromArgb(35, 61, 36);
        btnIn.Location = new Point(930, 3);
        btnIn.Name = "btnIn";
        btnIn.Size = new Size(55, 35);
        btnIn.TabIndex = 7;
        btnIn.Text = "In";
        btnIn.UseVisualStyleBackColor = false;
        // 
        // btnPhanTichAi
        // 
        btnPhanTichAi.AutoSize = true;
        btnPhanTichAi.BackColor = Color.FromArgb(89, 107, 59);
        btnPhanTichAi.FlatAppearance.BorderSize = 0;
        btnPhanTichAi.FlatStyle = FlatStyle.Flat;
        btnPhanTichAi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPhanTichAi.ForeColor = Color.White;
        btnPhanTichAi.Location = new Point(991, 3);
        btnPhanTichAi.Name = "btnPhanTichAi";
        btnPhanTichAi.Size = new Size(106, 35);
        btnPhanTichAi.TabIndex = 8;
        btnPhanTichAi.Text = "Phân tích AI";
        btnPhanTichAi.UseVisualStyleBackColor = false;
        // 
        // pnlLoai
        // 
        pnlLoai.AutoSize = true;
        pnlLoai.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLoai.Controls.Add(btnBcTongQuan);
        pnlLoai.Controls.Add(btnBcKhoiLuong);
        pnlLoai.Controls.Add(btnBcThieuTiet);
        pnlLoai.Controls.Add(btnBcPhong);
        pnlLoai.Controls.Add(btnBcMon);
        pnlLoai.Controls.Add(btnBcTongHop);
        pnlLoai.Controls.Add(btnDinhMuc);
        pnlLoai.Dock = DockStyle.Fill;
        pnlLoai.Location = new Point(19, 106);
        pnlLoai.Name = "pnlLoai";
        pnlLoai.Size = new Size(1022, 41);
        pnlLoai.TabIndex = 2;
        // 
        // btnBcTongQuan
        // 
        btnBcTongQuan.AutoSize = true;
        btnBcTongQuan.BackColor = Color.White;
        btnBcTongQuan.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcTongQuan.FlatStyle = FlatStyle.Flat;
        btnBcTongQuan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcTongQuan.Location = new Point(3, 3);
        btnBcTongQuan.Name = "btnBcTongQuan";
        btnBcTongQuan.Size = new Size(165, 35);
        btnBcTongQuan.TabIndex = 0;
        btnBcTongQuan.Tag = "TongQuan";
        btnBcTongQuan.Text = "Tổng quan đào tạo";
        btnBcTongQuan.UseVisualStyleBackColor = false;
        // 
        // btnBcKhoiLuong
        // 
        btnBcKhoiLuong.AutoSize = true;
        btnBcKhoiLuong.BackColor = Color.White;
        btnBcKhoiLuong.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcKhoiLuong.FlatStyle = FlatStyle.Flat;
        btnBcKhoiLuong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcKhoiLuong.Location = new Point(3, 3);
        btnBcKhoiLuong.Name = "btnBcKhoiLuong";
        btnBcKhoiLuong.Size = new Size(179, 35);
        btnBcKhoiLuong.TabIndex = 0;
        btnBcKhoiLuong.Tag = "KhoiLuongGV";
        btnBcKhoiLuong.Text = "Khối lượng giáo viên";
        btnBcKhoiLuong.UseVisualStyleBackColor = false;
        // 
        // btnBcThieuTiet
        // 
        btnBcThieuTiet.AutoSize = true;
        btnBcThieuTiet.BackColor = Color.White;
        btnBcThieuTiet.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcThieuTiet.FlatStyle = FlatStyle.Flat;
        btnBcThieuTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcThieuTiet.Location = new Point(188, 3);
        btnBcThieuTiet.Name = "btnBcThieuTiet";
        btnBcThieuTiet.Size = new Size(124, 35);
        btnBcThieuTiet.TabIndex = 1;
        btnBcThieuTiet.Tag = "LopThieuTiet";
        btnBcThieuTiet.Text = "Lớp thiếu tiết";
        btnBcThieuTiet.UseVisualStyleBackColor = false;
        // 
        // btnBcPhong
        // 
        btnBcPhong.AutoSize = true;
        btnBcPhong.BackColor = Color.White;
        btnBcPhong.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcPhong.FlatStyle = FlatStyle.Flat;
        btnBcPhong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcPhong.Location = new Point(318, 3);
        btnBcPhong.Name = "btnBcPhong";
        btnBcPhong.Size = new Size(141, 35);
        btnBcPhong.TabIndex = 2;
        btnBcPhong.Tag = "SuDungPhong";
        btnBcPhong.Text = "Sử dụng phòng";
        btnBcPhong.UseVisualStyleBackColor = false;
        // 
        // btnBcMon
        // 
        btnBcMon.AutoSize = true;
        btnBcMon.BackColor = Color.White;
        btnBcMon.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcMon.FlatStyle = FlatStyle.Flat;
        btnBcMon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcMon.Location = new Point(465, 3);
        btnBcMon.Name = "btnBcMon";
        btnBcMon.Size = new Size(173, 35);
        btnBcMon.TabIndex = 3;
        btnBcMon.Tag = "GiaoVienTheoMon";
        btnBcMon.Text = "Giáo viên theo môn";
        btnBcMon.UseVisualStyleBackColor = false;
        // 
        // btnBcTongHop
        // 
        btnBcTongHop.AutoSize = true;
        btnBcTongHop.BackColor = Color.White;
        btnBcTongHop.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnBcTongHop.FlatStyle = FlatStyle.Flat;
        btnBcTongHop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBcTongHop.Location = new Point(465, 3);
        btnBcTongHop.Name = "btnBcTongHop";
        btnBcTongHop.Size = new Size(173, 35);
        btnBcTongHop.TabIndex = 4;
        btnBcTongHop.Tag = "TongHopHocKy";
        btnBcTongHop.Text = "Tổng hợp học kỳ";
        btnBcTongHop.UseVisualStyleBackColor = false;
        // 
        // btnDinhMuc
        // 
        btnDinhMuc.AutoSize = true;
        btnDinhMuc.BackColor = Color.White;
        btnDinhMuc.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnDinhMuc.FlatStyle = FlatStyle.Flat;
        btnDinhMuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDinhMuc.Location = new Point(465, 3);
        btnDinhMuc.Name = "btnDinhMuc";
        btnDinhMuc.Size = new Size(173, 35);
        btnDinhMuc.TabIndex = 5;
        btnDinhMuc.Tag = "DoiChieuDinhMuc";
        btnDinhMuc.Text = "Đối chiếu định mức";
        btnDinhMuc.UseVisualStyleBackColor = false;
        // 
        // pnlKpi
        // 
        pnlKpi.AutoSize = true;
        pnlKpi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlKpi.Controls.Add(lblKpiGv);
        pnlKpi.Controls.Add(lblKpiTiet);
        pnlKpi.Controls.Add(lblKpiTb);
        pnlKpi.Dock = DockStyle.Fill;
        pnlKpi.Location = new Point(19, 153);
        pnlKpi.Name = "pnlKpi";
        pnlKpi.Size = new Size(1022, 35);
        pnlKpi.TabIndex = 3;
        // 
        // lblKpiGv
        // 
        lblKpiGv.AutoSize = true;
        lblKpiGv.BackColor = Color.White;
        lblKpiGv.BorderStyle = BorderStyle.FixedSingle;
        lblKpiGv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKpiGv.ForeColor = Color.FromArgb(35, 61, 36);
        lblKpiGv.Location = new Point(3, 0);
        lblKpiGv.Name = "lblKpiGv";
        lblKpiGv.Padding = new Padding(10, 6, 10, 6);
        lblKpiGv.Size = new Size(163, 35);
        lblKpiGv.TabIndex = 0;
        lblKpiGv.Text = "GV có phân công";
        // 
        // lblKpiTiet
        // 
        lblKpiTiet.AutoSize = true;
        lblKpiTiet.BackColor = Color.White;
        lblKpiTiet.BorderStyle = BorderStyle.FixedSingle;
        lblKpiTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKpiTiet.ForeColor = Color.FromArgb(35, 61, 36);
        lblKpiTiet.Location = new Point(172, 0);
        lblKpiTiet.Name = "lblKpiTiet";
        lblKpiTiet.Padding = new Padding(10, 6, 10, 6);
        lblKpiTiet.Size = new Size(99, 35);
        lblKpiTiet.TabIndex = 1;
        lblKpiTiet.Text = "Tổng tiết";
        // 
        // lblKpiTb
        // 
        lblKpiTb.AutoSize = true;
        lblKpiTb.BackColor = Color.White;
        lblKpiTb.BorderStyle = BorderStyle.FixedSingle;
        lblKpiTb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKpiTb.ForeColor = Color.FromArgb(35, 61, 36);
        lblKpiTb.Location = new Point(277, 0);
        lblKpiTb.Name = "lblKpiTb";
        lblKpiTb.Padding = new Padding(10, 6, 10, 6);
        lblKpiTb.Size = new Size(113, 35);
        lblKpiTb.TabIndex = 2;
        lblKpiTb.Text = "Trung bình";
        // 
        // pnlBieuDo
        // 
        pnlBieuDo.BackColor = Color.White;
        pnlBieuDo.Dock = DockStyle.Fill;
        pnlBieuDo.Location = new Point(19, 194);
        pnlBieuDo.Name = "pnlBieuDo";
        pnlBieuDo.Size = new Size(1022, 152);
        pnlBieuDo.TabIndex = 4;
        // 
        // pnlNoiDungBang
        // 
        pnlNoiDungBang.Controls.Add(ucDashboard);
        pnlNoiDungBang.Controls.Add(dgvBaoCao);
        pnlNoiDungBang.Dock = DockStyle.Fill;
        pnlNoiDungBang.Margin = new Padding(0);
        pnlNoiDungBang.Name = "pnlNoiDungBang";
        // 
        // ucDashboard
        // 
        ucDashboard.Dock = DockStyle.Fill;
        ucDashboard.Name = "ucDashboard";
        ucDashboard.Visible = false;
        // 
        // dgvBaoCao
        // 
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 245);
        dataGridViewCellStyle3.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.White;
        dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dgvBaoCao.AllowUserToAddRows = false;
        dgvBaoCao.AllowUserToDeleteRows = false;
        dgvBaoCao.AllowUserToResizeRows = false;
        dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
        dgvBaoCao.AutoGenerateColumns = false;
        dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBaoCao.BackgroundColor = Color.White;
        dgvBaoCao.BorderStyle = BorderStyle.FixedSingle;
        dgvBaoCao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvBaoCao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvBaoCao.ColumnHeadersHeight = 36;
        dgvBaoCao.Columns.AddRange(new DataGridViewColumn[] { colMaGV, colHoTen, colHocVi, colTenBM, colTrangThai, colSoLop, colTietGC, colTietTG, colTongTiet, colDinhMuc });
        dgvBaoCao.Dock = DockStyle.Fill;
        dgvBaoCao.EnableHeadersVisualStyles = false;
        dgvBaoCao.GridColor = Color.FromArgb(205, 213, 199);
        dgvBaoCao.Location = new Point(19, 352);
        dgvBaoCao.MultiSelect = false;
        dgvBaoCao.Name = "dgvBaoCao";
        dgvBaoCao.ReadOnly = true;
        dgvBaoCao.RowHeadersVisible = false;
        dgvBaoCao.RowHeadersWidth = 51;
        dgvBaoCao.RowTemplate.Height = 34;
        dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBaoCao.Size = new Size(1022, 303);
        dgvBaoCao.TabIndex = 5;
        // 
        // colMaGV
        // 
        colMaGV.DataPropertyName = "MaGV";
        colMaGV.FillWeight = 80F;
        colMaGV.HeaderText = "Mã GV";
        colMaGV.MinimumWidth = 80;
        colMaGV.Name = "colMaGV";
        colMaGV.ReadOnly = true;
        // 
        // colHoTen
        // 
        colHoTen.DataPropertyName = "HoTen";
        colHoTen.FillWeight = 145F;
        colHoTen.HeaderText = "Họ tên";
        colHoTen.MinimumWidth = 145;
        colHoTen.Name = "colHoTen";
        colHoTen.ReadOnly = true;
        // 
        // colHocVi
        // 
        colHocVi.DataPropertyName = "HocVi";
        colHocVi.FillWeight = 85F;
        colHocVi.HeaderText = "Học vị";
        colHocVi.MinimumWidth = 85;
        colHocVi.Name = "colHocVi";
        colHocVi.ReadOnly = true;
        // 
        // colTenBM
        // 
        colTenBM.DataPropertyName = "TenBM";
        colTenBM.FillWeight = 125F;
        colTenBM.HeaderText = "Bộ môn";
        colTenBM.MinimumWidth = 125;
        colTenBM.Name = "colTenBM";
        colTenBM.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.DataPropertyName = "TrangThai";
        colTrangThai.FillWeight = 110F;
        colTrangThai.HeaderText = "Trạng thái";
        colTrangThai.MinimumWidth = 110;
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // colSoLop
        // 
        colSoLop.DataPropertyName = "SoLop";
        colSoLop.DefaultCellStyle = dataGridViewCellStyle1;
        colSoLop.FillWeight = 60F;
        colSoLop.HeaderText = "Số lớp";
        colSoLop.MinimumWidth = 60;
        colSoLop.Name = "colSoLop";
        colSoLop.ReadOnly = true;
        // 
        // colTietGC
        // 
        colTietGC.DataPropertyName = "TietGiangChinh";
        colTietGC.DefaultCellStyle = dataGridViewCellStyle1;
        colTietGC.FillWeight = 65F;
        colTietGC.HeaderText = "Tiết GC";
        colTietGC.MinimumWidth = 65;
        colTietGC.Name = "colTietGC";
        colTietGC.ReadOnly = true;
        // 
        // colTietTG
        // 
        colTietTG.DataPropertyName = "TietTroGiang";
        colTietTG.DefaultCellStyle = dataGridViewCellStyle1;
        colTietTG.FillWeight = 65F;
        colTietTG.HeaderText = "Tiết TG";
        colTietTG.MinimumWidth = 65;
        colTietTG.Name = "colTietTG";
        colTietTG.ReadOnly = true;
        // 
        // colTongTiet
        // 
        colTongTiet.DataPropertyName = "TongTiet";
        colTongTiet.DefaultCellStyle = dataGridViewCellStyle1;
        colTongTiet.FillWeight = 70F;
        colTongTiet.HeaderText = "Tổng tiết";
        colTongTiet.MinimumWidth = 70;
        colTongTiet.Name = "colTongTiet";
        colTongTiet.ReadOnly = true;
        // 
        // colDinhMuc
        // 
        colDinhMuc.DataPropertyName = "DinhMucTiet";
        colDinhMuc.DefaultCellStyle = dataGridViewCellStyle1;
        colDinhMuc.FillWeight = 70F;
        colDinhMuc.HeaderText = "Định mức";
        colDinhMuc.MinimumWidth = 70;
        colDinhMuc.Name = "colDinhMuc";
        colDinhMuc.ReadOnly = true;
        // 
        // pnlCuoi
        // 
        pnlCuoi.AutoSize = true;
        pnlCuoi.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCuoi.ColumnCount = 1;
        pnlCuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlCuoi.Controls.Add(pnlTrang, 0, 0);
        pnlCuoi.Controls.Add(lblBao, 0, 1);
        pnlCuoi.Dock = DockStyle.Fill;
        pnlCuoi.Location = new Point(19, 661);
        pnlCuoi.Name = "pnlCuoi";
        pnlCuoi.RowCount = 2;
        pnlCuoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlCuoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlCuoi.Size = new Size(1022, 40);
        pnlCuoi.TabIndex = 6;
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
        pnlTrang.Location = new Point(3, 3);
        pnlTrang.Name = "pnlTrang";
        pnlTrang.Size = new Size(1016, 40);
        pnlTrang.TabIndex = 0;
        // 
        // btnDau
        // 
        btnDau.AutoSize = true;
        btnDau.BackColor = Color.White;
        btnDau.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnDau.FlatStyle = FlatStyle.Flat;
        btnDau.ForeColor = Color.FromArgb(35, 61, 36);
        btnDau.Location = new Point(3, 3);
        btnDau.Name = "btnDau";
        btnDau.Size = new Size(75, 35);
        btnDau.TabIndex = 0;
        btnDau.Text = "Đầu";
        btnDau.UseVisualStyleBackColor = false;
        // 
        // btnTruoc
        // 
        btnTruoc.AutoSize = true;
        btnTruoc.BackColor = Color.White;
        btnTruoc.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnTruoc.FlatStyle = FlatStyle.Flat;
        btnTruoc.ForeColor = Color.FromArgb(35, 61, 36);
        btnTruoc.Location = new Point(84, 3);
        btnTruoc.Name = "btnTruoc";
        btnTruoc.Size = new Size(75, 35);
        btnTruoc.TabIndex = 1;
        btnTruoc.Text = "Trước";
        btnTruoc.UseVisualStyleBackColor = false;
        // 
        // btnSau
        // 
        btnSau.AutoSize = true;
        btnSau.BackColor = Color.White;
        btnSau.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnSau.FlatStyle = FlatStyle.Flat;
        btnSau.ForeColor = Color.FromArgb(35, 61, 36);
        btnSau.Location = new Point(165, 3);
        btnSau.Name = "btnSau";
        btnSau.Size = new Size(75, 35);
        btnSau.TabIndex = 2;
        btnSau.Text = "Sau";
        btnSau.UseVisualStyleBackColor = false;
        // 
        // btnCuoi
        // 
        btnCuoi.AutoSize = true;
        btnCuoi.BackColor = Color.White;
        btnCuoi.FlatAppearance.BorderColor = Color.FromArgb(205, 213, 199);
        btnCuoi.FlatStyle = FlatStyle.Flat;
        btnCuoi.ForeColor = Color.FromArgb(35, 61, 36);
        btnCuoi.Location = new Point(246, 3);
        btnCuoi.Name = "btnCuoi";
        btnCuoi.Size = new Size(75, 35);
        btnCuoi.TabIndex = 3;
        btnCuoi.Text = "Cuối";
        btnCuoi.UseVisualStyleBackColor = false;
        // 
        // cboCo
        // 
        cboCo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCo.Items.AddRange(new object[] { "20", "50", "100" });
        cboCo.Location = new Point(327, 3);
        cboCo.Name = "cboCo";
        cboCo.Size = new Size(70, 31);
        cboCo.TabIndex = 4;
        // 
        // lblTrang
        // 
        lblTrang.Anchor = AnchorStyles.Left;
        lblTrang.AutoSize = true;
        lblTrang.Location = new Point(403, 9);
        lblTrang.Name = "lblTrang";
        lblTrang.Size = new Size(153, 23);
        lblTrang.TabIndex = 5;
        lblTrang.Text = "Trang 1/1 · 0 bản ghi";
        // 
        // lblBao
        // 
        lblBao.Anchor = AnchorStyles.Left;
        lblBao.AutoSize = true;
        lblBao.Location = new Point(3, 20);
        lblBao.Name = "lblBao";
        lblBao.Size = new Size(0, 20);
        lblBao.TabIndex = 1;
        // 
        // UcThongKe
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10F);
        Name = "UcThongKe";
        Size = new Size(1060, 720);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlLocVien.ResumeLayout(false);
        pnlLocVien.PerformLayout();
        pnlLoc.ResumeLayout(false);
        pnlLoc.PerformLayout();
        pnlLoai.ResumeLayout(false);
        pnlLoai.PerformLayout();
        pnlKpi.ResumeLayout(false);
        pnlKpi.PerformLayout();
        pnlBieuDo.ResumeLayout(false);
        pnlNoiDungBang.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
        pnlCuoi.ResumeLayout(false);
        pnlCuoi.PerformLayout();
        pnlTrang.ResumeLayout(false);
        pnlTrang.PerformLayout();
        ResumeLayout(false);
    }
}
