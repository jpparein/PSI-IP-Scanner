using System.Text.Json;

namespace PSI_IP_Scanner.Services
{
    public class PreferencesService
    {
        private readonly string _filePath;
        private AppPreferences _prefs;

        public PreferencesService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "PSI IP Scanner");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "preferences.json");
            _prefs = Load();
        }

        public AppPreferences Get() => _prefs;

        public void Save(AppPreferences prefs)
        {
            _prefs = prefs;
            try
            {
                var json = JsonSerializer.Serialize(prefs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }

        private AppPreferences Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<AppPreferences>(json) ?? new AppPreferences();
                }
            }
            catch { }
            return new AppPreferences();
        }
    }
}
