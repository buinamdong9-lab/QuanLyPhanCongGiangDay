using System.Data;

namespace QuanLyPhanCongGiangDay.GUI;

internal static class BangB
{
    internal static readonly Color Xanh = Color.FromArgb(30,75,53);
    internal static void Ten(Label l)
    {
        l.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        l.ForeColor = Xanh;
    }

    internal static Button Nut(FlowLayoutPanel panel,string text,Action click,bool chinh=true)
    {
        var b = panel.Controls.OfType<Button>().First(z=>z.Tag==null);
        b.Text=text;b.AccessibleName=text;b.Tag=click;b.Visible=true;
        b.BackColor=chinh?Xanh:Color.White;b.ForeColor=chinh?Color.White:Xanh;
        b.FlatAppearance.BorderColor=Xanh;
        b.Click-=Bam;b.Click+=Bam;
        return b;
    }

    private static void Bam(object? sender,EventArgs e) => ((sender as Button)?.Tag as Action)?.Invoke();

    internal static void An(FlowLayoutPanel panel)
    {
        foreach(Button b in panel.Controls.OfType<Button>()){b.Visible=false;b.Tag=null;}
    }

    internal static void Mau(DataGridView grid)
    {
        grid.BackgroundColor=Color.White;
        grid.BorderStyle=BorderStyle.None;
        grid.GridColor=Color.FromArgb(214,224,215);
        grid.EnableHeadersVisualStyles=false;
        grid.ColumnHeadersHeight=36;
        grid.RowTemplate.Height=32;
        grid.ColumnHeadersDefaultCellStyle.BackColor=Xanh;
        grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Xanh;
        grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(211,233,216);
        grid.DefaultCellStyle.SelectionForeColor=Color.Black;
        grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(245,249,246);
        grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
    }

    internal static string Nhan(string k)=> k switch {
        "Id"=>"Mã","MaLHP"=>"Lớp học phần","MaBM"=>"Bộ môn","MaHK"=>"Học kỳ","MaMH"=>"Mã môn",
        "TenMH"=>"Môn học","MaGV"=>"Mã GV","HoTen"=>"Giáo viên","Tiet"=>"Yêu cầu","Giao"=>"Tiết giao",
        "VaiTro"=>"Vai trò","TrangThai"=>"Trạng thái","SoLop"=>"Số lớp","LoaiPhieu"=>"Loại phiếu",
        "GhiChu"=>"Ghi chú","HanNop"=>"Hạn nộp","LyDo"=>"Lý do","LyDoTuChoi"=>"Lý do từ chối",
        "NguoiTao"=>"Người lập","NguoiNop"=>"Người nộp","NguoiDuyet"=>"Người duyệt","MaPC"=>"Mã PC",
        "NguoiTrienKhai"=>"Triển khai","NguoiDeNghi"=>"Người đề nghị","NgayDeNghi"=>"Ngày gửi",
        "PhuongAn"=>"Phương án","LyDoTraLai"=>"Yêu cầu sửa",_=>k};

    internal static void Hien(DataGridView grid,DataView view,bool con=false)
    {
        grid.DataSource=null;
        grid.Columns.Clear();
        grid.AutoGenerateColumns=true;
        grid.DataSource=view;
        foreach(DataGridViewColumn col in grid.Columns)
        {
            col.HeaderText=Nhan(col.Name);
            col.Visible=col.Name!="Ban" && (!con||col.Name!="Id");
            if(col.ValueType==typeof(DateTime))col.DefaultCellStyle.Format="dd/MM/yyyy";
        }
        grid.AutoGenerateColumns=false;
    }
}