using System;
using System.Windows.Forms;

namespace KompGraficks5
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Form1 form = new Form1();
            if (args.Length > 0)
            {
                form.SetStartupFile(args[0]);
            }
            Application.Run(form);
        }
    }
}
