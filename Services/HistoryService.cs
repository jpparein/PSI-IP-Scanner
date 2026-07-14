using System.Text.Json;

namespace PSI_IP_Scanner.Services
{
    public class HistoryService
    {
        private readonly string _filePath;
        private List<ScanHistoryEntry> _history;

        public HistoryService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "PSI IP Scanner");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "history.json");
            _history = Load();
        }

        public List<ScanHistoryEntry> GetAll() => new(_history.OrderByDescending(h => h.ScanDate).ToList());

        public void Add(ScanHistoryEntry entry)
        {
            _history.Insert(0, entry);

            // Keep only last 50 entries
            if (_history.Count > 50)
                _history = _history.Take(50).ToList();

            Save();
        }

        public void Clear()
        {
            _history.Clear();
            Save();
        }

        private List<ScanHistoryEntry> Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<ScanHistoryEntry>>(json) ?? new();
                }
            }
            catch { }
            return new();
        }

        private void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(_history, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }
    }
}
