using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public class WordItem : TrainingItem
    {
        public WordItem(string spanish, string russian, string transcription, string category)
           : base(spanish, russian, category)
        {
            Transcription = transcription;
        }
        public string Transcription { get; }
        public override string GetQuestion() => Spanish;
        public override string GetAnswer() => Russian;
        public override bool Check(string userAnswer) =>
            string.Equals(userAnswer?.Trim(), Russian,
                          StringComparison.OrdinalIgnoreCase);
    }
}
