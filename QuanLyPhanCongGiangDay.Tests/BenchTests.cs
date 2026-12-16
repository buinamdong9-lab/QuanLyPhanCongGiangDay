using System.Data;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.Optimization;
using Xunit;
namespace QuanLyPhanCongGiangDay.Tests;
[Collection("PerformanceSerial")]
public class BenchTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(50)]
    [InlineData(170)]
    [InlineData(300)]
    public async Task KiemTraLichMoPhong(int n)
    {
        var d=await ToiUuDAL.Doc(new Phien("ND001","admin","Admin"));
        var template=d.Tables[0].AsEnumerable().First(r=>r["VaiTro"].ToString()=="Giảng chính");
        var rows=new List<DataRow>();d.Tables[2].Clear();
        for(int i=0;i<n;i++)
        {
            var r=template.Table.NewRow();r.ItemArray=template.ItemArray;
            r["MaLHP"]="DEMO"+i;r["MaGV"]="GV"+(i%80);r["MaPC"]=i+1;
            r["SiSo"]=35+i%40;r["Lop"]="NH"+(i%33);
            r["ConLai"]=45;r["SoTietTH"]=15;r["DaTH"]=0;r["DaXep"]=0;
            rows.Add(r);
        }
        var sw=System.Diagnostics.Stopwatch.StartNew();
        var e=new XepLich(d,new(new(2026,8,10),new(2027,1,20)),default);
        var list=e.Tao(rows);sw.Stop();
        var taken=new HashSet<(string,DateTime,int)>();
        foreach(var b in list)
            foreach(string k in new[]{b.GV,b.Lop,b.Phong,b.Nhom})
                for(int i=b.Tu;i<=b.Den;i++)Assert.True(taken.Add((k,b.Ngay,i)));
        Assert.NotEmpty(list);
        Assert.All(list.GroupBy(x=>x.Lop),z=>Assert.True(z.Sum(x=>x.Den-x.Tu+1)<=45));
        File.WriteAllText(Path.Combine(GuiTestPaths.SolutionRoot,"docs",$"Perf{n}.txt"),$"{n} lớp • {list.Count} buổi • {n*45-list.Sum(x=>x.Den-x.Tu+1)} tiết thiếu • {sw.ElapsedMilliseconds} ms • đỉnh tiến trình {System.Diagnostics.Process.GetCurrentProcess().PeakWorkingSet64/1048576} MB");
    }
}
