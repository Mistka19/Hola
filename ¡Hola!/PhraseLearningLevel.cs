using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public class PhraseTrainingLevel : LearningLevel
    {
        public override string Description =>
            "Тренировка перевода испанских фраз";

        public PhraseTrainingLevel()
        {
            Number = 4;
            Title = "Тренировка фраз";

            IsUnlocked = false;
            IsCompleted = false;
        }
    }
}
