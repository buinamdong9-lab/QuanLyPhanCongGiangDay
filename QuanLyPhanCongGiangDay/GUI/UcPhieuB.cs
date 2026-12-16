using System.Data;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DTO;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class UcPhieuB : UserControl
{
    internal bool SoPhieu;
    private Phien phien=null!;
    private DataSet data=new();
    private int trang;
    private string tt="";
    private bool dangNap;
    private int pageDs, pageCt;
    private DataView? dayDu;
    private object? maDangXem;
    private string KhoaDong => trang==2?"MaPC":"Id";
    private DataRow? Dong => (ds.CurrentRow?.DataBoundItem as DataRowView)?.Row;
    private bool QuanTri=>phien.VaiTro=="Admin";
    private bool Khoa=>phien.VaiTro=="Trưởng khoa";
    private bool BoMon=>phien.VaiTro=="Chủ nhiệm bộ môn";

    public UcPhieuB()
    {
        InitializeComponent();
        BangB.Ten(tieuDe);
        BangB.Mau(ds);
        BangB.Mau(chiTiet);
        ds.SelectionChanged+=(_,_)=>{if(!dangNap) ChiTiet();};
        tim.TextChanged+=(_,_)=>LocLai();
        foreach(var c in new[]{hocKy,boMonLoc,trangThai}) c.SelectedIndexChanged+=(_,_)=>LocLai();
        foreach(var c in new[]{coDs,coCt})
        {
            c.Items.AddRange([10,20,50,100]);
            c.SelectedIndex=0;
        }
        void Chuyen(int n){pageDs=n;DanhSach();}
        void Xem(int n){pageCt=n;ChiTiet();}
        dauDs.Click+=(_,_)=>Chuyen(0);
        truocDs.Click+=(_,_)=>Chuyen(pageDs-1);
        sauDs.Click+=(_,_)=>Chuyen(pageDs+1);
        cuoiDs.Click+=(_,_)=>Chuyen(int.MaxValue);
        coDs.SelectedIndexChanged+=(_,_)=>Chuyen(0);
        dauCt.Click+=(_,_)=>Xem(0);
        truocCt.Click+=(_,_)=>Xem(pageCt-1);
        sauCt.Click+=(_,_)=>Xem(pageCt+1);
        cuoiCt.Click+=(_,_)=>Xem(int.MaxValue);
        coCt.SelectedIndexChanged+=(_,_)=>Xem(0);
        ds.CellDoubleClick+=(_,e)=>{if(e.RowIndex>=0)MoRong(true);};
        quayLai.Click+=(_,_)=>MoRong(false);
        BangB.Nut(loc,"Tải lại",async ()=>await Tai(),false);
        Resize+=(_,_)=>ds.Height=Math.Clamp(Height/3,120,300);
    }

    internal async Task MoAsync(Phien p)
    {
        dangNap=true;
        MoRong(false);
        pageDs=pageCt=0;
        maDangXem=null;
        tim.Clear();
        hocKy.Items.Clear();boMonLoc.Items.Clear();trangThai.Items.Clear();
        phien=p;
        trang=0;
        tt=QuanTri&&!SoPhieu?"Đã duyệt":"";
        tieuDe.Text=QuanTri?(SoPhieu?"Sổ phiếu phân công":"Triển khai phân công"):Khoa?"Quản lý phiếu của khoa":"Phân công giảng dạy của bộ môn";
        await Tai(false);
    }

    private async Task Tai(bool giu=true)
    {
        Enabled=false;
        try
        {
            var key=giu?Dong?[KhoaDong]:null;
            data=await PhieuBBll.Doc(phien);
            BoLoc();
            DanhSach(key);
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message,"Không tải được phiếu");}
        finally{dangNap=false;Enabled=true;}
    }

    private void Chon(int i,string status="")
    {
        dangNap=true;
        trang=i;tt=status;pageDs=pageCt=0;maDangXem=null;
        tim.Clear();trangThai.Items.Clear();BoLoc();DanhSach();
    }

    private void MoRong(bool mo)
    {
        ds.Visible=barDs.Visible=loc.Visible=tabs.Visible=!mo;
        quayLai.Visible=mo;
    }

    private void BoLoc()
    {
        dangNap=true;
        void Nap(ComboBox c,string col,string all)
        {
            var old=c.SelectedItem;
            c.Items.Clear();
            c.Items.Add(all);
            foreach(string value in data.Tables[trang].AsEnumerable()
                .Where(r=>tt==""||r["TrangThai"].ToString()==tt)
                .Select(r=>r[col].ToString()!).Distinct().Order()) c.Items.Add(value);
            c.SelectedIndex=old==null?0:Math.Max(0,c.Items.IndexOf(old));
        }
        Nap(hocKy,"MaHK","Mọi học kỳ");
        Nap(boMonLoc,"MaBM","Mọi bộ môn");
        trangThai.Visible=trang!=2&&tt=="";
        if(trang!=2&&tt=="")Nap(trangThai,"TrangThai","Mọi trạng thái");
    }

    private void LocLai()
    {
        if(dangNap||data.Tables.Count==0)return;
        pageDs=0;DanhSach();
    }

    private void HienTrang(DataGridView grid, DataView all, ref int page, ComboBox size,
        Label label,Button first,Button prev,Button next,Button last)
    {
        int n=(int)size.SelectedItem!,max=Math.Max(0,(all.Count-1)/n);
        page=Math.Clamp(page,0,max);
        var part=all.Table!.Clone();
        int start=page*n,end=Math.Min(start+n,all.Count);
        for(int i=start;i<end;i++)part.ImportRow(all[i].Row);
        BangB.Hien(grid,part.DefaultView,grid==chiTiet);
        foreach(DataGridViewColumn col in grid.Columns)col.SortMode=DataGridViewColumnSortMode.NotSortable;
        first.Enabled=prev.Enabled=page>0;
        next.Enabled=last.Enabled=page<max;
        label.Text=all.Count==0?"0 dòng":$"Trang {page+1}/{max+1}   •   {start+1}–{end} / {all.Count} dòng";
    }

    private void DanhSach(object? key=null)
    {
        dangNap=true;
        BangB.An(tabs);
        void Tab(string t,int i,string s="")=>BangB.Nut(tabs,t,()=>Chon(i,s),trang==i&&tt==s);
        if(QuanTri&&!SoPhieu){Tab("Chờ triển khai",0,"Đã duyệt");Tab("Đã triển khai",0,"Đã triển khai");}
        else Tab("Phiếu phân công",0);
        Tab("Phân công hiện tại",2);
        Tab("Điều chỉnh",3);
        var table=data.Tables[trang].Clone();
        foreach(DataRow row in data.Tables[trang].Rows)
        {
            if(tt!="" && row["TrangThai"].ToString()!=tt)continue;
            if(hocKy.SelectedIndex>0&&hocKy.Text!=row["MaHK"].ToString())continue;
            if(boMonLoc.SelectedIndex>0&&boMonLoc.Text!=row["MaBM"].ToString())continue;
            if(trang!=2&&tt==""&&trangThai.SelectedIndex>0&&trangThai.Text!=row["TrangThai"].ToString())continue;
            if(!row.ItemArray.Any(v=>v?.ToString()?.Contains(tim.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)==true))continue;
            if(key!=null&&Equals(key,row[KhoaDong]))pageDs=table.Rows.Count/(int)coDs.SelectedItem!;
            table.ImportRow(row);
        }
        HienTrang(ds,table.DefaultView,ref pageDs,coDs,soTrangDs,dauDs,truocDs,sauDs,cuoiDs);
        if(key!=null)
            foreach(DataGridViewRow r in ds.Rows)
                if(Equals(key,r.Cells[KhoaDong].Value)){ds.CurrentCell=r.Cells[0];break;}
        dangNap=false;
        ChiTiet();
    }

    private void ChiTiet()
    {
        BangB.An(nut);
        if(Khoa&&trang==0) BangB.Nut(nut,"Lập phiếu",()=>Sua("Tao"));
        var row=Dong;
        if(!Equals(maDangXem,row?[KhoaDong]))pageCt=0;
        maDangXem=row?[KhoaDong];
        barCt.Visible=row!=null;
        if(row==null){MoRong(false);dayDu=null;chiTiet.DataSource=null;chiTiet.Columns.Clear();moTa.Text="Chưa có dữ liệu phù hợp.";return;}
        string st=trang==2?"":row["TrangThai"].ToString()!;
        string filter=trang==2?"MaLHP='"+row["MaLHP"].ToString()!.Replace("'","''")+"'":"Id="+row["Id"];
        var view=new DataView(data.Tables[trang==2?2:trang+1]){RowFilter=filter};
        dayDu=view;
        HienTrang(chiTiet,view,ref pageCt,coCt,soTrangCt,dauCt,truocCt,sauCt,cuoiCt);
        int giao=trang==0?row.Field<int?>("Giao")??0:0;
        int thieu=trang==0?(row.Field<int?>("Tiet")??0)-giao:0;
        moTa.Text=trang switch{
            0=>$"Phiếu #{row["Id"]}   •   {row["MaBM"]}   •   {row["SoLop"]} lớp   •   Giảng chính {giao}/{row["Tiet"]} tiết   •   {(thieu<0?"Vượt":"Thiếu")} {Math.Abs(thieu)} tiết   •   {st}\n{row["GhiChu"]}   {row["LyDoTraLai"]}",
            2=>$"{row["MaLHP"]}   •   {row["TenMH"]}   •   {row["Tiet"]} tiết yêu cầu",
            _=>$"Lớp {row["MaLHP"]}   •   {st}\n{row["LyDo"]}   {row["LyDoTuChoi"]}"};
        bool sua=st is "Chờ phân công" or "Đang phân công" or "Cần chỉnh sửa";
        if(trang==0)
        {
            if(Khoa&&sua) BangB.Nut(nut,"Sửa phiếu",()=>Sua("Sua"));
            if(Khoa&&st=="Chờ phân công"&&!view.Cast<DataRowView>().Any(r=>!r.Row.IsNull("MaGV")))
                Duyet("Xoa","Xóa phiếu");
            if(BoMon&&st=="Chờ duyệt")Duyet("ThuHoi","Thu hồi phiếu");
            if(BoMon&&sua) BangB.Nut(nut,"Phân công giáo viên",()=>Sua("Luu"));
            if(Khoa&&st=="Chờ duyệt"){Duyet("Duyet","Duyệt phiếu");Duyet("Tra","Trả lại",true);}
            if(QuanTri&&!SoPhieu&&st=="Đã duyệt") Duyet("TrienKhai","Triển khai phiếu");
            BangB.Nut(nut,"In phiếu",()=>Xuat(false),false);
            BangB.Nut(nut,"Xuất Excel",()=>Xuat(true),false);
        }
        if(BoMon&&trang==2) BangB.Nut(nut,"Đề nghị điều chỉnh",()=>Sua("DeNghi"));
        if(Khoa&&trang==3&&st=="Chờ duyệt"){Duyet("ChapNhan","Duyệt thay đổi");Duyet("TuChoi","Từ chối",true);}
    }

    private LenhB Lenh(string ma)
    {
        var x=new LenhB{Lenh=ma};
        if(ma=="Tao"||Dong==null)return x;
        var r=Dong;
        x.Id=trang==2?0:(int)r["Id"];
        x.Ban=r["Ban"].ToString();x.HK=r["MaHK"].ToString();x.BM=r["MaBM"].ToString();
        if(trang==2)x.Lop=r["MaLHP"].ToString();
        return x;
    }

    private void Duyet(string ma,string ten,bool lyDo=false)
    {
        BangB.Nut(nut,ten,async ()=>{
            var x=Lenh(ma);
            if(lyDo)
            {
                x.LyDo=Microsoft.VisualBasic.Interaction.InputBox("Nhập lý do",ten);
                if(string.IsNullOrWhiteSpace(x.LyDo))return;
            }
            else if(MessageBox.Show(this,$"{ten} #{x.Id}?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            await Luu(x);
        },!lyDo);
    }

    private async void Sua(string ma)
    {
        var x=Lenh(ma);
        using var dlg=new FrmPhuongAnB(data,x,phien);
        if(dlg.ShowDialog(this)==DialogResult.OK)await Tai();
    }

    private async Task Luu(LenhB x)
    {
        Enabled=false;
        try{await PhieuBBll.Ghi(phien,x);await Tai();
            UxDesktopHelper.BaoKetQuaThaoTac(this,moTa,"Đã cập nhật","Đã xử lý yêu cầu #"+x.Id,moTa.Text);ChiTiet();}
        catch(Exception ex){MessageBox.Show(this,ex.Message,"Chưa cập nhật");}
        finally{Enabled=true;}
    }

    private void Xuat(bool excel)
    {
        try
        {
            var view=dayDu!;
            var cols=chiTiet.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).ToArray();
            var head=cols.Select(c=>c.HeaderText).ToArray();
            var rows=view.Cast<DataRowView>().Select(r=>(IReadOnlyList<object?>)cols.Select(c=>r[c.Name]).ToArray()).ToList();
            string title=$"PHIẾU PHÂN CÔNG GIẢNG DẠY #{Dong!["Id"]}";
            string sub=$"{Dong["MaHK"]} • {Dong["MaBM"]} • {Dong["TrangThai"]} • Tổng yêu cầu {Dong["Tiet"]} tiết";
            if(!excel){InBaoCaoHelper.XemTruocVaIn(this,title,sub,head,rows,ngang:true,chuKy:["CHỦ NHIỆM BỘ MÔN","TRƯỞNG KHOA"]);return;}
            using var file=new SaveFileDialog{Filter="Excel (*.xlsx)|*.xlsx",FileName=$"Phieu_{Dong["Id"]}.xlsx"};
            if(file.ShowDialog(this)==DialogResult.OK)XuatBaoCaoExcel.XuatBang(file.FileName,"Phieu",title,sub,head,rows);
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
    }
}
