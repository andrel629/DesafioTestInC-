using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Desafio.Services;
using Xunit;

namespace DesafioTest
{
    public class ValidacoesListTest
    {
        private ValidacoesLista _valida;

        public ValidacoesListTest()
        {
            _valida = new ValidacoesLista();
        }

        public static IEnumerable<object[]> TesteData =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-3,-2-1,1,2,3,9 }, //entrada
            new List<int>{ 1,2,3,9} //esperado
        }
        };

        [Theory]
        [MemberData(nameof(TesteData))]
        public void DeveRemoverNumerosNegativosDeUmaLista(List<int> Entrada, List<int> esperado)
        {
            List<int> x = _valida.RemoverNumerosNegativos(Entrada);
            Assert.Equal(x, esperado);
        }


        public static IEnumerable<object[]> TesteData2 =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-3,-2-1,1,2,3,9 }, //entrada
            new List<int>{9} //esperado
        }};
        [Theory]
        [MemberData(nameof(TesteData2))]
        public void DeveConterONumero9NaLista(List<int> Entrada, List<int> esperado)
        {
            bool x = _valida.ListaContemDeterminadoNumero(Entrada, esperado[0]);
            Assert.True(x);
        }
        public static IEnumerable<object[]> TesteData3 =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-3,-2-1,1,2,3,9 }, //entrada
            new List<bool>{true} //esperado
        }};
        [Theory]
        [MemberData(nameof(TesteData3))]
        public void NaoDeveConterONumero10NaLista(List<int> Entrada, List<bool> esperado)
        {
            esperado[0] = _valida.ListaContemDeterminadoNumero(Entrada, 10);
            Assert.False(esperado[0]);
        }
        public static IEnumerable<object[]> TesteData4 =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-3,-2,-1,1,2,3,9 }, //entrada
            new List<int>{-6,-4,-2,2,4,6,18} //esperado
        }};
        [Theory]
        [MemberData(nameof(TesteData4))]

        public void DeveMultiplicarOsElementosDaListaPor2(List<int> Entrada, List<int> esperado)
        {
            List<int> saida = _valida.MultiplicarNumerosLista(Entrada, 2);

            Assert.Equal(esperado, saida);
        }
        public static IEnumerable<object[]> TesteData5 =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-3,-2,-1,1,2,3,9 }, //entrada
            new List<int>{9} //esperado
        }};
        [Theory]
        [MemberData(nameof(TesteData5))]

        public void DeveRetornar9ComoMaiorNumeroDaLista(List<int> Entrada, List<int> esperado)
        {
            int saida = _valida.RetornarMaiorNumeroLista(Entrada);

            Assert.Equal(esperado[0], saida);
        }
        public static IEnumerable<object[]> TesteData6 =>
        new List<object[]>
        {
        new object[]
        {
            new List<int>{-8,-3,-2,-1,1,2,3,9 }, //entrada
            new List<int>{-8} //esperado
        }};
        [Theory]
        [MemberData(nameof(TesteData6))]

        public void DeveRetornarOitoNegativoComoMenorNumeroDaList(List<int> Entrada, List<int> esperado)
        {
            int saida = _valida.RetornarMenorNumeroLista(Entrada);

            Assert.Equal(esperado[0], saida);
        }
    }
    }
