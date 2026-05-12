using Minesweeper.UI.Forms;
using System;
using System.Windows.Forms;

namespace Minesweeper.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}