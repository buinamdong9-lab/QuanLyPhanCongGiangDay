using System.Data;
using QuanLyPhanCongGiangDay.BLL;
using QuanLyPhanCongGiangDay.DAL;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using QuanLyPhanCongGiangDay.Optimization;
class Preview
{
    [STAThread] static void Main(string[] args)
    {
        if(args.Contains("--e2e")){Integration.Run();return;}
        ApplicationConfiguration.Initialize();
        using var host=new Form{StartPosition=FormStartPosition.Manual,Location=new Point(-4000,0),ShowInTaskbar=false,Size=new Size(1240,740)};
        host.Shown+=async (_,_)=>{
            try{
                Phien admin=new("ND001","admin","Admin"),bm=new("ND008","tbm_attt","Chủ nhiệm bộ môn"),tk=new("ND011","tk_cntt","Trưởng khoa");
                foreach(var p in new[]{admin,bm,tk})
                {
                    using var u=new UcPhieuB{Dock=DockStyle.Fill};host.Controls.Add(u);
                    await u.MoAsync(p);Snap(u,p.MaND);
                }
                var ds=await PhieuBBll.Doc(bm);
                var id=(int)ds.Tables[0].Select("MaHK='HK2_2627' AND MaBM='BMATTT'")[0]["Id"];
                var rows=ds.Tables[1].Select("Id="+id).Select(r=>new Dong((string)r["MaLHP"],(string)r["TenMH"],(int)r["Tiet"],"","Giảng chính",(int)r["Tiet"])).ToList();
                var muc=ds.Tables[6].AsEnumerable().ToDictionary(r=>(string)r["MaGV"],r=>(int)r["DinhMucTiet"]);
                using var edit=new FrmPhuongAnB(await PhieuBBll.Doc(tk),new LenhB{Id=id,HK="HK2_2627",BM="BMATTT",Lenh="Sua"},tk);
                using var form=new FrmPhuongAnB(ds,new LenhB{Id=id,HK="HK2_2627",BM="BMATTT",Lenh="Luu"},bm);
                using var auto=new FrmToiUu(bm,await ToiUuDAL.Doc(bm,id),id,rows,muc,[]);
                using var sched=new FrmToiUu(admin,await ToiUuDAL.Doc(admin));
                foreach(Form w in new Form[]{edit,form,auto,sched}){
                    w.StartPosition=FormStartPosition.Manual;w.Location=host.Location;w.ShowInTaskbar=false;
                    w.Shown+=async (_,_)=>{
                        try{
                            if(w is FrmToiUu z)await z.Tao();
                            await Task.Delay(200);
                            Snap(w,w==edit?"SuaPhieu":w==form?"Phieu":w==auto?"PhanCong":"Lich");
                            if(w==sched){w.Controls.OfType<TabControl>().Single().SelectedIndex=3;await Task.Delay(120);Snap(w,"Tuan");}
                        }finally{w.Close();}
                    };
                    w.ShowDialog(host);Console.WriteLine("closed");
                }
            }catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}
            finally{host.Close();}
        };
        Application.Run(host);
    }
    static void Snap(Control w,string name){
        Console.WriteLine(name);using var bmp=new Bitmap(w.Width,w.Height);w.DrawToBitmap(bmp,new Rectangle(Point.Empty,w.Size));bmp.Save("BaoCao/"+name+".png");
    }
}
