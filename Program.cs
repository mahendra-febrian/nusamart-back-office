using NusaMartBackOfice.Views;
using System;
using System.Windows.Forms;

namespace NusaMartBackOfice
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    internal static class Program
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}