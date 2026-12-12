using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace _Hola_
{
    internal class AlphabetStorage
    {
        private List<AlphabetLetter> letters;
        public IReadOnlyList<AlphabetLetter> Letters => letters; //(Инкапсуляция) Это свойство позволяет другим классам получать список букв, но не позволяет напрямую добавлять или удалять элементы через это свойство.

        public AlphabetStorage()
        {
            letters = new List<AlphabetLetter>();
        }

        // 1. Загрузка шаблонов из JSON
        public void LoadFromJson(string jsonPath, string iconsFolder)
        {
            if (!File.Exists(jsonPath))
            {
                throw new FileNotFoundException(
                    "Файл не найден.",
                    jsonPath);
            }

            if (string.IsNullOrWhiteSpace(iconsFolder))
            {
                throw new ArgumentException(
                    "Папка с картинками не указана.",
                    nameof(iconsFolder));
            }

            string json = File.ReadAllText(jsonPath);

            List<AlphabetLetter> loadedLetters =
                JsonSerializer.Deserialize<List<AlphabetLetter>>(json)
                ?? new List<AlphabetLetter>();

            if (loadedLetters.Count == 0)
            {
                throw new InvalidOperationException(
                    "Список шаблонов противников пуст.");
            }
            letters = loadedLetters;
        }
    }
}
