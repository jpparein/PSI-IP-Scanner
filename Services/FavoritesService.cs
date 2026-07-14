using System.Text.Json;
using PSI_IP_Scanner.Models;

namespace PSI_IP_Scanner.Services
{
    public class FavoritesService
    {
        private readonly string _filePath;
        private List<FavoriteScan> _favorites;

        public FavoritesService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "PSI IP Scanner");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "favorites.json");
            _favorites = Load();
        }

        public List<FavoriteScan> GetAll() => new(_favorites);

        public void Add(FavoriteScan favorite)
        {
            favorite.Created = DateTime.Now;
            _favorites.Add(favorite);
            Save();
        }

        public void Remove(FavoriteScan favorite)
        {
            _favorites.RemoveAll(f => f.Name == favorite.Name);
            Save();
        }

        private List<FavoriteScan> Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    return JsonSerializer.Deserialize<List<FavoriteScan>>(json) ?? new();
                }
            }
            catch { }
            return new();
        }

        private void Save()
        {
            try
            {
                var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }
    }
}
