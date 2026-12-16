using System.Data;
using System.Text.Json;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.Optimization;
using Microsoft.Data.SqlClient;
internal static class Integration
{
    internal static void Run()
    {
        Environment.SetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING",@"Server=.\SQLEXPRESS;Database=PhanCongGiangDay_Final_Test;Integrated Security=True;TrustServerCertificate=True");
        using var c=DuLieu.TaoKetNoi();
        c.Open();
        if(c.Database!="PhanCongGiangDay_Final_Test")throw new Exception();
        using var tx=c.BeginTransaction();
        SqlCommand Cmd(string sql)=>new(sql,c,tx);
        DataSet Read(string query)
        {
            using var cmd=Cmd(query);using var da=new SqlDataAdapter(cmd);var data=new DataSet();da.Fill(data);return data;
        }
        int Count(string table)=>Convert.ToInt32(Cmd("select count(*) from "+table).ExecuteScalar());
        void Call(string query,string json)
        {
            using var cmd=Cmd(query);cmd.Parameters.Add("@json",SqlDbType.NVarChar,-1).Value=json;cmd.ExecuteNonQuery();
        }
        void Check(bool test,string name){if(!test)throw new Exception(name);Console.WriteLine("PASS "+name);}
        var before=Count("PHANCONGGIANGDAY");
        var nl=Read("exec dbo.sp_AutoDoc 'ND008',7").Tables[0];
        var list=Read("select c.MaLHP,h.TenMH,h.TongSoTiet from CHITIET_PHIEUPHANCONG c join vB_Lop h on h.MaLHP=c.MaLHP where c.MaPhieu=7").Tables[0].AsEnumerable().Select(r=>new Dong((string)r[0],(string)r[1],(int)r[2],"","Giảng chính",(int)r[2])).ToList();
        var dm=Read("select MaGV,DinhMucTiet from GIAOVIEN where MaBM='BMATTT' and TrangThai=N'Đang giảng dạy'").Tables[0].AsEnumerable().ToDictionary(r=>(string)r[0],r=>(int)r[1]);
        var init=ChiaTiet.Tao(list,nl,dm,[],0,false,default);
        Check(init.Any(x=>x.GV==""),"Incomplete proposal stays visible");
        foreach(var group in init.Where(x=>x.GV=="")){
            var mon=Cmd($"select MaMH from LOPHOCPHAN where MaLHP='{group.Lop}'").ExecuteScalar();
            foreach(var gv in dm.Keys)Call("exec sp_AutoCauHinh 'ND001',@json",JsonSerializer.Serialize(new{k=3,m=mon,g=gv,a=3,x=true,y=true,del=false}));
        }
        nl=Read("exec dbo.sp_AutoDoc 'ND008',7").Tables[0];
        var next=ChiaTiet.Tao(list,nl,dm,[],0,true,default);
        Check(next.All(x=>x.GV!="")&&next.Any(z=>z.Vai=="Trợ giảng"),"Main and assistant assignments");
        var json=JsonSerializer.Serialize(next.Select(x=>new{g=x.GV,l=x.Lop,v=x.Vai,s=x.Tiet}));
        void Step(string user,string action)=>Call($"declare @v varchar(18)=(select convert(varchar(18),convert(binary(8),PhienBan),1) from PHIEUPHANCONG where MaPhieu=7);exec sp_B_Ghi '{user}','{action}',7,@v,@Json=@json",json);
        Step("ND008","Nop");Step("ND011","Duyet");
        Check(Count("PHANCONGGIANGDAY")==before,"Approval does not deploy");
        Step("ND001","TrienKhai");
        Check(Count("PHANCONGGIANGDAY")==before+next.Count,"Admin deployment matches approved rows");
        var data=Read("exec dbo.sp_AutoDoc 'ND001'");
        var solver=new XepLich(data,new(new(2026,8,10),new(2027,1,20)),default);
        var hours=solver.Tao(data.Tables[0].AsEnumerable().Where(r=>(int)r["Phieu"]==7).ToList());
        Check(hours.Count>0&&hours.Any(b=>b.Tro>0),"Scheduled shared teaching");
        var baseCount=Count("LICHGIANGDAY");
        Call("exec dbo.sp_LuuLichHangLoat 'ND001',@json",JsonSerializer.Serialize(hours));
        Check(Count("LICHGIANGDAY")==baseCount+hours.Count,"Saved exactly one session per room and time");
        Check(Count("LICHGIANGDAY_GIAOVIEN")==hours.Count(b=>b.Tro>0),"Additional teachers tracked separately");
        var b=hours.First(x=>x.Tro>0);
        var date=b.Ngay.AddDays(-((int)b.Ngay.DayOfWeek+6)%7);
        var calendar=Read($"exec dbo.sp_ThoiKhoaBieu_LayTuan 'ND001','{date:yyyyMMdd}',@LocGV='{b.HoTro}'");
        Check(calendar.Tables[0].Rows.Count>0,"Assistant visible in weekly schedule");
        Console.WriteLine($"{next.Count} assignments / {hours.Count} sessions / {solver.Bao.Count} warnings");
        tx.Rollback();
    }
}
