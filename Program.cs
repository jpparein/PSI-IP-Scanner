using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace PSI_IP_Scanner
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"An error occurred:\n\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                    "PSI IP Scanner - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MessageBox.Show($"Fatal error:\n\n{ex.Message}\n\n{ex.StackTrace}",
                        "PSI IP Scanner - Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                e.SetObserved();
            };

            try
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var configPath = Path.Combine(appData, "PSI IP Scanner", "preferences.json");
                if (File.Exists(configPath))
                {
                    var json = File.ReadAllText(configPath);
                    var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("Language", out var langProp))
                        Thread.CurrentThread.CurrentUICulture = new CultureInfo(langProp.GetString() ?? "en-US");
                }
            }
            catch { }

            Application.Run(new Form1());
        }

        internal static void SetAppIcon(Form form)
        {
            form.Icon = Properties.Resources.app_icon;
        }
    }
}