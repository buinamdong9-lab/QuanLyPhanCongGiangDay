using QuanLyPhanCongGiangDay.GUI;

namespace QuanLyPhanCongGiangDay
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            while (true)
            {
                using var login = new Form1();
                if (login.ShowDialog() != DialogResult.OK || login.Phien == null) return;
                using var main = new FrmMain(login.Phien);
                Application.Run(main);
                if (!main.DangXuat) return;
            }
        }
    }
}
