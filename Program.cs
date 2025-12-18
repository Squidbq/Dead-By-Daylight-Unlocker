using System;
using System.IO;
using System.Windows.Forms;
using Fiddler;

namespace GhostCosmetics
{
    internal static class Program
    {
        /// <summary>
        ///     The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += ProxyFixer;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Startup());
        }

        private static void ProxyFixer(object sender, UnhandledExceptionEventArgs e)
        {
            // fix proxy shit
            FiddlerApplication.Shutdown();
            File.WriteAllText("exception.txt",e.ExceptionObject.ToString());
        }
    }
}