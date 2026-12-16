namespace QuanLyPhanCongGiangDay.GUI;

partial class UcDashboard
{
    private TableLayoutPanel khung = null!;
    private Label lblTieuDe = null!;
    private Panel pnlLocVien = null!;
    private FlowLayoutPanel pnlLoc = null!;
    private Label lblHocKy = null!;
    private ComboBox cboHocKy = null!;
    private Button btnTaiLai = null!;
    private Button btnPhanTichAi = null!;
    private Label lblTyLe = null!;
    private ProgressBar prgTyLe = null!;
    private TableLayoutPanel pnlKpi = null!;
    private Label lblKpiGvSo = null!;
    private Label lblKpiGvPhu = null!;
    private Label lblKpiLopSo = null!;
    private Label lblKpiLopPhu = null!;
    private Label lblKpiTietSo = null!;
    private Label lblKpiTietPhu = null!;
    private Label lblKpiCbSo = null!;
    private Label lblKpiCbPhu = null!;
    private TableLayoutPanel pnlBang = null!;
    private Label lblBangBoMon = null!;
    private DataGridView dgvBoMon = null!;
    private DataGridViewTextBoxColumn colBmTenBM = null!;
    private DataGridViewTextBoxColumn colBmTenKhoa = null!;
    private DataGridViewTextBoxColumn colBmSoLop = null!;
    private DataGridViewTextBoxColumn colBmChuaPhanCong = null!;
    private DataGridViewTextBoxColumn colBmThieuTiet = null!;
    private DataGridViewTextBoxColumn colBmDuTiet = null!;
    private DataGridViewTextBoxColumn colBmVuotTiet = null!;
    private DataGridViewTextBoxColumn colBmTietYeuCau = null!;
    private DataGridViewTextBoxColumn colBmTietGiangChinh = null!;
    private DataGridViewTextBoxColumn colBmTietTroGiang = null!;
    private DataGridViewTextBoxColumn colBmTyLePhanCong = null!;
    private Label lblBangCanhBao = null!;
    private DataGridView dgvCanhBao = null!;
    private DataGridViewTextBoxColumn colCbMaLHP = null!;
    private DataGridViewTextBoxColumn colCbTenLop = null!;
    private DataGridViewTextBoxColumn colCbTenMH = null!;
    private DataGridViewTextBoxColumn colCbTenBM = null!;
    private DataGridViewTextBoxColumn colCbTenHK = null!;
    private DataGridViewTextBoxColumn colCbSoTietYeuCau = null!;
    private DataGridViewTextBoxColumn colCbTietGiangChinh = null!;
    private DataGridViewTextBoxColumn colCbSoTietConLai = null!;
    private DataGridViewTextBoxColumn colCbTrangThaiPhanCong = null!;
    private Label lblBao = null!;
    private Panel the0 = null!;
    private Panel the1 = null!;
    private Panel the2 = null!;
    private Panel theCb = null!;
    private Panel the0Vach = null!;
    private Panel the0NoiDung = null!;
    private Label the0LblT = null!;
    private Panel the1Vach = null!;
    private Panel the1NoiDung = null!;
    private Label the1LblT = null!;
    private Panel the2Vach = null!;
    private Panel the2NoiDung = null!;
    private Label the2LblT = null!;
    private Panel theCbVach = null!;
    private Panel theCbNoiDung = null!;
    private Label theCbLblT = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        lblTieuDe = new Label();
        pnlLocVien = new Panel();
        pnlLoc = new FlowLayoutPanel();
        lblHocKy = new Label();
        cboHocKy = new ComboBox();
        btnTaiLai = new Button();
        btnPhanTichAi = new Button();
        lblTyLe = new Label();
        prgTyLe = new ProgressBar();
        pnlKpi = new TableLayoutPanel();
        the0 = new Panel();
        the0Vach = new Panel();
        the0NoiDung = new Panel();
        the0LblT = new Label();
        lblKpiGvSo = new Label();
        lblKpiGvPhu = new Label();
        the1 = new Panel();
        the1Vach = new Panel();
        the1NoiDung = new Panel();
        the1LblT = new Label();
        lblKpiLopSo = new Label();
        lblKpiLopPhu = new Label();
        the2 = new Panel();
        the2Vach = new Panel();
        the2NoiDung = new Panel();
        the2LblT = new Label();
        lblKpiTietSo = new Label();
        lblKpiTietPhu = new Label();
        theCb = new Panel();
        theCbVach = new Panel();
        theCbNoiDung = new Panel();
        theCbLblT = new Label();
        lblKpiCbSo = new Label();
        lblKpiCbPhu = new Label();
        pnlBang = new TableLayoutPanel();
        lblBangBoMon = new Label();
        dgvBoMon = new DataGridView();
        colBmTenBM = new DataGridViewTextBoxColumn();
        colBmTenKhoa = new DataGridViewTextBoxColumn();
        colBmSoLop = new DataGridViewTextBoxColumn();
        colBmChuaPhanCong = new DataGridViewTextBoxColumn();
        colBmThieuTiet = new DataGridViewTextBoxColumn();
        colBmDuTiet = new DataGridViewTextBoxColumn();
        colBmVuotTiet = new DataGridViewTextBoxColumn();
        colBmTietYeuCau = new DataGridViewTextBoxColumn();
        colBmTietGiangChinh = new DataGridViewTextBoxColumn();
        colBmTietTroGiang = new DataGridViewTextBoxColumn();
        colBmTyLePhanCong = new DataGridViewTextBoxColumn();
        lblBangCanhBao = new Label();
        dgvCanhBao = new DataGridView();
        colCbMaLHP = new DataGridViewTextBoxColumn();
        colCbTenLop = new DataGridViewTextBoxColumn();
        colCbTenMH = new DataGridViewTextBoxColumn();
        colCbTenBM = new DataGridViewTextBoxColumn();
        colCbTenHK = new DataGridViewTextBoxColumn();
        colCbSoTietYeuCau = new DataGridViewTextBoxColumn();
        colCbTietGiangChinh = new DataGridViewTextBoxColumn();
        colCbSoTietConLai = new DataGridViewTextBoxColumn();
        colCbTrangThaiPhanCong = new DataGridViewTextBoxColumn();
        lblBao = new Label();
        khung.SuspendLayout();
        pnlLocVien.SuspendLayout();
        pnlLoc.SuspendLayout();
        pnlKpi.SuspendLayout();
        the0.SuspendLayout();
        the0NoiDung.SuspendLayout();
        the1.SuspendLayout();
        the1NoiDung.SuspendLayout();
        the2.SuspendLayout();
        the2NoiDung.SuspendLayout();
        theCb.SuspendLayout();
        theCbNoiDung.SuspendLayout();
        pnlBang.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBoMon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvCanhBao).BeginInit();
        SuspendLayout();
        // 
        // dataGridViewCellStyle
        // 
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 245);
        dataGridViewCellStyle3.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.White;
        dataGridViewCellStyle3.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle3.SelectionForeColor = Color.White;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 250, 245);
        dataGridViewCellStyle5.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle5.SelectionForeColor = Color.White;
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(lblTieuDe, 0, 0);
        khung.Controls.Add(pnlLocVien, 0, 1);
        khung.Controls.Add(pnlKpi, 0, 2);
        khung.Controls.Add(pnlBang, 0, 3);
        khung.Controls.Add(lblBao, 0, 4);
        khung.Dock = DockStyle.Fill;
        khung.Name = "khung";
        khung.Padding = new Padding(16, 14, 16, 12);
        khung.RowCount = 5;
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 61, 36);
        lblTieuDe.Margin = new Padding(0, 0, 0, 10);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Text = "TỔNG QUAN ĐÀO TẠO";
        // 
        // pnlLocVien
        // 
        pnlLocVien.AutoSize = true;
        pnlLocVien.BackColor = Color.White;
        pnlLocVien.BorderStyle = BorderStyle.FixedSingle;
        pnlLocVien.Controls.Add(pnlLoc);
        pnlLocVien.Dock = DockStyle.Fill;
        pnlLocVien.Margin = new Padding(0, 0, 0, 10);
        pnlLocVien.Name = "pnlLocVien";
        pnlLocVien.Padding = new Padding(10, 6, 10, 6);
        // 
        // pnlLoc
        // 
        pnlLoc.AutoSize = true;
        pnlLoc.Controls.Add(lblHocKy);
        pnlLoc.Controls.Add(cboHocKy);
        pnlLoc.Controls.Add(btnTaiLai);
        pnlLoc.Controls.Add(btnPhanTichAi);
        pnlLoc.Controls.Add(lblTyLe);
        pnlLoc.Controls.Add(prgTyLe);
        pnlLoc.Dock = DockStyle.Fill;
        pnlLoc.Margin = new Padding(0);
        pnlLoc.Name = "pnlLoc";
        pnlLoc.WrapContents = true;
        // 
        // lblHocKy
        // 
        lblHocKy.AutoSize = true;
        lblHocKy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblHocKy.ForeColor = Color.FromArgb(35, 61, 36);
        lblHocKy.Margin = new Padding(0, 7, 8, 0);
        lblHocKy.Name = "lblHocKy";
        lblHocKy.Text = "Học kỳ:";
        // 
        // cboHocKy
        // 
        cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHocKy.Font = new Font("Segoe UI", 10F);
        cboHocKy.Margin = new Padding(0, 3, 10, 2);
        cboHocKy.Name = "cboHocKy";
        cboHocKy.Width = 260;
        // 
        // btnTaiLai
        // 
        btnTaiLai.BackColor = Color.FromArgb(53, 78, 50);
        btnTaiLai.FlatAppearance.BorderSize = 0;
        btnTaiLai.FlatStyle = FlatStyle.Flat;
        btnTaiLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTaiLai.ForeColor = Color.White;
        btnTaiLai.Height = 32;
        btnTaiLai.Margin = new Padding(0, 1, 18, 2);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.UseVisualStyleBackColor = false;
        btnTaiLai.Width = 92;
        // 
        // btnPhanTichAi
        // 
        btnPhanTichAi.BackColor = Color.FromArgb(89, 107, 59);
        btnPhanTichAi.FlatAppearance.BorderSize = 0;
        btnPhanTichAi.FlatStyle = FlatStyle.Flat;
        btnPhanTichAi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnPhanTichAi.ForeColor = Color.White;
        btnPhanTichAi.Height = 32;
        btnPhanTichAi.Margin = new Padding(0, 1, 18, 2);
        btnPhanTichAi.Name = "btnPhanTichAi";
        btnPhanTichAi.Text = "Phân tích AI";
        btnPhanTichAi.UseVisualStyleBackColor = false;
        btnPhanTichAi.Width = 112;
        // 
        // lblTyLe
        // 
        lblTyLe.AutoSize = true;
        lblTyLe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTyLe.ForeColor = Color.FromArgb(53, 78, 50);
        lblTyLe.Margin = new Padding(0, 7, 8, 0);
        lblTyLe.Name = "lblTyLe";
        lblTyLe.Text = "Phủ giảng chính: 0.0%";
        // 
        // prgTyLe
        // 
        prgTyLe.Height = 18;
        prgTyLe.Margin = new Padding(0, 7, 0, 0);
        prgTyLe.Maximum = 100;
        prgTyLe.Name = "prgTyLe";
        prgTyLe.Width = 190;
        // 
        // pnlKpi
        // 
        pnlKpi.ColumnCount = 4;
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        pnlKpi.Controls.Add(the0, 0, 0);
        pnlKpi.Controls.Add(the1, 1, 0);
        pnlKpi.Controls.Add(the2, 2, 0);
        pnlKpi.Controls.Add(theCb, 3, 0);
        pnlKpi.Dock = DockStyle.Fill;
        pnlKpi.Margin = new Padding(0, 0, 0, 10);
        pnlKpi.Name = "pnlKpi";
        pnlKpi.RowCount = 1;
        pnlKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // the0
        // 
        the0.BackColor = Color.White;
        the0.BorderStyle = BorderStyle.FixedSingle;
        the0.Controls.Add(the0NoiDung);
        the0.Controls.Add(the0Vach);
        the0.Dock = DockStyle.Fill;
        the0.Margin = new Padding(0, 0, 10, 0);
        the0.Name = "the0";
        the0.Padding = new Padding(0);
        // 
        // the0Vach
        // 
        the0Vach.BackColor = Color.FromArgb(35, 61, 36);
        the0Vach.Dock = DockStyle.Left;
        the0Vach.Name = "the0Vach";
        the0Vach.Width = 4;
        // 
        // the0NoiDung
        // 
        the0NoiDung.Controls.Add(lblKpiGvPhu);
        the0NoiDung.Controls.Add(lblKpiGvSo);
        the0NoiDung.Controls.Add(the0LblT);
        the0NoiDung.Dock = DockStyle.Fill;
        the0NoiDung.Name = "the0NoiDung";
        the0NoiDung.Padding = new Padding(10, 8, 10, 8);
        // 
        // the0LblT
        // 
        the0LblT.Dock = DockStyle.Top;
        the0LblT.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        the0LblT.ForeColor = Color.FromArgb(53, 78, 50);
        the0LblT.Height = 20;
        the0LblT.Name = "the0LblT";
        the0LblT.Text = "GIÁO VIÊN & MÔN HỌC";
        // 
        // lblKpiGvSo
        // 
        lblKpiGvSo.Dock = DockStyle.Top;
        lblKpiGvSo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblKpiGvSo.ForeColor = Color.FromArgb(35, 61, 36);
        lblKpiGvSo.Height = 32;
        lblKpiGvSo.Name = "lblKpiGvSo";
        lblKpiGvSo.Text = "0";
        // 
        // lblKpiGvPhu
        // 
        lblKpiGvPhu.Dock = DockStyle.Fill;
        lblKpiGvPhu.Font = new Font("Segoe UI", 8.5F);
        lblKpiGvPhu.ForeColor = Color.FromArgb(132, 142, 128);
        lblKpiGvPhu.Name = "lblKpiGvPhu";
        lblKpiGvPhu.Text = "";
        // 
        // the1
        // 
        the1.BackColor = Color.White;
        the1.BorderStyle = BorderStyle.FixedSingle;
        the1.Controls.Add(the1NoiDung);
        the1.Controls.Add(the1Vach);
        the1.Dock = DockStyle.Fill;
        the1.Margin = new Padding(0, 0, 10, 0);
        the1.Name = "the1";
        the1.Padding = new Padding(0);
        // 
        // the1Vach
        // 
        the1Vach.BackColor = Color.FromArgb(53, 78, 50);
        the1Vach.Dock = DockStyle.Left;
        the1Vach.Name = "the1Vach";
        the1Vach.Width = 4;
        // 
        // the1NoiDung
        // 
        the1NoiDung.Controls.Add(lblKpiLopPhu);
        the1NoiDung.Controls.Add(lblKpiLopSo);
        the1NoiDung.Controls.Add(the1LblT);
        the1NoiDung.Dock = DockStyle.Fill;
        the1NoiDung.Name = "the1NoiDung";
        the1NoiDung.Padding = new Padding(10, 8, 10, 8);
        // 
        // the1LblT
        // 
        the1LblT.Dock = DockStyle.Top;
        the1LblT.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        the1LblT.ForeColor = Color.FromArgb(53, 78, 50);
        the1LblT.Height = 20;
        the1LblT.Name = "the1LblT";
        the1LblT.Text = "LỚP HỌC PHẦN";
        // 
        // lblKpiLopSo
        // 
        lblKpiLopSo.Dock = DockStyle.Top;
        lblKpiLopSo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblKpiLopSo.ForeColor = Color.FromArgb(53, 78, 50);
        lblKpiLopSo.Height = 32;
        lblKpiLopSo.Name = "lblKpiLopSo";
        lblKpiLopSo.Text = "0";
        // 
        // lblKpiLopPhu
        // 
        lblKpiLopPhu.Dock = DockStyle.Fill;
        lblKpiLopPhu.Font = new Font("Segoe UI", 8.5F);
        lblKpiLopPhu.ForeColor = Color.FromArgb(132, 142, 128);
        lblKpiLopPhu.Name = "lblKpiLopPhu";
        lblKpiLopPhu.Text = "";
        // 
        // the2
        // 
        the2.BackColor = Color.White;
        the2.BorderStyle = BorderStyle.FixedSingle;
        the2.Controls.Add(the2NoiDung);
        the2.Controls.Add(the2Vach);
        the2.Dock = DockStyle.Fill;
        the2.Margin = new Padding(0, 0, 10, 0);
        the2.Name = "the2";
        the2.Padding = new Padding(0);
        // 
        // the2Vach
        // 
        the2Vach.BackColor = Color.FromArgb(89, 107, 59);
        the2Vach.Dock = DockStyle.Left;
        the2Vach.Name = "the2Vach";
        the2Vach.Width = 4;
        // 
        // the2NoiDung
        // 
        the2NoiDung.Controls.Add(lblKpiTietPhu);
        the2NoiDung.Controls.Add(lblKpiTietSo);
        the2NoiDung.Controls.Add(the2LblT);
        the2NoiDung.Dock = DockStyle.Fill;
        the2NoiDung.Name = "the2NoiDung";
        the2NoiDung.Padding = new Padding(10, 8, 10, 8);
        // 
        // the2LblT
        // 
        the2LblT.Dock = DockStyle.Top;
        the2LblT.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        the2LblT.ForeColor = Color.FromArgb(53, 78, 50);
        the2LblT.Height = 20;
        the2LblT.Name = "the2LblT";
        the2LblT.Text = "TIẾT GIẢNG CHÍNH / YÊU CẦU";
        // 
        // lblKpiTietSo
        // 
        lblKpiTietSo.Dock = DockStyle.Top;
        lblKpiTietSo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblKpiTietSo.ForeColor = Color.FromArgb(89, 107, 59);
        lblKpiTietSo.Height = 32;
        lblKpiTietSo.Name = "lblKpiTietSo";
        lblKpiTietSo.Text = "0";
        // 
        // lblKpiTietPhu
        // 
        lblKpiTietPhu.Dock = DockStyle.Fill;
        lblKpiTietPhu.Font = new Font("Segoe UI", 8.5F);
        lblKpiTietPhu.ForeColor = Color.FromArgb(132, 142, 128);
        lblKpiTietPhu.Name = "lblKpiTietPhu";
        lblKpiTietPhu.Text = "";
        // 
        // theCb
        // 
        theCb.BackColor = Color.White;
        theCb.BorderStyle = BorderStyle.FixedSingle;
        theCb.Controls.Add(theCbNoiDung);
        theCb.Controls.Add(theCbVach);
        theCb.Dock = DockStyle.Fill;
        theCb.Margin = new Padding(0);
        theCb.Name = "theCb";
        theCb.Padding = new Padding(0);
        // 
        // theCbVach
        // 
        theCbVach.BackColor = Color.FromArgb(168, 50, 50);
        theCbVach.Dock = DockStyle.Left;
        theCbVach.Name = "theCbVach";
        theCbVach.Width = 4;
        // 
        // theCbNoiDung
        // 
        theCbNoiDung.Controls.Add(lblKpiCbPhu);
        theCbNoiDung.Controls.Add(lblKpiCbSo);
        theCbNoiDung.Controls.Add(theCbLblT);
        theCbNoiDung.Dock = DockStyle.Fill;
        theCbNoiDung.Name = "theCbNoiDung";
        theCbNoiDung.Padding = new Padding(10, 8, 10, 8);
        // 
        // theCbLblT
        // 
        theCbLblT.Dock = DockStyle.Top;
        theCbLblT.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        theCbLblT.ForeColor = Color.FromArgb(53, 78, 50);
        theCbLblT.Height = 20;
        theCbLblT.Name = "theCbLblT";
        theCbLblT.Text = "CẢNH BÁO PHÂN CÔNG";
        // 
        // lblKpiCbSo
        // 
        lblKpiCbSo.Dock = DockStyle.Top;
        lblKpiCbSo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblKpiCbSo.ForeColor = Color.FromArgb(168, 50, 50);
        lblKpiCbSo.Height = 32;
        lblKpiCbSo.Name = "lblKpiCbSo";
        lblKpiCbSo.Text = "0";
        // 
        // lblKpiCbPhu
        // 
        lblKpiCbPhu.Dock = DockStyle.Fill;
        lblKpiCbPhu.Font = new Font("Segoe UI", 8.5F);
        lblKpiCbPhu.ForeColor = Color.FromArgb(132, 142, 128);
        lblKpiCbPhu.Name = "lblKpiCbPhu";
        lblKpiCbPhu.Text = "";
        // 
        // pnlBang
        // 
        pnlBang.ColumnCount = 1;
        pnlBang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlBang.Controls.Add(lblBangBoMon, 0, 0);
        pnlBang.Controls.Add(dgvBoMon, 0, 1);
        pnlBang.Controls.Add(lblBangCanhBao, 0, 2);
        pnlBang.Controls.Add(dgvCanhBao, 0, 3);
        pnlBang.Dock = DockStyle.Fill;
        pnlBang.Margin = new Padding(0, 0, 0, 6);
        pnlBang.Name = "pnlBang";
        pnlBang.RowCount = 4;
        pnlBang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlBang.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        pnlBang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlBang.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        // 
        // lblBangBoMon
        // 
        lblBangBoMon.AutoSize = true;
        lblBangBoMon.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBangBoMon.ForeColor = Color.FromArgb(35, 61, 36);
        lblBangBoMon.Margin = new Padding(0, 0, 0, 4);
        lblBangBoMon.Name = "lblBangBoMon";
        lblBangBoMon.Text = "Tiến độ phân công theo bộ môn";
        // 
        // dgvBoMon
        // 
        dgvBoMon.AllowUserToAddRows = false;
        dgvBoMon.AllowUserToDeleteRows = false;
        dgvBoMon.AllowUserToResizeRows = false;
        dgvBoMon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
        dgvBoMon.AutoGenerateColumns = false;
        dgvBoMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvBoMon.BackgroundColor = Color.White;
        dgvBoMon.BorderStyle = BorderStyle.FixedSingle;
        dgvBoMon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvBoMon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvBoMon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvBoMon.ColumnHeadersHeight = 36;
        dgvBoMon.Columns.AddRange(new DataGridViewColumn[] { colBmTenBM, colBmTenKhoa, colBmSoLop, colBmChuaPhanCong, colBmThieuTiet, colBmDuTiet, colBmVuotTiet, colBmTietYeuCau, colBmTietGiangChinh, colBmTietTroGiang, colBmTyLePhanCong });
        dgvBoMon.Dock = DockStyle.Fill;
        dgvBoMon.EnableHeadersVisualStyles = false;
        dgvBoMon.GridColor = Color.FromArgb(205, 213, 199);
        dgvBoMon.MultiSelect = false;
        dgvBoMon.Name = "dgvBoMon";
        dgvBoMon.ReadOnly = true;
        dgvBoMon.RowHeadersVisible = false;
        dgvBoMon.RowTemplate.Height = 34;
        dgvBoMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // colBmTenBM
        // 
        colBmTenBM.DataPropertyName = "TenBM";
        colBmTenBM.FillWeight = 160F;
        colBmTenBM.HeaderText = "Bộ môn";
        colBmTenBM.MinimumWidth = 150;
        colBmTenBM.Name = "colBmTenBM";
        colBmTenBM.ReadOnly = true;
        // 
        // colBmTenKhoa
        // 
        colBmTenKhoa.DataPropertyName = "TenKhoa";
        colBmTenKhoa.FillWeight = 140F;
        colBmTenKhoa.HeaderText = "Khoa";
        colBmTenKhoa.MinimumWidth = 130;
        colBmTenKhoa.Name = "colBmTenKhoa";
        colBmTenKhoa.ReadOnly = true;
        // 
        // colBmSoLop
        // 
        colBmSoLop.DataPropertyName = "SoLop";
        colBmSoLop.DefaultCellStyle = dataGridViewCellStyle1;
        colBmSoLop.FillWeight = 65F;
        colBmSoLop.HeaderText = "Số lớp";
        colBmSoLop.MinimumWidth = 55;
        colBmSoLop.Name = "colBmSoLop";
        colBmSoLop.ReadOnly = true;
        // 
        // colBmChuaPhanCong
        // 
        colBmChuaPhanCong.DataPropertyName = "ChuaPhanCong";
        colBmChuaPhanCong.DefaultCellStyle = dataGridViewCellStyle1;
        colBmChuaPhanCong.FillWeight = 70F;
        colBmChuaPhanCong.HeaderText = "Chưa PC";
        colBmChuaPhanCong.MinimumWidth = 60;
        colBmChuaPhanCong.Name = "colBmChuaPhanCong";
        colBmChuaPhanCong.ReadOnly = true;
        // 
        // colBmThieuTiet
        // 
        colBmThieuTiet.DataPropertyName = "ThieuTiet";
        colBmThieuTiet.DefaultCellStyle = dataGridViewCellStyle1;
        colBmThieuTiet.FillWeight = 75F;
        colBmThieuTiet.HeaderText = "Thiếu tiết";
        colBmThieuTiet.MinimumWidth = 65;
        colBmThieuTiet.Name = "colBmThieuTiet";
        colBmThieuTiet.ReadOnly = true;
        // 
        // colBmDuTiet
        // 
        colBmDuTiet.DataPropertyName = "DuTiet";
        colBmDuTiet.DefaultCellStyle = dataGridViewCellStyle1;
        colBmDuTiet.FillWeight = 65F;
        colBmDuTiet.HeaderText = "Đủ tiết";
        colBmDuTiet.MinimumWidth = 55;
        colBmDuTiet.Name = "colBmDuTiet";
        colBmDuTiet.ReadOnly = true;
        // 
        // colBmVuotTiet
        // 
        colBmVuotTiet.DataPropertyName = "VuotTiet";
        colBmVuotTiet.DefaultCellStyle = dataGridViewCellStyle1;
        colBmVuotTiet.FillWeight = 70F;
        colBmVuotTiet.HeaderText = "Vượt tiết";
        colBmVuotTiet.MinimumWidth = 60;
        colBmVuotTiet.Name = "colBmVuotTiet";
        colBmVuotTiet.ReadOnly = true;
        // 
        // colBmTietYeuCau
        // 
        colBmTietYeuCau.DataPropertyName = "TietYeuCau";
        colBmTietYeuCau.DefaultCellStyle = dataGridViewCellStyle1;
        colBmTietYeuCau.FillWeight = 75F;
        colBmTietYeuCau.HeaderText = "Tiết YC";
        colBmTietYeuCau.MinimumWidth = 60;
        colBmTietYeuCau.Name = "colBmTietYeuCau";
        colBmTietYeuCau.ReadOnly = true;
        // 
        // colBmTietGiangChinh
        // 
        colBmTietGiangChinh.DataPropertyName = "TietGiangChinh";
        colBmTietGiangChinh.DefaultCellStyle = dataGridViewCellStyle1;
        colBmTietGiangChinh.FillWeight = 75F;
        colBmTietGiangChinh.HeaderText = "Tiết GC";
        colBmTietGiangChinh.MinimumWidth = 60;
        colBmTietGiangChinh.Name = "colBmTietGiangChinh";
        colBmTietGiangChinh.ReadOnly = true;
        // 
        // colBmTietTroGiang
        // 
        colBmTietTroGiang.DataPropertyName = "TietTroGiang";
        colBmTietTroGiang.DefaultCellStyle = dataGridViewCellStyle1;
        colBmTietTroGiang.FillWeight = 75F;
        colBmTietTroGiang.HeaderText = "Tiết TG";
        colBmTietTroGiang.MinimumWidth = 60;
        colBmTietTroGiang.Name = "colBmTietTroGiang";
        colBmTietTroGiang.ReadOnly = true;
        // 
        // colBmTyLePhanCong
        // 
        colBmTyLePhanCong.DataPropertyName = "TyLePhanCong";
        colBmTyLePhanCong.DefaultCellStyle = dataGridViewCellStyle1;
        colBmTyLePhanCong.FillWeight = 80F;
        colBmTyLePhanCong.HeaderText = "Tỷ lệ (%)";
        colBmTyLePhanCong.MinimumWidth = 70;
        colBmTyLePhanCong.Name = "colBmTyLePhanCong";
        colBmTyLePhanCong.ReadOnly = true;
        // 
        // lblBangCanhBao
        // 
        lblBangCanhBao.AutoSize = true;
        lblBangCanhBao.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBangCanhBao.ForeColor = Color.FromArgb(35, 61, 36);
        lblBangCanhBao.Margin = new Padding(0, 10, 0, 4);
        lblBangCanhBao.Name = "lblBangCanhBao";
        lblBangCanhBao.Text = "Danh sách lớp học phần chưa đủ tiết giảng chính";
        // 
        // dgvCanhBao
        // 
        dgvCanhBao.AllowUserToAddRows = false;
        dgvCanhBao.AllowUserToDeleteRows = false;
        dgvCanhBao.AllowUserToResizeRows = false;
        dgvCanhBao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvCanhBao.AutoGenerateColumns = false;
        dgvCanhBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCanhBao.BackgroundColor = Color.White;
        dgvCanhBao.BorderStyle = BorderStyle.FixedSingle;
        dgvCanhBao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCanhBao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvCanhBao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvCanhBao.ColumnHeadersHeight = 36;
        dgvCanhBao.Columns.AddRange(new DataGridViewColumn[] { colCbMaLHP, colCbTenLop, colCbTenMH, colCbTenBM, colCbTenHK, colCbSoTietYeuCau, colCbTietGiangChinh, colCbSoTietConLai, colCbTrangThaiPhanCong });
        dgvCanhBao.Dock = DockStyle.Fill;
        dgvCanhBao.EnableHeadersVisualStyles = false;
        dgvCanhBao.GridColor = Color.FromArgb(205, 213, 199);
        dgvCanhBao.MultiSelect = false;
        dgvCanhBao.Name = "dgvCanhBao";
        dgvCanhBao.ReadOnly = true;
        dgvCanhBao.RowHeadersVisible = false;
        dgvCanhBao.RowTemplate.Height = 34;
        dgvCanhBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // 
        // colCbMaLHP
        // 
        colCbMaLHP.DataPropertyName = "MaLHP";
        colCbMaLHP.FillWeight = 95F;
        colCbMaLHP.HeaderText = "Mã LHP";
        colCbMaLHP.MinimumWidth = 90;
        colCbMaLHP.Name = "colCbMaLHP";
        colCbMaLHP.ReadOnly = true;
        // 
        // colCbTenLop
        // 
        colCbTenLop.DataPropertyName = "TenLop";
        colCbTenLop.FillWeight = 160F;
        colCbTenLop.HeaderText = "Tên lớp";
        colCbTenLop.MinimumWidth = 140;
        colCbTenLop.Name = "colCbTenLop";
        colCbTenLop.ReadOnly = true;
        // 
        // colCbTenMH
        // 
        colCbTenMH.DataPropertyName = "TenMH";
        colCbTenMH.FillWeight = 160F;
        colCbTenMH.HeaderText = "Môn học";
        colCbTenMH.MinimumWidth = 140;
        colCbTenMH.Name = "colCbTenMH";
        colCbTenMH.ReadOnly = true;
        // 
        // colCbTenBM
        // 
        colCbTenBM.DataPropertyName = "TenBM";
        colCbTenBM.FillWeight = 130F;
        colCbTenBM.HeaderText = "Bộ môn";
        colCbTenBM.MinimumWidth = 120;
        colCbTenBM.Name = "colCbTenBM";
        colCbTenBM.ReadOnly = true;
        // 
        // colCbTenHK
        // 
        colCbTenHK.DataPropertyName = "TenHK";
        colCbTenHK.FillWeight = 120F;
        colCbTenHK.HeaderText = "Học kỳ";
        colCbTenHK.MinimumWidth = 110;
        colCbTenHK.Name = "colCbTenHK";
        colCbTenHK.ReadOnly = true;
        // 
        // colCbSoTietYeuCau
        // 
        colCbSoTietYeuCau.DataPropertyName = "SoTietYeuCau";
        colCbSoTietYeuCau.DefaultCellStyle = dataGridViewCellStyle1;
        colCbSoTietYeuCau.FillWeight = 70F;
        colCbSoTietYeuCau.HeaderText = "Tiết YC";
        colCbSoTietYeuCau.MinimumWidth = 65;
        colCbSoTietYeuCau.Name = "colCbSoTietYeuCau";
        colCbSoTietYeuCau.ReadOnly = true;
        // 
        // colCbTietGiangChinh
        // 
        colCbTietGiangChinh.DataPropertyName = "TietGiangChinh";
        colCbTietGiangChinh.DefaultCellStyle = dataGridViewCellStyle1;
        colCbTietGiangChinh.FillWeight = 70F;
        colCbTietGiangChinh.HeaderText = "Đã PC";
        colCbTietGiangChinh.MinimumWidth = 65;
        colCbTietGiangChinh.Name = "colCbTietGiangChinh";
        colCbTietGiangChinh.ReadOnly = true;
        // 
        // colCbSoTietConLai
        // 
        colCbSoTietConLai.DataPropertyName = "SoTietConLai";
        colCbSoTietConLai.DefaultCellStyle = dataGridViewCellStyle1;
        colCbSoTietConLai.FillWeight = 80F;
        colCbSoTietConLai.HeaderText = "Còn thiếu";
        colCbSoTietConLai.MinimumWidth = 70;
        colCbSoTietConLai.Name = "colCbSoTietConLai";
        colCbSoTietConLai.ReadOnly = true;
        // 
        // colCbTrangThaiPhanCong
        // 
        colCbTrangThaiPhanCong.DataPropertyName = "TrangThaiPhanCong";
        colCbTrangThaiPhanCong.FillWeight = 115F;
        colCbTrangThaiPhanCong.HeaderText = "Trạng thái";
        colCbTrangThaiPhanCong.MinimumWidth = 110;
        colCbTrangThaiPhanCong.Name = "colCbTrangThaiPhanCong";
        colCbTrangThaiPhanCong.ReadOnly = true;
        // 
        // lblBao
        // 
        lblBao.AutoSize = true;
        lblBao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblBao.ForeColor = Color.FromArgb(168, 50, 50);
        lblBao.Margin = new Padding(0, 2, 0, 0);
        lblBao.Name = "lblBao";
        // 
        // UcDashboard
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(khung);
        Font = new Font("Segoe UI", 10.5F);
        Name = "UcDashboard";
        Size = new Size(1060, 700);
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlLocVien.ResumeLayout(false);
        pnlLocVien.PerformLayout();
        pnlLoc.ResumeLayout(false);
        pnlLoc.PerformLayout();
        pnlKpi.ResumeLayout(false);
        the0.ResumeLayout(false);
        the0NoiDung.ResumeLayout(false);
        the1.ResumeLayout(false);
        the1NoiDung.ResumeLayout(false);
        the2.ResumeLayout(false);
        the2NoiDung.ResumeLayout(false);
        theCb.ResumeLayout(false);
        theCbNoiDung.ResumeLayout(false);
        pnlBang.ResumeLayout(false);
        pnlBang.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBoMon).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvCanhBao).EndInit();
        ResumeLayout(false);
    }
}
