using System;
using System.Windows.Forms;

namespace KyrsachGR
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ApplicationExit += new EventHandler(OnApplicationExit);

            Application.Run(new AuthForm());
        }
        private static void OnApplicationExit(object sender, EventArgs e)
        {
            DbManager.CreateAutoBackup("System (Auto)");
        }
    }
}