using System;
using System.Collections.Generic;
using System.Linq;

namespace _Hola_
{
    public class LevelManager
    {
        private List<LearningLevel> levels;

        public LevelManager(IEnumerable<LearningLevel> levels)
        {
            this.levels = new List<LearningLevel>(levels);
        }

        // Получение уровня по его номеру
        public LearningLevel GetLevel(int number)
        {
            LearningLevel level = levels.FirstOrDefault(
                l => l.Number == number);

            if (level == null)
            {
                throw new ArgumentException(
                    "Уровень не найден.");
            }

            return level;
        }

        // Завершение уровня и открытие следующего
        public void CompleteLevel(int number)
        {
            LearningLevel level = GetLevel(number);

            level.IsCompleted = true;

            LearningLevel nextLevel = levels.FirstOrDefault(
                l => l.Number == number + 1);

            if (nextLevel != null)
            {
                nextLevel.IsUnlocked = true;
            }
        }

        // Получение всех уровней
        public IReadOnlyList<LearningLevel> Levels => levels;
    }
}