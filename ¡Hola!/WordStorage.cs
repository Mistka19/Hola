using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace _Hola_
{
    internal class WordStorage
    {
        private List<WordItem> words;
        private string jsonPath;
        public IReadOnlyList<WordItem> Words => words; //(Инкапсуляция) Это свойство позволяет другим классам получать список слов, но не позволяет напрямую добавлять или удалять элементы через это свойство.

        public WordStorage()
        {
            words = new List<WordItem>();
        }

        public void LoadFromJson(string jsonPath)
        {
            if (!File.Exists(jsonPath))
            {
                throw new FileNotFoundException(
                    "Файл не найден.",
                    jsonPath);
            }
            this.jsonPath = jsonPath;
            string json = File.ReadAllText(jsonPath);

            List<WordItem> loadedWords =
                JsonSerializer.Deserialize<List<WordItem>>(json)
                ?? new List<WordItem>();
            words = loadedWords;
        }

        public void SaveToJson(string path)
        {
            string json = JsonSerializer.Serialize(
                words,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(path, json);
        }

        public void AddWord(WordItem word)
        {
            words.Add(word);
            SaveToJson(jsonPath);
        }
    }
}
