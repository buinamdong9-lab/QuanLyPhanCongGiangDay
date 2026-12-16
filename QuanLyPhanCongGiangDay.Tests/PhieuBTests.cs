using Xunit;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.GUI;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.DAL;

namespace QuanLyPhanCongGiangDay.Tests;
[Collection("PerformanceSerial")]
public class PhieuBTests
{
    [Fact]
    public void B20_KhongKetNoiBanGoc()
    {
        const string key="MTA_TMS_FINAL_CONNECTION_STRING";
        var saved=Environment.GetEnvironmentVariable(key);
        try
        {
            Environment.SetEnvironmentVariable(key,@"Server=.\SQLEXPRESS;Database=PhanCongGiangDay;Integrated Security=True");
            Assert.Throws<InvalidOperationException>(()=>DuLieu.TaoKetNoi());
        }
        finally {Environment.SetEnvironmentVariable(key,saved);}
    }
    [Theory]
    [InlineData("ND001","Admin","TrienKhai","Nop")]
    [InlineData("ND012","Trưởng khoa","Duyet","TrienKhai")]
    [InlineData("ND010","Chủ nhiệm bộ môn","DeNghi","ChapNhan")]
    public async Task MoPhieu(string ma,string vt,string ok,string cam)
    {
        Assert.EndsWith("_Test",DuLieu.TaoKetNoi().Database);
        var p=new Phien(ma,ma,vt);
        Assert.True(PhieuBBll.ChoPhep(vt,ok));
        Assert.False(PhieuBBll.ChoPhep(vt,cam));
        var d=await PhieuBBll.Doc(p);
        Assert.Equal(7,d.Tables.Count);
        Assert.True(d.Tables[0].Rows.Count>0);
        GuiTestPaths.RunOnStaThread(()=>{
            using var form=new Form{ClientSize=new Size(1100,700)};
            using var uc=new UcPhieuB{Dock=DockStyle.Fill};
            form.Controls.Add(uc);form.CreateControl();uc.CreateControl();
            form.ShowInTaskbar=false;form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-4000,0);form.Show();
            var task=uc.MoAsync(p);
            while(!task.IsCompleted){Application.DoEvents();Thread.Sleep(10);}
            task.GetAwaiter().GetResult();
            Assert.True(uc.Controls.OfType<DataGridView>().First(v=>v.Name=="ds").RowCount>0);
            Chup(uc,ma);
            foreach(string title in new[]{"Phân công hiện tại","Điều chỉnh"}){
                var button=uc.Controls.Find("tabs",true).Single().Controls.OfType<Button>().Single(b=>b.Text==title);
                button.PerformClick();
                Application.DoEvents();
                if(ma=="ND001"&&title=="Phân công hiện tại"){
                    var grid=uc.Controls.OfType<DataGridView>().Single(v=>v.Name=="ds");
                    Control Find(string n)=>uc.Controls.Find(n,true).Single();
                    Assert.Equal(10,grid.RowCount);
                    var key=grid.Rows[0].Cells["MaPC"].Value;
                    ((Button)Find("sauDs")).PerformClick();
                    Assert.NotEqual(key,grid.Rows[0].Cells["MaPC"].Value);
                    Assert.Equal(d.Tables[2].Rows.Count-10,grid.RowCount);
                    ((Button)Find("dauDs")).PerformClick();
                    Assert.Equal(key,grid.Rows[0].Cells["MaPC"].Value);
                    ((ComboBox)Find("coDs")).SelectedIndex=1;
                    Assert.Equal(d.Tables[2].Rows.Count,grid.RowCount);
                    ((ComboBox)Find("boMonLoc")).SelectedIndex=1;
                    Assert.All(grid.Rows.Cast<DataGridViewRow>(),r=>Assert.Equal(Find("boMonLoc").Text,r.Cells["MaBM"].Value));
                    Find("tim").Text="khongcodulieu";
                    Assert.Equal(0,grid.RowCount);
                    Find("tim").Text="";
                    Assert.True(grid.RowCount>0);
                }
                Assert.NotEmpty(uc.Controls.OfType<DataGridView>().Single(v=>v.Name=="ds").Columns.Cast<DataGridViewColumn>());
            }
            if(ma=="ND010"){
                using var dlg=new FrmPhuongAnB(d,new LenhB{Lenh="DeNghi",Lop="50AC",BM="BMTTHCM",HK="HK1_2627"},p);
                dlg.StartPosition=FormStartPosition.Manual;dlg.Location=new Point(-4000,0);dlg.Show();Application.DoEvents();Chup(dlg,"Sua");
            }
        });
    }
    [Theory]
    [InlineData("ND016","Trưởng khoa","Tao","BMCD")]
    [InlineData("ND008","Chủ nhiệm bộ môn","Luu","BMATTT")]
    public async Task ThuNhapPhieu(string ma,string role,string op,string bm)
    {
        var p=new Phien(ma,ma,role);
        var ds=await PhieuBBll.Doc(p);
        var x=new LenhB{Lenh=op,HK="HK1_2627",BM=bm,Id=op=="Tao"?0:(int)ds.Tables[0].Select("MaBM='BMATTT'")[0]["Id"]};
        GuiTestPaths.RunOnStaThread(()=>{
            using var f=new FrmPhuongAnB(ds,x,p);
            f.StartPosition=FormStartPosition.Manual;f.Location=new Point(-4000,0);
            f.Show();Application.DoEvents();
            var grid=f.Controls.OfType<DataGridView>().Single();
            Assert.True(grid.RowCount>0);
            var btns=f.Controls.Find("loc",true).Single().Controls.OfType<Button>();
            if(op=="Tao"){
                btns.Single(z=>z.Text=="Chọn tất cả").PerformClick();
                Assert.All(grid.Rows.Cast<DataGridViewRow>(),row=>Assert.True(row.Cells["chon"].Value is true));
            }else{
                btns.Single(z=>z.Text=="Gợi ý").PerformClick();
                Assert.NotEmpty(grid.Rows[0].Cells["g"].Value!.ToString()!);
                int n=grid.RowCount;
                btns.Single(z=>z.Text=="Thêm giáo viên").PerformClick();
                Assert.Equal(n+1,grid.RowCount);
                btns.Single(z=>z.Text=="Bỏ giáo viên").PerformClick();
                Assert.Equal(n,grid.RowCount);
            }
            Chup(f,op);
        });
    }

    [Theory]
    [InlineData("ND011",7,false)]
    [InlineData("ND013",6,true)]
    public async Task SuaPhieu(string ma,int id,bool khoaLop)
    {
        var p=new Phien(ma,ma,"Trưởng khoa");
        var data=await PhieuBBll.Doc(p);
        var r=data.Tables[0].Select("Id="+id).Single();
        GuiTestPaths.RunOnStaThread(()=>{
            using var dlg=new FrmPhuongAnB(data,new LenhB{Lenh="Sua",Id=id,HK=(string)r["MaHK"],BM=(string)r["MaBM"]},p);
            dlg.StartPosition=FormStartPosition.Manual;dlg.Location=new Point(-4000,0);dlg.Show();Application.DoEvents();
            var grid=dlg.Controls.OfType<DataGridView>().Single();
            Assert.True(dlg.Controls.Find("han",true).Single().Visible);
            Assert.False(dlg.Controls.Find("nhom",true).Single().Visible);
            Assert.Equal(r["SoLop"],grid.Rows.Cast<DataGridViewRow>().Count(z=>z.Cells["chon"].Value is true));
            Assert.Equal(khoaLop,grid.Rows.Cast<DataGridViewRow>().Any(z=>z.Cells["chon"].ReadOnly));
        });
    }

    private static void Chup(Control c,string ma)
    {
        using var b=new Bitmap(c.Width,c.Height);
        c.DrawToBitmap(b,new Rectangle(Point.Empty,c.Size));
        b.Save(Path.Combine(GuiTestPaths.SolutionRoot,"docs","UI"+ma+".png"));
    }
}
