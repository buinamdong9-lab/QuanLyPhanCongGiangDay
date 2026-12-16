namespace QuanLyPhanCongGiangDay.GUI;

internal static class MilitaryTheme
{
    public static readonly Color Primary = Color.FromArgb(35, 61, 36);
    public static readonly Color Secondary = Color.FromArgb(53, 78, 50);
    public static readonly Color Olive = Color.FromArgb(89, 107, 59);
    public static readonly Color Gold = Color.FromArgb(197, 163, 83);
    public static readonly Color Nen = Color.FromArgb(243, 245, 239);
    public static readonly Color SurfaceAlt = Color.FromArgb(248, 250, 245);
    public static readonly Color Line = Color.FromArgb(205, 213, 199);
    public static readonly Color Danger = Color.FromArgb(168, 50, 50);
    public static readonly Color Selection = Color.FromArgb(222, 233, 207);
    public static readonly Color MutedSurface = Color.FromArgb(229, 233, 225);
    public static readonly Color MutedText = Color.FromArgb(132, 142, 128);
    public static readonly Color SidebarHover = Color.FromArgb(69, 90, 56);

    public static void ChuanHoaBang(DataGridView bang)
    {
        bang.AutoGenerateColumns = false;
        bang.BackgroundColor = Color.White;
        bang.BorderStyle = BorderStyle.FixedSingle;
        bang.GridColor = Line;
        bang.CellBorderStyle = bang.Name == "dgvTuan"
            ? DataGridViewCellBorderStyle.Single
            : DataGridViewCellBorderStyle.SingleHorizontal;
        bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        bang.EnableHeadersVisualStyles = false;
        bang.RowHeadersVisible = false;
        bang.ColumnHeadersHeight = 38;
        if (bang.RowTemplate.Height < 36) bang.RowTemplate.Height = 36;
        foreach (DataGridViewColumn col in bang.Columns)
            if (col.MinimumWidth < 50) col.MinimumWidth = 50;

        bang.ColumnHeadersDefaultCellStyle.BackColor = Secondary;
        bang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = Secondary;
        bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

        bang.DefaultCellStyle.BackColor = Color.White;
        bang.DefaultCellStyle.ForeColor = Color.FromArgb(30, 38, 29);
        bang.DefaultCellStyle.SelectionBackColor = Selection;
        bang.DefaultCellStyle.SelectionForeColor = Primary;
        bang.DefaultCellStyle.Padding = new Padding(6, 2, 6, 2);
        bang.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;
        UxDesktopHelper.ApDungSapXepVaCanLeBang(bang);
        AntdMilitaryDesignSystem.GanBadgeVaTienDoBang(bang);
    }

    public static void ChuanHoaTatCaBang(Control goc)
    {
        AntdMilitaryDesignSystem.NangCapManHinh(goc);
        ComboBoxTimKiemHelper.ChuanHoaTatCaComboBox(goc);
        foreach (Control con in goc.Controls)
        {
            if (con is DataGridView bang)
            {
                if (bang.Name == "dgvTuan")
                {
                    bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = Secondary;
                    bang.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
                    foreach (DataGridViewColumn col in bang.Columns)
                        if (col.MinimumWidth < 50) col.MinimumWidth = 50;
                }
                else
                {
                    ChuanHoaBang(bang);
                }
            }
            if (con.HasChildren) ChuanHoaTatCaBang(con);
        }
    }

    public static void GanTrangThaiNut(Button nut, Color nenBat, Color chuBat)
    {
        nut.FlatStyle = FlatStyle.Flat;
        nut.UseVisualStyleBackColor = false;
        nut.Cursor = Cursors.Hand;
        nut.Tag = (nenBat, chuBat);
        CapNhatNut(nut);
        nut.EnabledChanged += (_, _) => CapNhatNut(nut);
    }

    public static void DatMauNut(Button nut, Color nenBat, Color chuBat)
    {
        nut.Tag = (nenBat, chuBat);
        CapNhatNut(nut);
    }

    private static void CapNhatNut(Button nut)
    {
        if (nut.Tag is not ValueTuple<Color, Color> mau) return;
        bool bat = nut.Enabled;
        nut.BackColor = bat ? mau.Item1 : MutedSurface;
        nut.ForeColor = bat ? mau.Item2 : MutedText;
        bool vienNhat = bat && mau.Item1 == Color.White;
        nut.FlatAppearance.BorderSize = vienNhat || !bat ? 1 : 0;
        nut.FlatAppearance.BorderColor = Line;
        nut.FlatAppearance.MouseOverBackColor = !bat ? MutedSurface
            : mau.Item1 == Color.White ? Nen
            : mau.Item1 == Danger ? Color.FromArgb(148, 42, 42)
            : Olive;
    }
}
