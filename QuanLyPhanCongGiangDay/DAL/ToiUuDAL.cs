using System.Data;
using QuanLyPhanCongGiangDay.DTO;
namespace QuanLyPhanCongGiangDay.DAL;
internal static class ToiUuDAL
{
    internal static async Task<DataSet> Doc(Phien p,int id=0)
    {
        using var c=DuLieu.TaoKetNoi();
        using var cmd=DuLieu.TaoLenh(c,"dbo.sp_AutoDoc",p);
        cmd.Parameters.Add("@Id",SqlDbType.Int).Value=id;
        await c.OpenAsync();
        var ds=new DataSet();
        using var da=new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
        await Task.Run(()=>da.Fill(ds));
        return ds;
    }

    internal static async Task Ghi(Phien p,string json,bool cauHinh=false)
    {
        if(p.VaiTro!="Admin") throw new UnauthorizedAccessException();
        using var c=DuLieu.TaoKetNoi();
        using var cmd=DuLieu.TaoLenh(c,cauHinh?"dbo.sp_AutoCauHinh":"dbo.sp_LuuLichHangLoat",p);
        cmd.ThemChuoi("@Json",SqlDbType.NVarChar,-1,json);
        cmd.CommandTimeout=90;
        await c.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}
