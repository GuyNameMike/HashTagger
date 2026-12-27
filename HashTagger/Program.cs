using System;
using System.IO;
using System.Windows.Forms;

namespace HashTagger
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.SetCompatibleTextRenderingDefault(false);
                Application.EnableVisualStyles();
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                string crashLog = Path.Combine(AppContext.BaseDirectory, "crash.log");
                try
                {
                    File.AppendAllText(crashLog, $"[{DateTime.Now}] {ex.ToString()}\n\n");
                }
                catch { }
                MessageBox.Show(ex.ToString(), "HashTagger Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
