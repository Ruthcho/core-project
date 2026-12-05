
using dotnet.Models;
using dotnet.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace dotnet.Services
{
    public class CosmeticService : ICosmeticService
    {
         private const string DataRelativePath = "Data/cosmetics.json";

         List<Cosmetic> _cosmetics{get;}
         int newId;
         private readonly string _filePath;

        public CosmeticService(IWebHostEnvironment env)
        {
            _filePath = Path.Combine(env.ContentRootPath, DataRelativePath);

            if (!File.Exists(_filePath))
            {
                throw new FileNotFoundException(
                    $"קובץ נתוני הקוסמטיקה לא נמצא: {_filePath}", _filePath);
            }

            var json = File.ReadAllText(_filePath);

            // קריאה לפי שמות המאפיינים שבעברית (JsonPropertyName)
            _cosmetics = JsonSerializer.Deserialize<List<Cosmetic>>(json)
                         ?? new List<Cosmetic>();

            newId = _cosmetics.Count == 0 ? 1 : _cosmetics.Max(c => c.Id) + 1;
        }

        public List<Cosmetic> GetAll()
        {
           return _cosmetics;
        }

        public Cosmetic? Get(int id)
        {
            return _cosmetics.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Cosmetic cosmetic)
        {
            cosmetic.Id = newId++;
            _cosmetics.Add(cosmetic);
            SaveToFile();
        }

        public void Delete(int id)
        {
            var cosmetic = Get(id);
            if (cosmetic != null)
            {
                _cosmetics.Remove(cosmetic);
                SaveToFile();
            }
        }

        public void Update(int id, Cosmetic cosmetic)
        {
            var existingCosmetic = Get(id);
            if (existingCosmetic != null)
            {
                existingCosmetic.Name = cosmetic.Name;
                existingCosmetic.Price = cosmetic.Price;
                SaveToFile();
            }
        }

        public int Count => _cosmetics.Count;

        // שומר את הרשימה חזרה לקובץ ה-JSON אחרי כל שינוי
        private void SaveToFile()
        {
            var json = JsonSerializer.Serialize(_cosmetics, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }
    }
}