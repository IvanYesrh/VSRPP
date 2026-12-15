using System;
using System.Windows.Forms;

namespace Lab1
{
    internal static class Program
    {
        [STAThread]
        static void _Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}