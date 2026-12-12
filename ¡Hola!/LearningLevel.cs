using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    namespace _Hola_
    {
        public abstract class LearningLevel
        {
            public int Number { get; protected set; }

            public string Title { get; protected set; }

            public bool IsUnlocked { get; set; }

            public bool IsCompleted { get; set; }

            public abstract string Description { get; }
        }
    }
}
