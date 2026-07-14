using System.Text.Json;

namespace PSI_IP_Scanner.Services
{
    public class FetchersService
    {
        private readonly string _filePath;
        private List<FetcherInfo> _selectedFetchers;

        public List<FetcherInfo> AvailableFetchers { get; } = new()
        {
            new FetcherInfo { Name = "Status", Description = "Host status indicator (Alive/Dead)" },
            new FetcherInfo { Name = "IP Address", Description = "The IPv4 address of the host" },
            new FetcherInfo { Name = "Ping", Description = "Round-trip time in milliseconds" },
            new FetcherInfo { Name = "Hostname", Description = "DNS hostname resolved from IP" },
            new FetcherInfo { Name = "MAC Address", Description = "Hardware MAC address" },
            new FetcherInfo { Name = "Vendor", Description = "MAC address vendor/manufacturer" },
            new FetcherInfo { Name = "Open Ports", Description = "List of open TCP ports" },
            new FetcherInfo { Name = "Filtered Ports", Description = "List of filtered/timeout ports" },
        };

        public FetchersService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "PSI IP Scanner");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "fetchers.json");
            _selectedFetchers = Load();
        }

        public List<FetcherInfo> GetAll() => new(_selectedFetchers);

        public void SetFetchers(List<FetcherInfo> fetchers)
        {
            _selectedFetchers = new List<FetcherInfo>(fetchers);
            Save();
        }

        private List<FetcherInfo> Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<FetcherInfo>>(json) ?? GetDefault();
                }
            }
            catch { }
            return GetDefault();
        }

        private void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(_selectedFetchers, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }

        private List<FetcherInfo> GetDefault()
        {
            return new List<FetcherInfo>(AvailableFetchers.Take(7));
        }
    }
}
