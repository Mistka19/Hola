using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public class PhraseItem : TrainingItem
    {
        public PhraseItem(string spanish, string russian, string clue, string category)
           : base(spanish, russian, category)
        {
            Clue = clue;
        }
        public string Clue { get; }
        public override string GetQuestion() => Spanish;
        public override string GetAnswer() => Russian;
        public override bool Check(string userAnswer) =>
            string.Equals(userAnswer?.Trim(), Russian,
                          StringComparison.OrdinalIgnoreCase);
    }
}
