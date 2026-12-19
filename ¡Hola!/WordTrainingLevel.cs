using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public class WordTrainingLevel : LearningLevel
    {
        public override string Description =>
            "Тренировка перевода испанских слов";

        public WordTrainingLevel()
        {
            Number = 3;
            Title = "Тренировка слов";

            IsUnlocked = false;
            IsCompleted = false;
        }
    }
}
