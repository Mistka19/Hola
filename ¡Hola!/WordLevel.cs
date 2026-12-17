using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public class WordLevel : LearningLevel
    {
        public IReadOnlyList<WordItem> Words { get; }

        public override string Description =>
            "Изучение испанских слов";

        public WordLevel(IReadOnlyList<WordItem> words)
        {
            Number = 2;
            Title = "Испанские слова";

            IsUnlocked = false;
            IsCompleted = false;

            Words = words;
        }
    }
}
