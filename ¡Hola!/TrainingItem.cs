using System;
using System.Collections.Generic;
using System.Text;

namespace _Hola_
{
    public abstract class TrainingItem
    {
        public string Spanish { get; }
        public string Russian { get; }
        public string Category { get; }

        protected TrainingItem(string spanish, string russian, string category)
        {
            Spanish = spanish;
            Russian = russian;
            Category = category;
        }

        public abstract string GetQuestion();
        public abstract string GetAnswer();
        public virtual bool Check(string userAnswer) =>
        string.Equals(userAnswer?.Trim(), Russian, StringComparison.OrdinalIgnoreCase);
    }
}
