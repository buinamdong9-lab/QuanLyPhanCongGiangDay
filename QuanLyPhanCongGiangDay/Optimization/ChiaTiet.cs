using Google.OrTools.Sat;
using System.Data;
namespace QuanLyPhanCongGiangDay.Optimization;

internal record Dong(string Lop,string Mon,int Tong,string GV,string Vai,int Tiet,bool Khoa=false);
internal static class ChiaTiet
{
    internal static bool Giai(CpModel m,CpSolver s,CancellationToken ct,double seconds=6)
    {
        ct.ThrowIfCancellationRequested();
        s.StringParameters=$"num_search_workers: 1 max_time_in_seconds: {seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        using var reg=ct.Register(s.StopSearch);
        var status=s.Solve(m);
        ct.ThrowIfCancellationRequested();
        return status is CpSolverStatus.Optimal or CpSolverStatus.Feasible;
    }

    internal static List<Dong> Tao(List<Dong> ds, DataTable nangLuc,Dictionary<string,int> muc,
        Dictionary<string,int> tai,int vuot,bool tro,CancellationToken ct)
    {
        var m=new CpModel();
        var cost=new List<LinearExpr>();
        var kq=ds.Where(x=>x.Khoa&&x.GV!="").ToList();
        var chon=new List<(Dong d,BoolVar v,int diem)>();
        var duKien=muc.Keys.ToDictionary(g=>g,g=>tai.GetValueOrDefault(g)+kq.Where(x=>x.GV==g).Sum(x=>x.Tiet));
        foreach(var lop in ds.GroupBy(x=>x.Lop).OrderBy(x=>nangLuc.AsEnumerable().Count(r=>r["MaLHP"].ToString()==x.Key)))
        {
            var mau=lop.First();
            var ungVien=nangLuc.AsEnumerable().Where(r=>r["MaLHP"].ToString()==lop.Key).ToList();
            foreach(var vai in new[]{"Giảng chính","Trợ giảng"})
            {
                var da=kq.Where(x=>x.Lop==lop.Key&&x.Vai==vai).Sum(x=>x.Tiet);
                int tong=vai=="Giảng chính"?mau.Tong:tro&&ungVien.Count>0?Convert.ToInt32(ungVien[0]["SoTietTH"]):0;
                if(tong<=da) continue;
                var vars=new List<(BoolVar v,string gv,int score)>();
                foreach(var r in ungVien)
                {
                    var gv=r["MaGV"].ToString()!;
                    if(!muc.ContainsKey(gv)||!(bool)r[vai=="Giảng chính"?"CoTheGiangChinh":"CoTheTroGiang"]||kq.Any(x=>x.Lop==lop.Key&&x.GV==gv))continue;
                    var v=m.NewBoolVar($"{lop.Key}_{gv}_{vai}");
                    var diem=Convert.ToInt32(r["MucDoPhuHop"]);
                    vars.Add((v,gv,diem));
                    chon.Add((mau with {GV=gv,Vai=vai,Tiet=tong-da,Khoa=false},v,diem));
                    cost.Add((5-diem)*35*v);
                }
                var thieu=m.NewBoolVar("missing");
                m.Add(LinearExpr.Sum(vars.Select(z=>z.v))+thieu==1);
                cost.Add((vai=="Giảng chính"?10000000:10000)*thieu);
                if(vai=="Giảng chính")chon.Add((mau with {GV="",Vai=vai,Tiet=tong-da,Khoa=false},thieu,0));
                if(vars.Count>0)
                {
                    var best=vars.OrderBy(z=>duKien[z.gv]-muc[z.gv]-z.score*10).First();
                    m.AddHint(best.v,1);
                    duKien[best.gv]+=tong-da;
                }
            }
            foreach(var gv in chon.Where(z=>z.d.Lop==lop.Key&&z.d.GV!="").GroupBy(z=>z.d.GV))
                m.Add(LinearExpr.Sum(gv.Select(z=>z.v))<=1);
        }
        foreach(var (gv,dm) in muc)
        {
            int truoc=tai.GetValueOrDefault(gv)+kq.Where(x=>x.GV==gv).Sum(x=>x.Tiet);
            var tong=LinearExpr.Sum(chon.Where(z=>z.d.GV==gv).Select(z=>z.d.Tiet*z.v))+truoc;
            m.Add(tong<=Math.Max(truoc,dm*(100+vuot)/100));
            var lech=m.NewIntVar(0,100000,"lech");
            m.AddAbsEquality(lech,tong-dm);
            var over=m.NewIntVar(0,100000,"over");
            m.Add(over>=tong-dm);
            cost.Add(3*lech+15*over);
        }
        m.Minimize(LinearExpr.Sum(cost));
        var s=new CpSolver();
        if(!Giai(m,s,ct))throw new InvalidOperationException("Chưa tìm được phương án trong thời gian cho phép.");
        kq.AddRange(chon.Where(z=>s.BooleanValue(z.v)).Select(z=>z.d));
        return kq.OrderBy(z=>z.Lop).ThenBy(z=>z.Vai).ToList();
    }
}
