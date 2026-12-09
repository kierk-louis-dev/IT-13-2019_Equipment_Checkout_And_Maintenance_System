using System;
using System.Windows.Forms;

namespace EquipTrack
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (!string.IsNullOrWhiteSpace(EquipTrack.Services.InMemoryStore.StartupLoadError))
                MessageBox.Show(EquipTrack.Services.InMemoryStore.StartupLoadError, "Saved data warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Application.Run(new LoginForm());
        }
    }
}
