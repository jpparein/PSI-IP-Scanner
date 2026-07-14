using System.Text.Json;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Services
{
    public class ProfilesService
    {
        private readonly string _filePath;
        private List<ScanProfile> _profiles;

        public ProfilesService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "PSI IP Scanner");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "profiles.json");
            _profiles = Load();
        }

        public List<ScanProfile> GetAll() => new(_profiles);

        public void Add(ScanProfile profile)
        {
            profile.Created = DateTime.Now;
            _profiles.Add(profile);
            Save();
        }

        public void Remove(ScanProfile profile)
        {
            _profiles.RemoveAll(p => p.Name == profile.Name);
            Save();
        }

        private List<ScanProfile> Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<ScanProfile>>(json) ?? new();
                }
            }
            catch { }
            return new();
        }

        private void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(_profiles, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }
    }
}
