namespace QuanLyPhanCongGiangDay.GUI;

partial class FrmTaoPhieuKhoa
{
    private TableLayoutPanel khung = null!;
    private TableLayoutPanel pnlThongTin = null!;
    private Label lblHocKy = null!;
    private ComboBox cboHocKy = null!;
    private Label lblBoMon = null!;
    private ComboBox cboBoMon = null!;
    private Label lblHanNop = null!;
    private DateTimePicker dtpHanNop = null!;
    private Label lblGhiChu = null!;
    private TextBox txtGhiChu = null!;
    private CheckBox chkTaoTatCaBoMon = null!;
    private Label lblDanhSachMon = null!;
    private DataGridView dgvMonHoc = null!;
    private DataGridViewCheckBoxColumn colMonChon = null!;
    private DataGridViewTextBoxColumn colMonMa = null!;
    private DataGridViewTextBoxColumn colMonTen = null!;
    private DataGridViewTextBoxColumn colMonSoTinChi = null!;
    private DataGridViewTextBoxColumn colMonTietLyThuyet = null!;
    private DataGridViewTextBoxColumn colMonTietThucHanh = null!;
    private DataGridViewTextBoxColumn colMonSoTietGiao = null!;
    private FlowLayoutPanel pnlNut = null!;
    private Button btnLuu = null!;
    private Button btnHuy = null!;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        khung = new TableLayoutPanel();
        pnlThongTin = new TableLayoutPanel();
        lblHocKy = new Label();
        cboHocKy = new ComboBox();
        lblBoMon = new Label();
        cboBoMon = new ComboBox();
        lblHanNop = new Label();
        dtpHanNop = new DateTimePicker();
        lblGhiChu = new Label();
        txtGhiChu = new TextBox();
        chkTaoTatCaBoMon = new CheckBox();
        lblDanhSachMon = new Label();
        dgvMonHoc = new DataGridView();
        colMonChon = new DataGridViewCheckBoxColumn();
        colMonMa = new DataGridViewTextBoxColumn();
        colMonTen = new DataGridViewTextBoxColumn();
        colMonSoTinChi = new DataGridViewTextBoxColumn();
        colMonTietLyThuyet = new DataGridViewTextBoxColumn();
        colMonTietThucHanh = new DataGridViewTextBoxColumn();
        colMonSoTietGiao = new DataGridViewTextBoxColumn();
        pnlNut = new FlowLayoutPanel();
        btnHuy = new Button();
        btnLuu = new Button();
        khung.SuspendLayout();
        pnlThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMonHoc).BeginInit();
        pnlNut.SuspendLayout();
        SuspendLayout();
        // 
        // khung
        // 
        khung.BackColor = Color.FromArgb(243, 245, 239);
        khung.ColumnCount = 1;
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        khung.Controls.Add(pnlThongTin, 0, 0);
        khung.Controls.Add(chkTaoTatCaBoMon, 0, 1);
        khung.Controls.Add(lblDanhSachMon, 0, 2);
        khung.Controls.Add(dgvMonHoc, 0, 3);
        khung.Controls.Add(pnlNut, 0, 4);
        khung.Dock = DockStyle.Fill;
        khung.Location = new Point(0, 0);
        khung.Name = "khung";
        khung.Padding = new Padding(16);
        khung.RowCount = 5;
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle());
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        khung.RowStyles.Add(new RowStyle());
        khung.Size = new Size(820, 520);
        khung.TabIndex = 0;
        // 
        // pnlThongTin
        // 
        pnlThongTin.AutoSize = true;
        pnlThongTin.ColumnCount = 4;
        pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95F));
        pnlThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        pnlThongTin.Controls.Add(lblHocKy, 0, 0);
        pnlThongTin.Controls.Add(cboHocKy, 1, 0);
        pnlThongTin.Controls.Add(lblBoMon, 2, 0);
        pnlThongTin.Controls.Add(cboBoMon, 3, 0);
        pnlThongTin.Controls.Add(lblHanNop, 0, 1);
        pnlThongTin.Controls.Add(dtpHanNop, 1, 1);
        pnlThongTin.Controls.Add(lblGhiChu, 2, 1);
        pnlThongTin.Controls.Add(txtGhiChu, 3, 1);
        pnlThongTin.Dock = DockStyle.Fill;
        pnlThongTin.Location = new Point(19, 19);
        pnlThongTin.Name = "pnlThongTin";
        pnlThongTin.RowCount = 2;
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.RowStyles.Add(new RowStyle());
        pnlThongTin.Size = new Size(782, 93);
        pnlThongTin.TabIndex = 0;
        // 
        // lblHocKy
        // 
        lblHocKy.Anchor = AnchorStyles.Left;
        lblHocKy.AutoSize = true;
        lblHocKy.Location = new Point(3, 9);
        lblHocKy.Name = "lblHocKy";
        lblHocKy.Size = new Size(72, 25);
        lblHocKy.TabIndex = 0;
        lblHocKy.Text = "Học kỳ:";
        // 
        // cboHocKy
        // 
        cboHocKy.Dock = DockStyle.Fill;
        cboHocKy.DropDownStyle = ComboBoxStyle.DropDownList;
        cboHocKy.Location = new Point(94, 4);
        cboHocKy.Margin = new Padding(4, 4, 12, 6);
        cboHocKy.Name = "cboHocKy";
        cboHocKy.Size = new Size(282, 33);
        cboHocKy.TabIndex = 1;
        // 
        // lblBoMon
        // 
        lblBoMon.Anchor = AnchorStyles.Left;
        lblBoMon.AutoSize = true;
        lblBoMon.Location = new Point(391, 9);
        lblBoMon.Name = "lblBoMon";
        lblBoMon.Size = new Size(81, 25);
        lblBoMon.TabIndex = 2;
        lblBoMon.Text = "Bộ môn:";
        // 
        // cboBoMon
        // 
        cboBoMon.Dock = DockStyle.Fill;
        cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBoMon.Location = new Point(487, 4);
        cboBoMon.Margin = new Padding(4, 4, 4, 6);
        cboBoMon.Name = "cboBoMon";
        cboBoMon.Size = new Size(291, 33);
        cboBoMon.TabIndex = 3;
        cboBoMon.SelectedIndexChanged += BoMon_SelectedIndexChanged;
        // 
        // lblHanNop
        // 
        lblHanNop.Anchor = AnchorStyles.Left;
        lblHanNop.AutoSize = true;
        lblHanNop.Location = new Point(3, 43);
        lblHanNop.Name = "lblHanNop";
        lblHanNop.Size = new Size(51, 50);
        lblHanNop.TabIndex = 4;
        lblHanNop.Text = "Hạn nộp:";
        // 
        // dtpHanNop
        // 
        dtpHanNop.Dock = DockStyle.Fill;
        dtpHanNop.Format = DateTimePickerFormat.Short;
        dtpHanNop.Location = new Point(94, 47);
        dtpHanNop.Margin = new Padding(4, 4, 12, 6);
        dtpHanNop.Name = "dtpHanNop";
        dtpHanNop.ShowCheckBox = true;
        dtpHanNop.Size = new Size(282, 32);
        dtpHanNop.TabIndex = 5;
        // 
        // lblGhiChu
        // 
        lblGhiChu.Anchor = AnchorStyles.Left;
        lblGhiChu.AutoSize = true;
        lblGhiChu.Location = new Point(391, 55);
        lblGhiChu.Name = "lblGhiChu";
        lblGhiChu.Size = new Size(81, 25);
        lblGhiChu.TabIndex = 6;
        lblGhiChu.Text = "Ghi chú:";
        // 
        // txtGhiChu
        // 
        txtGhiChu.Dock = DockStyle.Fill;
        txtGhiChu.Location = new Point(487, 47);
        txtGhiChu.Margin = new Padding(4, 4, 4, 6);
        txtGhiChu.MaxLength = 300;
        txtGhiChu.Name = "txtGhiChu";
        txtGhiChu.Size = new Size(291, 32);
        txtGhiChu.TabIndex = 7;
        // 
        // chkTaoTatCaBoMon
        // 
        chkTaoTatCaBoMon.AutoSize = true;
        chkTaoTatCaBoMon.Location = new Point(16, 119);
        chkTaoTatCaBoMon.Margin = new Padding(0, 4, 0, 2);
        chkTaoTatCaBoMon.Name = "chkTaoTatCaBoMon";
        chkTaoTatCaBoMon.Size = new Size(788, 29);
        chkTaoTatCaBoMon.TabIndex = 1;
        chkTaoTatCaBoMon.Text = "Tạo hàng loạt phiếu cho tất cả Bộ môn chưa có phiếu trong Khoa (tự động nạp đủ môn & số tiết chuẩn)";
        chkTaoTatCaBoMon.CheckedChanged += TaoTatCaBoMon_CheckedChanged;
        // 
        // lblDanhSachMon
        // 
        lblDanhSachMon.AutoSize = true;
        lblDanhSachMon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDanhSachMon.ForeColor = Color.FromArgb(35, 61, 36);
        lblDanhSachMon.Location = new Point(16, 158);
        lblDanhSachMon.Margin = new Padding(0, 8, 0, 6);
        lblDanhSachMon.Name = "lblDanhSachMon";
        lblDanhSachMon.Size = new Size(743, 25);
        lblDanhSachMon.TabIndex = 2;
        lblDanhSachMon.Text = "Danh sách Môn học & Số tiết giao cho Bộ môn (có thể sửa trực tiếp cột Số tiết giao):";
        // 
        // dgvMonHoc
        // 
        dgvMonHoc.AllowUserToAddRows = false;
        dgvMonHoc.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 245);
        dgvMonHoc.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMonHoc.BackgroundColor = Color.White;
        dgvMonHoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvMonHoc.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(53, 78, 50);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dgvMonHoc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvMonHoc.ColumnHeadersHeight = 38;
        dgvMonHoc.Columns.AddRange(new DataGridViewColumn[] { colMonChon, colMonMa, colMonTen, colMonSoTinChi, colMonTietLyThuyet, colMonTietThucHanh, colMonSoTietGiao });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 38, 29);
        dataGridViewCellStyle3.Padding = new Padding(6, 2, 6, 2);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(222, 233, 207);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(35, 61, 36);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvMonHoc.DefaultCellStyle = dataGridViewCellStyle3;
        dgvMonHoc.Dock = DockStyle.Fill;
        dgvMonHoc.EditMode = DataGridViewEditMode.EditOnEnter;
        dgvMonHoc.EnableHeadersVisualStyles = false;
        dgvMonHoc.GridColor = Color.FromArgb(205, 213, 199);
        dgvMonHoc.Location = new Point(19, 192);
        dgvMonHoc.Name = "dgvMonHoc";
        dgvMonHoc.RowHeadersVisible = false;
        dgvMonHoc.RowHeadersWidth = 51;
        dgvMonHoc.RowTemplate.Height = 36;
        dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMonHoc.Size = new Size(782, 263);
        dgvMonHoc.TabIndex = 3;
        // 
        // colMonChon
        // 
        colMonChon.FillWeight = 28F;
        colMonChon.HeaderText = "Chọn";
        colMonChon.MinimumWidth = 6;
        colMonChon.Name = "colMonChon";
        // 
        // colMonMa
        // 
        colMonMa.FillWeight = 55F;
        colMonMa.HeaderText = "Mã môn";
        colMonMa.MinimumWidth = 6;
        colMonMa.Name = "colMonMa";
        colMonMa.ReadOnly = true;
        // 
        // colMonTen
        // 
        colMonTen.FillWeight = 175F;
        colMonTen.HeaderText = "Tên môn học";
        colMonTen.MinimumWidth = 6;
        colMonTen.Name = "colMonTen";
        colMonTen.ReadOnly = true;
        // 
        // colMonSoTinChi
        // 
        colMonSoTinChi.FillWeight = 40F;
        colMonSoTinChi.HeaderText = "Số TC";
        colMonSoTinChi.MinimumWidth = 6;
        colMonSoTinChi.Name = "colMonSoTinChi";
        colMonSoTinChi.ReadOnly = true;
        // 
        // colMonTietLyThuyet
        // 
        colMonTietLyThuyet.FillWeight = 45F;
        colMonTietLyThuyet.HeaderText = "Tiết LT";
        colMonTietLyThuyet.MinimumWidth = 6;
        colMonTietLyThuyet.Name = "colMonTietLyThuyet";
        colMonTietLyThuyet.ReadOnly = true;
        // 
        // colMonTietThucHanh
        // 
        colMonTietThucHanh.FillWeight = 45F;
        colMonTietThucHanh.HeaderText = "Tiết TH";
        colMonTietThucHanh.MinimumWidth = 6;
        colMonTietThucHanh.Name = "colMonTietThucHanh";
        colMonTietThucHanh.ReadOnly = true;
        // 
        // colMonSoTietGiao
        // 
        colMonSoTietGiao.FillWeight = 62F;
        colMonSoTietGiao.HeaderText = "Số tiết giao";
        colMonSoTietGiao.MinimumWidth = 6;
        colMonSoTietGiao.Name = "colMonSoTietGiao";
        // 
        // pnlNut
        // 
        pnlNut.AutoSize = true;
        pnlNut.Controls.Add(btnHuy);
        pnlNut.Controls.Add(btnLuu);
        pnlNut.Dock = DockStyle.Fill;
        pnlNut.FlowDirection = FlowDirection.RightToLeft;
        pnlNut.Location = new Point(16, 470);
        pnlNut.Margin = new Padding(0, 12, 0, 0);
        pnlNut.Name = "pnlNut";
        pnlNut.Size = new Size(788, 34);
        pnlNut.TabIndex = 4;
        // 
        // btnHuy
        // 
        btnHuy.FlatStyle = FlatStyle.Flat;
        btnHuy.Location = new Point(698, 0);
        btnHuy.Margin = new Padding(8, 0, 0, 0);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(90, 34);
        btnHuy.TabIndex = 1;
        btnHuy.Text = "Hủy";
        btnHuy.Click += Huy_Click;
        // 
        // btnLuu
        // 
        btnLuu.BackColor = Color.FromArgb(53, 78, 50);
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.ForeColor = Color.White;
        btnLuu.Location = new Point(600, 0);
        btnLuu.Margin = new Padding(8, 0, 0, 0);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(90, 34);
        btnLuu.TabIndex = 0;
        btnLuu.Text = "Tạo";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += Luu_Click;
        // 
        // FrmTaoPhieuKhoa
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(243, 245, 239);
        ClientSize = new Size(820, 520);
        Controls.Add(khung);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmTaoPhieuKhoa";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tạo phiếu phân công";
        khung.ResumeLayout(false);
        khung.PerformLayout();
        pnlThongTin.ResumeLayout(false);
        pnlThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMonHoc).EndInit();
        pnlNut.ResumeLayout(false);
        ResumeLayout(false);
    }
}
