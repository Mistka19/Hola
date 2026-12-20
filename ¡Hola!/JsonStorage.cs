using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace _Hola_
{
    public abstract class JsonStorage<T> where T : class
    {
        protected List<T> items;
        protected string jsonPath;

        protected JsonStorage()
        {
            items = new List<T>();
        }

        public IReadOnlyList<T> Items => items;

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден.", path);

            this.jsonPath = path;
            string json = File.ReadAllText(path);

            items = JsonSerializer.Deserialize<List<T>>(json)
                    ?? new List<T>();
        }

        public void SaveToJson(string path)
        {
            string json = JsonSerializer.Serialize(items,
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public void Add(T item)
        {
            items.Add(item);
            SaveToJson(jsonPath);
        }
    }
}