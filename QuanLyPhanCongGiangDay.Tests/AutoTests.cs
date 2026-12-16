using System.Data;
using System.Text.Json;
using Xunit;
using QuanLyPhanCongGiangDay.Optimization;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.GUI;
using QuanLyPhanCongGiangDay.DTO;
namespace QuanLyPhanCongGiangDay.Tests;

[Collection("PerformanceSerial")]
public class AutoTests
{

    static readonly Phien admin=new("ND001","admin","Admin");
    static readonly Phien bm=new("ND008","tbm_attt","Chủ nhiệm bộ môn");
    static readonly DateTime start=new(2026,8,10);
    public static IEnumerable<object[]> CasesPC=>Enumerable.Range(1,25).Select(i=>new object[]{i});
    public static IEnumerable<object[]> CasesLL=>Enumerable.Range(1,35).Select(i=>new object[]{i});

    [Theory,MemberData(nameof(CasesPC))]
    public void Chia(int i)
    {
        var rows=new List<Dong>{new("L","M",30,"","Giảng chính",30)};
        var nl=new DataTable();
        foreach(var n in new[]{"MaLHP","MaGV","MucDoPhuHop","CoTheGiangChinh","CoTheTroGiang","SoTietTH"})
            nl.Columns.Add(n,typeof(object));
        if(i!=1)nl.Rows.Add("L","A",5,i!=2,true,10);
        if(i>=6)nl.Rows.Add("L","B",4,true,i!=9,10);
        var dm=new Dictionary<string,int>{{"A",i==3?0:30},{"B",30}};
        var tai=new Dictionary<string,int>{{"A",i==4?30:i==5?3:i>=10?i:0}};
        if(i==7)rows.Add(new("L","M",30,"A","Giảng chính",10,true));
        if(i==8)Assert.Throws<OperationCanceledException>(()=>ChiaTiet.Tao(rows,nl,dm,tai,0,false,new(true)));
        var k=ChiaTiet.Tao(rows,nl,dm,tai,i==5?10:0,i==6||i==9,default);
        Assert.Equal(30,k.Where(x=>x.Vai=="Giảng chính").Sum(x=>x.Tiet));
        Assert.Equal(i<5,k.Any(x=>x.GV==""));
        if(i==6)Assert.Equal(2,k.Select(x=>x.GV).Distinct().Count());
        if(i==7)Assert.Contains(k,x=>x.Khoa&&x.GV=="A"&&x.Tiet==10);
        if(i>=10)Assert.Equal("B",Assert.Single(k).GV);
    }
    [Theory,MemberData(nameof(CasesLL))]
    public async Task Xep(int i)
    {
        var ds=await ToiUuDAL.Doc(admin);
        var r=ds.Tables[0].AsEnumerable().First(x=>x["MaLHP"].ToString()=="50AC"&&x["VaiTro"].ToString()=="Giảng chính");
        ds.Tables[2].Clear();
        int so=i<=12?3:i;
        r["ConLai"]=so;r["DaXep"]=0;r["SoTietTH"]=0;r["SiSo"]=10;r["Lop"]="N1,N2";
        if(i==1)ds.Tables[1].Clear();
        if(i==2)ds.Tables[3].Rows.Add(r["MaHK"],start,"Nghỉ");
        if(i==3)ds.Tables[4].Rows.Add(r["MaGV"],start,1,12);
        if(i==4)r["SiSo"]=9999;
        if(i==5)ds.Tables[5].Rows.Add(r["MaMH"],false,"Không tồn tại");
        if(i==6)ds.Tables[2].Rows.Add(start,1,12,"P",r["MaGV"],"X","N3");
        if(i==7)ds.Tables[2].Rows.Add(start,1,12,"P","G","X","N2");
        if(i==8)ds.Tables[2].Rows.Add(start,1,12,"P","G",r["MaLHP"],"X");
        if(i==9)foreach(DataRow room in ds.Tables[1].Rows)ds.Tables[2].Rows.Add(start,1,12,room[0],"X","X","X");
        var conf=new CauHinh(start,i==10?start.AddDays(-1):i<=12?start:start.AddDays(84),i<=12?3:2+i%3,i==11?2:8,1,false,false,i==12?2:8);
        var engine=new XepLich(ds,conf,default);
        var list=engine.Tao([r]);
        Assert.Equal(i<=12?0:so,list.Sum(x=>x.Den-x.Tu+1));
        Assert.Equal(list.Count,list.Select(x=>x.Ngay).Distinct().Count());
        Assert.All(list,x=>Assert.True(x.Ngay.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)&&x.Tu>=1&&x.Den<=12));
        Assert.Equal(i<=12,engine.Bao.Count>0);
    }
    [Fact]
    public async Task LuuLichVaHoanTac()
    {
        var d=await ToiUuDAL.Doc(admin);
        var solver=new XepLich(d,new(start,start.AddDays(119)),default);
        var rows=d.Tables[0].AsEnumerable().Where(r=>r["MaLHP"].ToString()!.StartsWith("50AC")).ToList();
        var lich=solver.Tao(rows);
        Assert.NotEmpty(lich);
        Assert.Throws<OperationCanceledException>(()=>new XepLich(d,new(start,start),new(true)).Tao(rows));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>ToiUuDAL.Ghi(bm,"[]"));
        using var c=DuLieu.TaoKetNoi();
        Assert.EndsWith("_Test",c.Database);await c.OpenAsync();
        using var tx=c.BeginTransaction();
        using var cmd=DuLieu.TaoLenh(c,"sp_LuuLichHangLoat",admin);cmd.Transaction=tx;
        cmd.ThemChuoi("@Json",SqlDbType.NVarChar,-1,JsonSerializer.Serialize(lich));
        await cmd.ExecuteNonQueryAsync();
        await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(()=>cmd.ExecuteNonQueryAsync());
        Assert.Equal(d.Tables[2].Rows.Count,(await ToiUuDAL.Doc(admin)).Tables[2].Rows.Count);
    }
    [Fact]
    public async Task XemTruocHaiCheDo()
    {
        var ds=await ToiUuDAL.Doc(admin);var ng=await ToiUuDAL.Doc(bm,7);
        var rows=ng.Tables[0].AsEnumerable().GroupBy(x=>x["MaLHP"].ToString()!).Select(x=>new Dong(x.Key,x.First()["MaMH"].ToString()!,45,"","Giảng chính",45)).ToList();
        var muc=ng.Tables[0].AsEnumerable().Select(x=>x["MaGV"].ToString()!).Distinct().ToDictionary(x=>x,x=>270);
        GuiTestPaths.RunOnStaThread(()=>{
            SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
            using var f=new FrmToiUu(admin,ds);
            using var v=new FrmToiUu(bm,ng,7,rows,muc,[]);
            foreach(var w in new[]{f,v})
            {
                w.StartPosition=FormStartPosition.Manual;w.Location=new Point(-4000,0);w.BindingContext=new BindingContext();w.PerformLayout();Application.DoEvents();
                var task=w.Tao();var time=System.Diagnostics.Stopwatch.StartNew();while(!task.IsCompleted&&time.Elapsed.TotalSeconds<20){Application.DoEvents();Thread.Sleep(10);}
                Assert.True(task.IsCompleted);task.GetAwaiter().GetResult();Application.DoEvents();
                var tab=w.Controls.OfType<TabControl>().Single();
                Assert.NotNull(tab.TabPages[0].Controls.OfType<DataGridView>().First().DataSource);
                Assert.True(w.Controls.OfType<FlowLayoutPanel>().Single(p=>p.Name=="actions").Controls.OfType<Button>().Single(z=>z.Name=="save").Enabled);
            }
        });
    }
}
