using System;
using System.Linq;
using System.Windows.Forms;
using EquipTrack.Repositories;
using EquipTrack.Services;

namespace EquipTrack
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Show unexpected errors as a message instead of closing the application.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => ShowWarning(
                "The action could not be completed. " + e.Exception.Message, "EquipTrack");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            PrepareData(ShowWarning);
            RunDataCommand(args);
            Application.Run(new LoginForm());
        }

        internal static void PrepareData(Action<string, string> warn)
        {
            try
            {
                RepositoryFactory.Initialize();
                if (RepositoryFactory.StartupWarning != null)
                    warn(RepositoryFactory.StartupWarning, "Database warning");

                // Only relevant when the XML file is the data source.
                if (!RepositoryFactory.IsUsingSql && !string.IsNullOrWhiteSpace(InMemoryStore.StartupLoadError))
                    warn(InMemoryStore.StartupLoadError, "Saved data warning");

                DatabaseSeeder.Seed();
            }
            catch (Exception ex)
            {
                warn("The default accounts could not be prepared. " + ex.Message, "Startup warning");
            }
        }

        // --reseed replaces all data with the demo samples; --clear removes all data.
        private static void RunDataCommand(string[] args)
        {
            bool reseed = args.Contains("--reseed", StringComparer.OrdinalIgnoreCase);
            bool clear = args.Contains("--clear", StringComparer.OrdinalIgnoreCase);
            if (!reseed && !clear)
                return;

            try
            {
                string storage = RepositoryFactory.IsUsingSql ? "the SQL Server database" : "the local XML file";
                string question = "This permanently deletes ALL records in " + storage +
                    (reseed ? " and loads the demo samples." : ".") + Environment.NewLine + Environment.NewLine + "Continue?";
                if (MessageBox.Show(question, "EquipTrack", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;

                if (reseed)
                    DemoData.Reseed(DemoPhoto.Create());
                else
                    DemoData.RemoveAll();

                MessageBox.Show(reseed ? "Demo samples loaded." : "All data removed. Only the default accounts remain.",
                    "EquipTrack", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowWarning("Nothing was changed. " + ex.Message, "EquipTrack");
            }
        }

        private static void ShowWarning(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
