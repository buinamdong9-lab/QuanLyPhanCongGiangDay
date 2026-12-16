using System.Data;
using Google.OrTools.Sat;
namespace QuanLyPhanCongGiangDay.Optimization;

internal record Buoi(int Pc,string Lop,string Mon,string GV,DateTime Ngay,int Tu,int Den,string Phong,bool TH,int Tro,string HoTro,string Nhom);
internal record CauHinh(DateTime Dau,DateTime Cuoi,int Tiet=3,int ToiDa=8,int Cach=1,bool T7=false,bool CN=false,int GioiHanGV=8);
internal sealed class XepLich
{
    readonly Dictionary<(string,DateTime),int> ban=[];
    readonly Dictionary<(string,DateTime),int> tai=[];
    internal static DataTable KhungTuan(){var dt=new DataTable();foreach(var h in new[]{"Đầu tuần","Tiết","Hai","Ba","Tư","Năm","Sáu","Bảy","CN"})dt.Columns.AddRange([new DataColumn(h)]);return dt;}
    readonly DataSet ds;
    readonly CauHinh c;
    readonly CancellationToken ct;
    readonly List<Buoi> kq=[];
    readonly HashSet<(string,DateTime)> nghi=[];
    readonly Dictionary<(string,bool),string> yeuCau=[];
    internal List<string> Bao {get;}=[];
    static int So(DataRow r,string k)=>Convert.ToInt32(r[k]);
    static string Ten(DataRow r,string k)=>r[k].ToString()!;
    static int Mask(int tu,int den)=>((1<<(den-tu+1))-1)<<(tu-1);
    static string[] TaiNguyen(string lop,string gv,string nhom,string tro)=>
        new[]{"L"+lop,"G"+gv}.Concat(nhom.Split(',',StringSplitOptions.RemoveEmptyEntries).Select(x=>"N"+x))
        .Concat(tro==""?[]:new[]{"G"+tro}).ToArray();
    void DanhDau(string[] keys,DateTime d,int a,int b,bool tinh=true)
    {
        foreach(var key in keys)
        {
            ban[(key,d)]=ban.GetValueOrDefault((key,d))|Mask(a,b);
            if(tinh)tai[(key,d)]=System.Numerics.BitOperations.PopCount((uint)ban[(key,d)]);
        }
    }
    internal XepLich(DataSet data,CauHinh config,CancellationToken token)
    {
        ds=data;c=config;ct=token;
        foreach(DataRow r in ds.Tables[2].Rows)
            DanhDau([..TaiNguyen(Ten(r,"MaLHP"),Ten(r,"MaGV"),Ten(r,"Lop"),""),"P"+r["MaPhong"]],(DateTime)r[0],So(r,"TietBatDau"),So(r,"TietKetThuc"));
        foreach(DataRow r in ds.Tables[3].Rows)nghi.Add((r[0].ToString()!,(DateTime)r[1]));
        foreach(DataRow r in ds.Tables[4].Rows)DanhDau(["G"+r[0]],(DateTime)r[1],So(r,"Tu"),So(r,"Den"),false);
        foreach(DataRow r in ds.Tables[5].Rows)yeuCau[(Ten(r,"MaMH"),(bool)r[1])]=Ten(r,"LoaiPhong");
    }
    internal List<Buoi> Tao(List<DataRow> rows,IProgress<string>? progress=null)
    {
        var groups=rows.GroupBy(r=>Ten(r,"MaLHP")).OrderByDescending(x=>So(x.First(),"SiSo")).ToList();
        int n=0;
        foreach(var lop in groups)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Report($"Đang xếp {++n}/{groups.Count}   •   {lop.Key}   •   {kq.Count} buổi");
            var tro=lop.Where(r=>Ten(r,"VaiTro")=="Trợ giảng"&&So(r,"ConLai")>0).ToDictionary(r=>r,r=>So(r,"ConLai"));
            int th=Math.Max(0,So(lop.First(),"SoTietTH")-lop.Where(r=>Ten(r,"VaiTro")=="Giảng chính").Sum(r=>So(r,"DaTH")));
            foreach(var p in lop.Where(r=>Ten(r,"VaiTro")=="Giảng chính"&&So(r,"ConLai")>0))
            {
                int con=So(p,"ConLai");
                int soTH=Math.Min(con,th);
                int soLT=con-soTH;
                var jobs=new List<(int len,bool th,DataRow? tg)>();
                while(soLT+soTH>0)
                {
                    bool lab=soLT==0;
                    int left=lab?soTH:soLT;
                    int len=Math.Min(c.Tiet,left);
                    if(left-len==1&&len>2)len--;
                    var tg=lab?tro.Keys.FirstOrDefault(x=>tro[x]>0):null;
                    if(tg!=null){len=Math.Min(len,tro[tg]);tro[tg]-=len;}
                    jobs.Add((len,lab,tg));
                    if(lab)soTH-=len;else soLT-=len;
                }
                GiaiLop(p,jobs);
                th-=Math.Min(th,con);
            }
            foreach(var r in tro.Keys)
            {
                int thieu=So(r,"ConLai")-kq.Where(x=>x.Tro==So(r,"MaPC")).Sum(x=>x.Den-x.Tu+1);
                if(thieu>0)Bao.Add($"{lop.Key} • Trợ giảng {r["MaGV"]} còn {thieu} tiết cần bố trí phối hợp.");
            }
        }
        return kq.OrderBy(x=>x.Ngay).ThenBy(x=>x.Tu).ToList();
    }
    void GiaiLop(DataRow p,List<(int len,bool th,DataRow? tg)> jobs)
    {
        var m=new CpModel();
        var list=new List<(BoolVar v,Buoi buoi,int cost)>();
        string lop=Ten(p,"MaLHP");
        var ngay=new List<DateTime>();
        for(DateTime d=c.Dau.Date;d<=c.Cuoi.Date;d=d.AddDays(1))
            if(d>=(DateTime)p["NgayBatDau"]&&d<=(DateTime)p["NgayKetThuc"]&&
               (c.T7||d.DayOfWeek!=DayOfWeek.Saturday)&&(c.CN||d.DayOfWeek!=DayOfWeek.Sunday)&&
               !nghi.Contains((Ten(p,"MaHK"),d))&&!Enumerable.Range(1-c.Cach,2*c.Cach-1).Any(i=>ban.ContainsKey(("L"+lop,d.AddDays(i)))))ngay.Add(d);
        int idx=0;
        foreach(var j in jobs)
        {
            ct.ThrowIfCancellationRequested();
            int target=idx++*ngay.Count/jobs.Count;
            var opts=new List<BoolVar>();
            foreach(int i in Enumerable.Range(0,ngay.Count).OrderBy(i=>Math.Abs(i-target)))
            {
                var buoi=Tim(p,j,ngay[i]);
                if(buoi==null)continue;
                var v=m.NewBoolVar("slot");
                opts.Add(v);
                list.Add((v,buoi,Math.Abs(i-target)*10+buoi.Tu));
                if(opts.Count>=8)break;
            }
            if(opts.Count>0)m.Add(LinearExpr.Sum(opts)<=1);
        }
        foreach(var d in list.Select(z=>z.buoi.Ngay).Distinct())
            m.Add(LinearExpr.Sum(list.Where(z=>z.buoi.Ngay>=d&&z.buoi.Ngay<d.AddDays(c.Cach)).Select(z=>z.v))<=1);
        m.Maximize(LinearExpr.Sum(list.Select(z=>((z.buoi.Den-z.buoi.Tu+1)*100000-z.cost)*z.v)));
        var s=new CpSolver();
        int con=So(p,"ConLai");
        if(list.Count>0&&ChiaTiet.Giai(m,s,ct,1))
        foreach(var b in list.Where(z=>s.BooleanValue(z.v)).Select(z=>z.buoi))
        {
            kq.Add(b);con-=b.Den-b.Tu+1;
            DanhDau([..TaiNguyen(b.Lop,b.GV,b.Nhom,b.HoTro),"P"+b.Phong],b.Ngay,b.Tu,b.Den);
        }
        if(con>0)Bao.Add($"{lop} • {p["MaGV"]} còn {con} tiết. Kiểm tra khoảng ngày, phòng, lịch bận và giới hạn tiết.");
    }
    Buoi? Tim(DataRow p,(int len,bool th,DataRow? tg) j,DateTime d)
    {
        string lop=Ten(p,"MaLHP"),gv=Ten(p,"MaGV"),nhom=Ten(p,"Lop"),tro=j.tg?["MaGV"].ToString()??"";
        string[] keys=TaiNguyen(lop,gv,nhom,tro);
        if(keys.Any(k=>tai.GetValueOrDefault((k,d))+j.len>(k[0]=='G'?c.GioiHanGV:c.ToiDa)))return null;
        var yc=yeuCau.GetValueOrDefault((Ten(p,"MaMH"),j.th));
        var phong=ds.Tables[1].AsEnumerable().Where(r=>So(r,"SucChua")>=So(p,"SiSo")&&
            (yc!=null?Ten(r,"LoaiPhong")==yc:j.th?Ten(r,"LoaiPhong").Contains("hành",StringComparison.OrdinalIgnoreCase)||Ten(r,"LoaiPhong").Contains("nghiệm")||Ten(r,"LoaiPhong")=="Thực tập":
            Ten(r,"LoaiPhong").Contains("thuyết")||Ten(r,"LoaiPhong").Contains("Giảng đường")));
        for(int a=1;a<=13-j.len;a++)
        {
            int z=a+j.len-1,mask=Mask(a,z);
            if((a<=6&&z>6)||keys.Any(k=>(ban.GetValueOrDefault((k,d))&mask)!=0))continue;
            var room=phong.FirstOrDefault(r=>(ban.GetValueOrDefault(("P"+r[0],d))&mask)==0);
            if(room!=null)return new(So(p,"MaPC"),lop,Ten(p,"TenMH"),gv,d,a,z,room[0].ToString()!,j.th,j.tg==null?0:So(j.tg,"MaPC"),tro,nhom);
        }
        return null;
    }
}
