using System.Data;
using System.Text.Json;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.Optimization;
namespace QuanLyPhanCongGiangDay.GUI;

public partial class FrmToiUu:Form
{
    private readonly Phien phien=null!;
    private readonly int id;
    private DataSet data=new();
    private List<Dong> input=[];
    internal List<Dong> Result=[];
    private Dictionary<string,int> muc=[],tai=[];
    private List<Buoi> lich=[];
    private CancellationTokenSource? job;
    private bool pc=>id>0;
    public FrmToiUu(){InitializeComponent();}
    internal FrmToiUu(Phien p,DataSet d,int ticket=0,List<Dong>? rows=null,Dictionary<string,int>? limits=null,Dictionary<string,int>? load=null):this()
    {
        phien=p;data=d;id=ticket;
        foreach(var v in new[]{grid,summary,warnings,rules,week})
        {
            v.Columns.Clear();v.AutoGenerateColumns=true;
            v.DataBindingComplete+=(_,_)=>{foreach(DataGridViewColumn col in v.Columns)col.HeaderText=col.HeaderText.Replace('_',' ');};
        }
        grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
        grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.DisplayedCells;
        grid.DefaultCellStyle.Padding=new Padding(4,5,4,5);
        grid.DataBindingComplete+=(_,_)=>{
            foreach(DataGridViewColumn col in grid.Columns)
            {
                col.SortMode=DataGridViewColumnSortMode.NotSortable;
                if(col.Name is "Môn" or "Nhóm")
                {
                    col.MinimumWidth=col.Name=="Môn"?180:135;
                    col.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                    col.FillWeight=col.Name=="Môn"?150:96;
                }
            }
        };
        filters.SetFlowBreak(cuoi,true);
        foreach(Control v in filters.Controls)v.Visible=pc==(v==lblvuot||v==vuot||v==tro);
        if(pc?p.VaiTro!="Chủ nhiệm bộ môn":p.VaiTro!="Admin")throw new UnauthorizedAccessException();
        Text=title.Text=pc?$"Tự động phân công   /   Phiếu {id}":"Tự động lập lịch giảng dạy";
        var names=pc?new[]{"Phân công","Cân đối tiết","Cảnh báo"}:new[]{"Buổi dự kiến","Tiến độ","Cảnh báo","Lưới tuần","Dữ liệu đầu vào"};
        for(int i=0;i<names.Length;i++)pages.TabPages[i].Text=names[i];
        if(pc)
        {
            pages.TabPages.RemoveAt(4);pages.TabPages.RemoveAt(3);
            input=rows!;muc=limits!;tai=load!;
            Number(vuot,"Vượt định mức tối đa (%)",0,100,0);
            tro.Text="Bố trí trợ giảng cho tiết thực hành";tro.AutoSize=true;
            undo.Click+=(_,_)=>Hien(input);
            Hien(input);
            vuot.ValueChanged+=(_,_)=>Hien(input);
            tro.CheckedChanged+=(_,_)=>Hien(input);
        }
        else
        {
            save.Text="Lưu lịch";undo.Text="Bỏ dự kiến";
            undo.Click+=(_,_)=>ResetLich();
            Loc();CauHinhDuLieu();
        }
        run.Click+=async (_,_)=>await Tao();
        stop.Click+=(_,_)=>job?.Cancel();
        save.Click+=async (_,_)=>await Ghi();
        close.Click+=(_,_)=>Close();
        FormClosing+=(_,e)=>{if(job!=null){job.Cancel();e.Cancel=true;}};
    }
    void Number(NumericUpDown v,string label,int min,int high,int val)
    {
        v.Minimum=min;v.Maximum=high;v.Value=val;
    }
    void Hien(List<Dong> ds)
    {
        Result=ds;
        grid.DataSource=ds.Select(r=>new{Lớp=r.Lop,Môn=r.Mon,Giáo_viên=r.GV,Vai_trò=r.Vai,Tiết=r.Tiet,Khóa=r.Khoa}).ToList();
        var list=muc.Select(z=>new{Giáo_viên=z.Key,Định_mức=z.Value,Đã_giao=tai.GetValueOrDefault(z.Key),Thêm=ds.Where(x=>x.GV==z.Key).Sum(x=>x.Tiet)}).ToList();
        summary.DataSource=list.Select(x=>new{x.Giáo_viên,x.Định_mức,x.Đã_giao,x.Thêm,Tổng=x.Đã_giao+x.Thêm,Còn=x.Định_mức-x.Thêm-x.Đã_giao}).ToList();
        var loi=ds.Where(x=>x.GV=="").Select(x=>x.Lop+" • Chưa đủ giáo viên phù hợp hoặc vượt giới hạn tiết.").ToList();
        if(tro.Checked&&ds!=input)
            foreach(var r in ds.Where(z=>z.Vai=="Giảng chính"&&z.GV!=""&&!ds.Any(y=>y.Lop==z.Lop&&y.Vai=="Trợ giảng")))
                if(data.Tables[0].AsEnumerable().Any(n=>n["MaLHP"].ToString()==r.Lop&&Convert.ToInt32(n["SoTietTH"])>0))
                    loi.Add(r.Lop+" • Chưa có trợ giảng phù hợp.");
        loi.AddRange(list.Where(x=>x.Đã_giao+x.Thêm>x.Định_mức).Select(x=>x.Giáo_viên+" • Vượt định mức."));
        warnings.DataSource=loi.Select(x=>new{Kiểm_tra=x}).ToList();
        info.Text=$"{ds.Select(x=>x.Lop).Distinct().Count()} lớp    •    {ds.Count(x=>x.GV=="")} dòng chưa giao    •    {loi.Count} cảnh báo    •    Kiểm tra năng lực suy ra từ lịch sử trước khi nộp.";
        save.Enabled=ds!=input&&ds.Any(z=>z.GV!="");
    }
    IEnumerable<DataRow> Rows()=>data.Tables[0].AsEnumerable().Where(r=>r["MaHK"].ToString()==hk.Text);
    string Key=>new[]{"","MaKhoa","MaBM","Phieu","MaLHP"}[scope.SelectedIndex];
    void Loc()
    {


        Number(tiet,"Tiết/buổi",2,4,3);Number(max,"Tiết/lớp/ngày",2,12,8);Number(maxGV,"Tiết/GV/ngày",2,12,8);Number(cach,"Cách ngày",1,14,1);
        t7.Text="Thứ Bảy";cn.Text="Chủ nhật";t7.AutoSize=cn.AutoSize=true;
        scope.Items.AddRange(["Toàn học kỳ","Khoa","Bộ môn","Phiếu","Lớp học phần"]);scope.SelectedIndex=0;
        void Reload()
        {
            value.Items.Clear();value.Enabled=Key!="";
            if(value.Enabled)value.Items.AddRange(Rows().Select(x=>x[Key].ToString()!).Distinct().Order().ToArray());
            if(value.Items.Count>0)value.SelectedIndex=0;
            ResetLich();
        }
        scope.SelectedIndexChanged+=(_,_)=>Reload();
        hk.SelectedIndexChanged+=(_,_)=>{
            var row=Rows().First();dau.Value=(DateTime)row["NgayBatDau"];cuoi.Value=(DateTime)row["NgayKetThuc"];Reload();
        };
        hk.Items.AddRange(data.Tables[0].AsEnumerable().Select(r=>r["MaHK"].ToString()!).Distinct().ToArray());
        if(hk.Items.Count>0)hk.SelectedIndex=Math.Max(0,hk.Items.IndexOf("HK2_2627"));else run.Enabled=false;
        value.SelectedIndexChanged+=(_,_)=>ResetLich();
        foreach(var v in new[]{dau,cuoi})v.ValueChanged+=(_,_)=>ResetLich();
        foreach(var v in new[]{tiet,max,maxGV,cach})v.ValueChanged+=(_,_)=>ResetLich();
        foreach(var v in new[]{t7,cn})v.CheckedChanged+=(_,_)=>ResetLich();
    }
    List<DataRow> Chon()=>Rows().Where(r=>Key==""||r[Key].ToString()==value.Text).ToList();
    void ResetLich()
    {
        lich=[];save.Enabled=false;grid.DataSource=week.DataSource=warnings.DataSource=null;
        summary.DataSource=Chon().Select(r=>new{Lớp=r["MaLHP"],Môn=r["TenMH"],GV=r["MaGV"],Vai_trò=r["VaiTro"],Còn_lại=r["ConLai"]}).ToList();
        info.Text="Giữ nguyên lịch đã có và lịch thi. Chọn phạm vi để xếp bổ sung các tiết giảng chính còn thiếu.";
    }
    internal async Task Tao()
    {
        if(job!=null)return;
        job=new();var ct=job.Token;
        filters.Enabled=settings.Enabled=save.Enabled=undo.Enabled=run.Enabled=false;stop.Enabled=true;
        pages.SelectedIndex=0;
        try
        {
            info.Text="Đang tính phương án…";
            if(pc)
            {
                int v=(int)vuot.Value;bool tg=tro.Checked;
                Hien(await Task.Run(()=>ChiaTiet.Tao(input,data.Tables[0],muc,tai,v,tg,ct)));
            }
            else
            {
                if(dau.Value>cuoi.Value)throw new ArgumentException("Khoảng ngày không hợp lệ.");
                var conf=new CauHinh(dau.Value,cuoi.Value,(int)tiet.Value,(int)max.Value,(int)cach.Value,t7.Checked,cn.Checked,(int)maxGV.Value);
                var engine=new XepLich(data,conf,ct);var rows=Chon();
                var progress=new Progress<string>(s=>{if(job!=null&&!IsDisposed)info.Text=s;});
                lich=await Task.Run(()=>engine.Tao(rows,progress));
                ct.ThrowIfCancellationRequested();
                Preview(engine.Bao,rows);
            }
        }
        catch(OperationCanceledException){info.Text="Đã dừng. Không ghi dữ liệu.";}
        catch(Exception e){info.Text=e.Message;}
        finally{job.Dispose();job=null;run.Enabled=filters.Enabled=settings.Enabled=undo.Enabled=true;stop.Enabled=false;}
    }
    void Preview(List<string> loi,List<DataRow> rows)
    {
        grid.DataSource=lich.Select(b=>new{Ngày=b.Ngay.ToString("dd/MM/yyyy"),Tiết=$"{b.Tu}–{b.Den}",Lớp=b.Lop,Phòng=b.Phong,GV=b.GV,Trợ_giảng=b.HoTro,Loại=b.TH?"TH":"LT",Môn=b.Mon,Nhóm=b.Nhom}).ToList();
        warnings.DataSource=loi.Select(x=>new{Kiểm_tra=x}).ToList();
        summary.DataSource=rows.Select(r=>new{Lớp=r["MaLHP"],GV=r["MaGV"],Thiếu=r["ConLai"],Xếp_thêm=lich.Where(b=>b.Pc==(int)r["MaPC"]||b.Tro==(int)r["MaPC"]).Sum(b=>b.Den-b.Tu+1)}).ToList();
        var dt=XepLich.KhungTuan();
        foreach(var w in lich.GroupBy(b=>b.Ngay.AddDays(-((int)b.Ngay.DayOfWeek+6)%7)))
        for(int t=1;t<=12;t++)
        {
            var r=dt.NewRow();r[0]=w.Key.ToString("dd/MM/yyyy");r[1]=t;
            foreach(var b in w.Where(b=>b.Tu<=t&&b.Den>=t))r[2+(b.Ngay-w.Key).Days]+=$"{b.Lop} • {b.Phong}\n";
            dt.Rows.Add(r);
        }
        week.DataSource=dt;week.DefaultCellStyle.WrapMode=DataGridViewTriState.True;week.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells;
        save.Enabled=lich.Count>0;
        info.Text=$"{lich.Count} buổi dự kiến   •   {lich.Sum(b=>b.Den-b.Tu+1)} tiết   •   {loi.Count} cảnh báo   •   Chưa ghi dữ liệu";
    }
    async Task Ghi()
    {
        if(pc){DialogResult=DialogResult.OK;return;}
        if(MessageBox.Show(this,$"Lưu {lich.Count} buổi dự kiến? Các tiết còn thiếu sẽ được xếp sau.","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        Enabled=false;
        try{await ToiUuDAL.Ghi(phien,JsonSerializer.Serialize(lich));DialogResult=DialogResult.OK;}
        catch(Exception ex){MessageBox.Show(this,ex.Message,"Chưa lưu lịch");}
        finally{Enabled=true;}
    }
    void CauHinhDuLieu()
    {
        a.Minimum=b.Minimum=1;b.Maximum=12;b.Value=3;x.Checked=y.Checked=true;
        loai.Items.AddRange(["Ngày nghỉ học kỳ","Giáo viên bận","Loại phòng theo môn","Năng lực giáo viên"]);
        gv.Items.AddRange(data.Tables[6].AsEnumerable().Select(r=>r[0]+" • "+r[1]).ToArray());
        mh.Items.AddRange(data.Tables[7].AsEnumerable().Select(r=>r[0]+" • "+r[1]).ToArray());
        phong.Items.AddRange(data.Tables[1].AsEnumerable().Select(r=>r["LoaiPhong"].ToString()!).Where(z=>z!="").Distinct().ToArray());
        loai.SelectedIndexChanged+=(_,_)=>{
            int k=loai.SelectedIndex;
            rules.DataSource=data.Tables[new[]{3,4,5,8}[k]];
            gv.Visible=k==1||k==3;mh.Visible=k>=2;ngay.Visible=k<2;phong.Visible=k==2;
            a.Visible=lbl.Visible=k==1||k==3;a.Maximum=k==3?5:12;b.Visible=k==1;
            lbl.Text=k==1?"Từ / đến tiết":"Mức 1–5";x.Visible=k>=2;y.Visible=k==3;
            x.Text=k==3?"Giảng chính":"Thực hành";
        };
        loai.SelectedIndex=0;
        async Task Change(bool remove)
        {
            int k=loai.SelectedIndex;
            if((gv.Visible&&gv.SelectedIndex<0)||(mh.Visible&&mh.SelectedIndex<0)||(k==2&&!remove&&phong.SelectedIndex<0)) {MessageBox.Show(this,"Chọn đủ thông tin trước khi ghi.");return;}
            if(MessageBox.Show(this,$"{(remove?"Xóa":"Cập nhật")} {loai.Text} • {hk.Text}? Lịch hiện có sẽ được giữ nguyên.","Xác nhận",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
            Enabled=false;
            try
            {
                await ToiUuDAL.Ghi(phien,JsonSerializer.Serialize(new{k,hk=hk.Text,g=gv.Text.Split(' ')[0],m=mh.Text.Split(' ')[0],d=ngay.Value.Date,a=(int)a.Value,b=(int)b.Value,x=x.Checked,y=y.Checked,s=phong.Text,del=remove}),true);
                data=await ToiUuDAL.Doc(phien);
                rules.DataSource=data.Tables[new[]{3,4,5,8}[k]];ResetLich();
            }
            catch(Exception e){MessageBox.Show(this,e.Message);}
            finally{Enabled=true;}
        }
        update.Click+=async (_,_)=>await Change(false);
        del.Click+=async (_,_)=>await Change(true);
    }
}
