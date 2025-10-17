using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio.Services
{
    public class ValidacoesString
    {
        public int RetornarQuantidadeCaracteres(string text)
        {
            return text.Length;
        }
        public bool ContemCaractere(string text, string part)
        {
            return text.Contains(part);
        }

        public bool TextoTerminaCom(string text, string part)
        {
            return text.EndsWith(part);
        }
    }
}