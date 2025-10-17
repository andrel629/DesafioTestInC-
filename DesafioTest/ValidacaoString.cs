using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Desafio.Services;
using Xunit;

namespace DesafioTest
{
    public class ValidacaoStringTest
    {
        private ValidacoesString _valid;
        public ValidacaoStringTest()
        {
            _valid =new ValidacoesString();
        }
         public static IEnumerable<object[]> Teste1 =>
        new List<object[]>
        {
        new object[]
        {
            new List<string>{"Matrix" }, //entrada
            new List<int>{6} //esperado
        }};
        [Theory]
        [MemberData(nameof(Teste1))]
        public void DeveRetornar6QuantidadeCaracteresDaPalavraMatrix(List<string> en, List<int> ex)
        {
            int saida = _valid.RetornarQuantidadeCaracteres(en[0]);

            Assert.Equal(ex[0], saida);
        }
        
        public static IEnumerable<object[]> Teste2 =>
        new List<object[]>
        {
        new object[]
        {
            new List<string>{"Esse é um texto qualquer" }, //entrada
            new List<string>{"qualquer"} //esperado
        }};
        [Theory]
        [MemberData(nameof(Teste2))]
        public void DeveContemAPalavraQualquerNoTexto(List<string> en, List<string> ex)
        {
            bool saida = _valid.ContemCaractere(en[0], ex[0]);

            Assert.True(saida);
        }
        
        public static IEnumerable<object[]> Teste3 =>
        new List<object[]>
        {
        new object[]
        {
            new List<string>{"Esse é um texto qualquer" }, //entrada
            new List<string>{"teste"} //esperado
        }};
        [Theory]
        [MemberData(nameof(Teste3))]
        public void NaoDeveConterAPalavraTesteNoTexto(List<string> en, List<string> ex)
        {
            bool saida = _valid.ContemCaractere(en[0], ex[0]);

            Assert.False(saida);
        }
        
        public static IEnumerable<object[]> Teste4 =>
        new List<object[]>
        {
        new object[]
        {
            new List<string>{"Começo, meio e fim do texto procurado" }, //entrada
            new List<string>{"procurado"} //esperado
        }};
        [Theory]
        [MemberData(nameof(Teste4))]
        public void TextoDeveTerminarComAPalavraProcurado(List<string>en,List<string>ex)
        {
            bool saida =_valid.TextoTerminaCom(en[0],ex[0]);

            Assert.True(saida);
        }
    }
}