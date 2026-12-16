using System.Reflection;
using QuanLyPhanCongGiangDay.DTO;
using QuanLyPhanCongGiangDay.GUI;
using Xunit;

namespace QuanLyPhanCongGiangDay.Tests;

public sealed class GuiRuntimeIntegrityTests
{
    private static readonly Dictionary<string, Type> BoundGridDtoMap = new(StringComparer.Ordinal)
    {
        ["FrmToiUu.grid"] = typeof(QuanLyPhanCongGiangDay.Optimization.Buoi),
        ["FrmToiUu.summary"] = typeof(QuanLyPhanCongGiangDay.Optimization.Buoi),
        ["FrmToiUu.rules"] = typeof(QuanLyPhanCongGiangDay.Optimization.Buoi),
        ["FrmToiUu.week"] = typeof(QuanLyPhanCongGiangDay.Optimization.Buoi),
        ["FrmToiUu.warnings"] = typeof(QuanLyPhanCongGiangDay.Optimization.Buoi),
        ["UcKhoa.dgv"] = typeof(Khoa),
        ["UcBoMon.dgv"] = typeof(BoMon),
        ["UcMonHoc.dgv"] = typeof(MonHoc),
        ["UcGiaoVien.dgv"] = typeof(GiaoVien),
        ["UcHocKy.dgv"] = typeof(HocKy),
        ["UcPhongHoc.dgv"] = typeof(PhongHoc),
        ["UcLopChuyenNganh.dgv"] = typeof(LopChuyenNganh),
        ["UcLopHocPhan.dgv"] = typeof(LopHocPhan),
        ["FrmChiTietBuoiHoc.dgvBuoiHoc"] = typeof(FrmChiTietBuoiHoc).GetNestedType("DongBuoiHoc",System.Reflection.BindingFlags.NonPublic)!,
        ["UcThongKe.dgvBoMon"] = typeof(TienDoBoMon),
        ["UcThongKe.dgvCanhBao"] = typeof(LopCanhBao),
        ["UcPhieuB.ds"] = typeof(LopPhanCong),
        ["UcPhieuB.chiTiet"] = typeof(LopPhanCong),
        ["FrmPhuongAnB.luoi"] = typeof(DongPhuongAn),
        ["UcLichGiangDay.dgvDanhSach"] = typeof(LichGiangDay),
        ["UcThoiKhoaBieu.dgvLich"] = typeof(BuoiThoiKhoaBieu),
        ["UcDashboard.dgvBoMon"] = typeof(TienDoBoMon),
        ["UcDashboard.dgvCanhBao"] = typeof(LopCanhBao),
        ["UcThongKe.dgvBaoCao"] = typeof(BaoCaoKhoiLuongGv),
        ["UcNguoiDung.dgv"] = typeof(NguoiDung),
        ["UcNhatKyHeThong.dgv"] = typeof(NhatKyHeThong)
    };

    private record DongPhuongAn(bool Chon,string MaLHP,string MaMH,string TenMH,int SoTietYeuCau,string MaGV,string VaiTro,int SoTietPhanCong);
    private static List<Control> CreateAll18Screens()
    {
        ApplicationConfiguration.Initialize();
        var list = new List<Control>();
        var asm = typeof(FrmMain).Assembly;
        var guiTypes = asm.GetTypes()
            .Where(t => t.Namespace == "QuanLyPhanCongGiangDay.GUI"
                     && (t.IsSubclassOf(typeof(Form)) || t.IsSubclassOf(typeof(UserControl))))
            .OrderBy(t => t.Name, StringComparer.Ordinal);

        foreach (var type in guiTypes)
            list.Add((Control)Activator.CreateInstance(type)!);

        var phien = new Phien("ND001", "admin", "Admin");
        var dl = new DuLieuLich([], [], [], []);
        using var internalForm = new FrmThemLichGiangDay(phien, dl, null);
        Assert.NotNull(internalForm);
        var lopMau = new LopPhanCong("LHP001", "Lớp mẫu", "MH001", "Môn mẫu", "BM01", "Bộ môn mẫu", "KH01", "Khoa mẫu", "HK1", "HK1", 45, 0, 0, 45, 0, "Chưa phân công");
        using var internalPcForm = new FrmPhanCongGiaoVien(phien, lopMau, null, null, null, null);
        Assert.NotNull(internalPcForm);

        return list;
    }

    private static IEnumerable<Control> Walk(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (var grandChild in Walk(child)) yield return grandChild;
        }
    }

    [Fact]
    public void TatCa18ManHinh_KhoiTaoKhongLoi_VaKhongCoTruongNull()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll18Screens();
            try
            {
                Assert.Equal(24, screens.Count);
                var errors = new List<string>();
                foreach (var ctrl in screens)
                {
                    ctrl.CreateControl();
                    var nullFields = ctrl.GetType()
                        .GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                        .Where(f => typeof(Control).IsAssignableFrom(f.FieldType)
                                 || typeof(DataGridViewColumn).IsAssignableFrom(f.FieldType))
                        .Where(f => f.GetValue(ctrl) == null)
                        .Select(f => f.Name)
                        .ToList();

                    if (nullFields.Count > 0)
                        errors.Add($"{ctrl.GetType().Name}: trường chưa khởi tạo = [{string.Join(", ", nullFields)}]");
                }

                Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            }
            finally
            {
                foreach (var ctrl in screens) ctrl.Dispose();
            }
        });
    }

    [Fact]
    public void TatCaLuoiRangBuocDuLieu_PhaiTatAutoGenerateColumns_VaKhopThuocTinhDto()
    {
        GuiTestPaths.RunOnStaThread(() =>
        {
            var screens = CreateAll18Screens();
            try
            {
                var errors = new List<string>();
                var seenGrids = new HashSet<string>(StringComparer.Ordinal);

                foreach (var ctrl in screens)
                {
                    if (ctrl is FrmMain) continue;
                    string typeName = ctrl.GetType().Name;

                    foreach (var dgv in Walk(ctrl).OfType<DataGridView>())
                    {
                        string key = $"{typeName}.{dgv.Name}";
                        if (dgv.Name == "dgvTuan") continue;

                        seenGrids.Add(key);

                        if (dgv.AutoGenerateColumns)
                            errors.Add($"{key}: AutoGenerateColumns phải bằng false.");

                        if (dgv.Columns.Count == 0)
                        {
                            errors.Add($"{key}: chưa khai báo cột nào trong Designer.");
                            continue;
                        }

                        if (!BoundGridDtoMap.TryGetValue(key, out var dtoType))
                        {
                            errors.Add($"{key}: chưa đăng ký DTO ánh xạ trong BoundGridDtoMap.");
                            continue;
                        }

                        var dtoProps = dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Select(p => p.Name)
                            .ToHashSet(StringComparer.Ordinal);

                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            if (string.IsNullOrWhiteSpace(col.HeaderText))
                                errors.Add($"{key}.{col.Name}: thiếu HeaderText.");
                            if (string.IsNullOrWhiteSpace(col.DataPropertyName))
                                errors.Add($"{key}.{col.Name}: thiếu DataPropertyName.");
                            else if (!dtoProps.Contains(col.DataPropertyName))
                                errors.Add($"{key}.{col.Name}: DataPropertyName '{col.DataPropertyName}' không tồn tại trên DTO '{dtoType.Name}'.");
                        }
                    }
                }

                foreach (var expected in BoundGridDtoMap.Keys)
                {
                    if (!seenGrids.Contains(expected))
                        errors.Add($"Thiếu lưới dữ liệu kỳ vọng: {expected}");
                }

                Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
            }
            finally
            {
                foreach (var ctrl in screens) ctrl.Dispose();
            }
        });
    }
}
