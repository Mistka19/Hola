using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    using System.Collections.Generic;

    namespace _Hola_
    {
        public class AlphabetLevel : LearningLevel
        {
            public IReadOnlyList<AlphabetLetter> Letters { get; }

            public override string Description =>
                "Изучение испанского алфавита";

            public AlphabetLevel(IReadOnlyList<AlphabetLetter> letters)
            {
                Number = 1;
                Title = "Испанский алфавит";

                IsUnlocked = true;
                IsCompleted = false;

                Letters = letters;
            }
        }
    }
}
