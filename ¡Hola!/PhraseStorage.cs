using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace _Hola_
{
    public class PhraseStorage : JsonStorage<PhraseItem>
    {
        public IReadOnlyList<PhraseItem> Phrases => Items;
    }
}
