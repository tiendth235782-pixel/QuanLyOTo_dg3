using QuanLyOTo.Forms;

namespace QuanLyOTo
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

            //Application.Run(new Form1());
            //Application.Run(new frmDangNhap());
            //Application.Run(new frmHangXe());
            //Application.Run(new frmDongXe());
            Application.Run(new frmXe());
        }
    }
}