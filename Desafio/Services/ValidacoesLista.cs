using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Desafio.Services
{
    public class ValidacoesLista
    {
        public List<int> RemoverNumerosNegativos(List<int> list)
        {
            List<int> Positivos = new List<int>();

            foreach (int item in list)
            {
                if (item > 0)
                {
                    Positivos.Add(item);
                }
            }

            return Positivos;
        }

        public bool ListaContemDeterminadoNumero(List<int> list, int n)
        {
            bool Saida = false;
            foreach (int item in list)
            {
                if (item == n)
                {
                    Saida = true;
                }
            }
            return Saida;
        }

        public List<int> MultiplicarNumerosLista(List<int> list, int n)
        {
            List<int> Saida = new List<int>();
            foreach (int item in list)
            {
                Saida.Add(item * n);
            }
            return Saida;
        }

        public int RetornarMaiorNumeroLista(List<int> list)
        {
            int MaiorNumero = list.Max();
            return MaiorNumero;
        }

        public int RetornarMenorNumeroLista(List<int> list)
        {
            int MenorNumero = list.Min();
            return MenorNumero;
        }
    }
}