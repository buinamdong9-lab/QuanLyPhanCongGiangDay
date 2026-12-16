using QuanLyPhanCongGiangDay.Optimization;
using QuanLyPhanCongGiangDay.DAL;
using System.Data;
using System.Text.Json;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.BLL;

namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmPhuongAnB : Form
{
    private readonly LenhB x=new();
    private readonly Phien phien=null!;
    private readonly DataSet data=new();
    private readonly Dictionary<string,int> tai=[];
    private readonly Dictionary<string,int> muc=[];
    private bool ChonLop=>x.Lenh is "Tao" or "ThemLop" or "Sua";
    public FrmPhuongAnB()
    {
        InitializeComponent();
        BangB.Ten(tieuDe);BangB.Mau(luoi);
        luoi.ReadOnly=false;
        luoi.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        coll.MinimumWidth=138;
        colten.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
        luoi.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        colten.FillWeight=160;colg.FillWeight=185;colv.FillWeight=83;coll.FillWeight=64;colt.FillWeight=54;cols.FillWeight=55;
        han.Format=DateTimePickerFormat.Custom;han.CustomFormat="dd/MM/yyyy";
        lblHan.Size=new Size(84,32);lblHan.TextAlign=ContentAlignment.MiddleLeft;
        foreach(DataGridViewColumn c in luoi.Columns){c.ReadOnly=c.Name is "coll" or "colmh" or "colten" or "colt";c.Name=c.Name[3..];}
        luoi.EditMode=DataGridViewEditMode.EditOnEnter;
        luoi.CurrentCellDirtyStateChanged+=(_,_)=>{
            if(luoi.IsCurrentCellDirty && luoi.CurrentCell is DataGridViewComboBoxCell or DataGridViewCheckBoxCell)
                luoi.CommitEdit(DataGridViewDataErrorContexts.Commit);
        };
    }

    internal FrmPhuongAnB(DataSet ds,LenhB lenh,Phien p):this()
    {
        data=ds;x=lenh;phien=p;
        tieuDe.Text=x.Lenh switch{"Sua"=>$"Sửa phiếu #{x.Id}  •  {x.HK}  /  {x.BM}","Tao"=>"Lập phiếu giao lớp học phần","ThemLop"=>"Bổ sung lớp vào phiếu",
          "DeNghi"=>"Đề nghị điều chỉnh • "+x.Lop,_=>$"Phân công giáo viên • Phiếu #{x.Id} • {x.HK}"};
        if(ChonLop)Lop();else PhanCong();
        if(x.Lenh=="Luu")BangB.Nut(nut,"Lưu nháp",()=>Ghi("Luu"),false);
        BangB.Nut(nut,x.Lenh switch{"Sua"=>"Lưu thay đổi","Luu"=>"Nộp lên khoa","DeNghi"=>"Gửi đề nghị",_=>"Giao lớp cho bộ môn"},
            ()=>Ghi(x.Lenh=="Luu"?"Nop":x.Lenh));
        BangB.Nut(nut,"Đóng",Close,false);
        luoi.CellValueChanged+=(_,_)=>Tinh();
        luoi.SelectionChanged+=(_,_)=>Tinh();
        Tinh();
    }

    private void Lop()
    {
        nhom.Visible=true;lyDo.Visible=han.Visible=lblHan.Visible=x.Lenh=="Tao";
        foreach(string c in new[]{"g","v","s"})luoi.Columns.Remove(c);
        var rows=data.Tables[5].AsEnumerable().Where(r=>x.Lenh=="Tao"||(r.Field<string>("MaHK")==x.HK&&r.Field<string>("MaBM")==x.BM)).ToList();
        if(x.Lenh=="Sua")
        {
            nhom.Visible=false;
            lyDo.Visible=han.Visible=lblHan.Visible=true;
            var f=data.Tables[0].AsEnumerable().Single(r=>(int)r["Id"]==x.Id);
            lyDo.Text=f["GhiChu"].ToString();
            if(f["HanNop"] is DateTime date)han.Value=date;
            han.Checked=!f.IsNull("HanNop");
            foreach(var group in data.Tables[1].AsEnumerable().Where(r=>(int)r["Id"]==x.Id).GroupBy(r=>r["MaLHP"]))
            {
                var r=group.First();
                int i=luoi.Rows.Add(true,r["MaLHP"],r["MaMH"],r["TenMH"],r["Tiet"]);
                if(!group.Any(z=>!z.IsNull("MaGV")))continue;
                var check=luoi.Rows[i].Cells["chon"];
                check.ReadOnly=true;
                check.Style.BackColor=Color.Gainsboro;
                check.ToolTipText="Lớp đã có giáo viên, không được bỏ.";
            }
            foreach(var r in rows)luoi.Rows.Add(false,r["MaLHP"],r["MaMH"],r["TenMH"],r["Tiet"]);
            return;
        }
        var groups=rows.GroupBy(r=>(hk:r["MaHK"].ToString(),bm:r["MaBM"].ToString())).ToList();
        nhom.SelectedIndexChanged+=(_,_)=>{
            var g=groups[nhom.SelectedIndex];x.HK=g.Key.hk;x.BM=g.Key.bm;
            luoi.Rows.Clear();
            foreach(var r in g)luoi.Rows.Add(false,r["MaLHP"],r["MaMH"],r["TenMH"],r["Tiet"]);
            Tinh();
        };
        foreach(var g in groups)nhom.Items.Add(g.Key.hk+"    /    "+g.Key.bm);
        if(groups.Count>0)nhom.SelectedIndex=0;
        BangB.Nut(loc,"Chọn tất cả",()=>{foreach(DataGridViewRow r in luoi.Rows)r.Cells[0].Value=true;},false);
    }

    private void PhanCong()
    {
        var lop=data.Tables[x.Lenh=="Luu"?1:2].AsEnumerable().Where(r=>x.Lenh=="Luu"?(int)r["Id"]==x.Id:r["MaLHP"].ToString()==x.Lop).ToList();
        foreach(DataRow r in data.Tables[2].Rows)
            if(r["MaHK"].ToString()==x.HK&&r["MaLHP"].ToString()!=x.Lop)
                tai[r["MaGV"].ToString()!]=tai.GetValueOrDefault(r["MaGV"].ToString()!)+(int)r["Giao"];
        var gv=new DataTable { Columns = { "Ma", "Ten" } };gv.Rows.Add("","Chưa chọn");
        foreach(var r in data.Tables[6].AsEnumerable().Where(r=>r["MaBM"].ToString()==x.BM).OrderBy(r=>tai.GetValueOrDefault(r["MaGV"].ToString()!)))
        {
            string ma=r["MaGV"].ToString()!;muc[ma]=(int)r["DinhMucTiet"];
            gv.Rows.Add(ma,$"{ma} • {r["HoTen"]} ({tai.GetValueOrDefault(ma)}/{muc[ma]})");
        }
        luoi.Columns.Remove("chon");luoi.Columns.Remove("mh");
        colg.DataSource=gv;colg.DisplayMember="Ten";colg.ValueMember="Ma";colg.DropDownWidth=360;
        colv.Items.AddRange("Giảng chính","Trợ giảng");
        foreach(var r in lop)
        {
            string ma=r["MaGV"].ToString()!;
            if(ma!=""&&!muc.ContainsKey(ma))gv.Rows.Add(ma,ma+" • Không còn hoạt động");
            luoi.Rows.Add(r["MaLHP"],r["TenMH"],r["Tiet"],ma,r.IsNull("VaiTro")?"Giảng chính":r["VaiTro"],r.IsNull("Giao")?r["Tiet"]:r["Giao"]);
        }
        BangB.Nut(loc,"Thêm giáo viên",Them,false);
        BangB.Nut(loc,"Bỏ giáo viên",Bo,false);
        BangB.Nut(loc,"Gợi ý",GoiY,false);
        if(x.Lenh=="Luu")
        {
            BangB.Nut(loc,"Khóa / mở dòng",()=>{
                if(luoi.CurrentRow is not {} row || GiaTri(row,"g")=="")return;
                row.ReadOnly=!row.ReadOnly;
                row.DefaultCellStyle.BackColor=row.ReadOnly?Color.LightGoldenrodYellow:Color.White;
                tomTat.Text=row.ReadOnly?"Đã khóa dòng khi tạo phương án.":"Đã mở khóa dòng.";
            },false);
            BangB.Nut(loc,"Tự động phân công",TuDong);
        }
        if(x.Lenh=="DeNghi"){lyDo.PlaceholderText="Lý do điều chỉnh (bắt buộc)";lblLyDo.Visible=lyDo.Visible=true;}
    }

    private IEnumerable<DataGridViewRow> Ds=>luoi.Rows.Cast<DataGridViewRow>();
    private static string GiaTri(DataGridViewRow r,string k)=>r.Cells[k].Value?.ToString()??"";
    private static int So(DataGridViewRow r,string k)=>int.TryParse(GiaTri(r,k),out int v)&&v is >0 and <=32767?v:0;
    private async void TuDong()
    {
        luoi.EndEdit();
        if(ChonLop&&!Ds.Any(r=>r.Cells[0].Value is true))
        {
            MessageBox.Show(this,"Chọn ít nhất một lớp học phần.","Kiểm tra phiếu");
            return;
        }Enabled=false;
        try
        {
            var rows=Ds.Select(r=>new Dong(GiaTri(r,"l"),GiaTri(r,"ten"),So(r,"t"),GiaTri(r,"g"),GiaTri(r,"v"),So(r,"s"),r.ReadOnly)).ToList();
            var d=await ToiUuDAL.Doc(phien,x.Id);
            using var f=new FrmToiUu(phien,d,x.Id,rows,muc,tai);
            Enabled=true;
            if(f.ShowDialog(this)!=DialogResult.OK)return;
            luoi.Rows.Clear();
            foreach(var r in f.Result)
            {
                var v=luoi.Rows[luoi.Rows.Add(r.Lop,r.Mon,r.Tong,r.GV,r.Vai,r.Tiet)];
                if(r.Khoa){v.ReadOnly=true;v.DefaultCellStyle.BackColor=Color.LightGoldenrodYellow;}
            }
            Tinh();
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message);}
        finally{Enabled=true;}
    }
    private void Them()
    {
        if(luoi.CurrentRow is not {} r)return;
        luoi.Rows.Insert(r.Index+1,GiaTri(r,"l"),GiaTri(r,"ten"),So(r,"t"),"","Giảng chính",0);
        luoi.CurrentCell=luoi.Rows[r.Index+1].Cells["g"];
        Tinh();
    }
    private void Bo()
    {
        if(luoi.CurrentRow is not {} r)return;
        if(r.ReadOnly)return;
        if(Ds.Count(d=>GiaTri(d,"l")==GiaTri(r,"l"))>1)luoi.Rows.Remove(r);
        else r.Cells["g"].Value="";
        Tinh();
    }
    private int Tong(string gv)=>tai.GetValueOrDefault(gv)+Ds.Where(r=>GiaTri(r,"g")==gv).Sum(r=>So(r,"s"));
    private void GoiY()
    {
        if(luoi.CurrentRow is not {} r)return;
        if(r.ReadOnly)return;
        var ma=muc.Keys.Where(g=>!Ds.Any(d=>GiaTri(r,"l")==GiaTri(d,"l")&&GiaTri(d,"g")==g))
            .OrderBy(g=>Tong(g)-muc[g]).FirstOrDefault();
        if(ma!=null)r.Cells["g"].Value=ma;
        Tinh();
    }
    private void Tinh()
    {
        if(ChonLop)
        {
            var chon=Ds.Where(r=>r.Cells[0].Value is true).ToList();
            tomTat.Text=luoi.Rows.Count==0?"Không còn lớp đang mở chưa giao.":$"Đã chọn {chon.Count} lớp • {chon.Sum(r=>So(r,"t"))} tiết";
            if(x.Lenh=="Sua")tomTat.Text+="    •    Ô xám là lớp đã có giáo viên, không thể bỏ.";
        }
        else if(luoi.CurrentRow is {} r)
        {
            string l=GiaTri(r,"l"),ma=GiaTri(r,"g");
            int s=Ds.Where(d=>GiaTri(d,"l")==l&&GiaTri(d,"g")!=""&&GiaTri(d,"v")=="Giảng chính").Sum(d=>So(d,"s"));
            int con=So(r,"t")-s;
            tomTat.Text=$"{l} • Giảng chính {s}/{So(r,"t")} tiết • "+(con>=0?$"Còn thiếu {con}":$"Vượt {-con}")+" tiết";
            if(ma!="")tomTat.Text+=$"    |    {ma} • {Tong(ma)}/{muc.GetValueOrDefault(ma)} tiết";
            var vuot=muc.Keys.Where(g=>Tong(g)>muc[g]&&Ds.Any(d=>GiaTri(d,"g")==g)).ToArray();
            if(vuot.Length>0)tomTat.Text+="\nVượt định mức: "+string.Join(", ",vuot);
        }
    }
    private async void Ghi(string lenh)
    {
        luoi.EndEdit();
        if(ChonLop&&!Ds.Any(r=>r.Cells[0].Value is true))
        {
            MessageBox.Show(this,"Chọn ít nhất một lớp học phần.","Kiểm tra phiếu");
            return;
        }
        x.Json=ChonLop?JsonSerializer.Serialize(Ds.Where(r=>r.Cells[0].Value is true).Select(r=>new{l=GiaTri(r,"l")})):
            JsonSerializer.Serialize(Ds.Select(r=>new{l=GiaTri(r,"l"),g=GiaTri(r,"g"),v=GiaTri(r,"g")==""?null:GiaTri(r,"v"),s=GiaTri(r,"g")==""?(int?)null:So(r,"s")}));
        x.Han=han.Checked?han.Value.Date:null;x.LyDo=lyDo.Text;
        Enabled=false;
        try
        {
            var cmd=new LenhB{Lenh=lenh,Id=x.Id,Ban=x.Ban,Lop=x.Lop,HK=x.HK,BM=x.BM,Han=x.Han,LyDo=x.LyDo,Json=x.Json};
            x.Id=await PhieuBBll.Ghi(phien,cmd);
            DialogResult=DialogResult.OK;
        }
        catch(Exception ex){MessageBox.Show(this,ex.Message,"Kiểm tra phương án");}
        finally{Enabled=true;}
    }
}
