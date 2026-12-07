using System;
using System.Configuration;
using EscolaConducao.Dados;

namespace EscolaConducao.Testes
{
    static class Program
    {
        private static int passaram;
        private static int falharam;

        static int Main()
        {
            Ligacao.TextoLigacao = ConfigurationManager.ConnectionStrings["AgendamentoEC_Testes"].ConnectionString;
            BaseDadosTestes.Criar();

            TestesAlunos.Correr();
            TestesInscricoes.Correr();
            TestesAgendamentos.Correr();
            TestesAulas.Correr();
            TestesPagamentos.Correr();
            TestesExames.Correr();
            TestesPerfis.Correr();
            TestesAuditoria.Correr();

            Console.WriteLine();
            Console.WriteLine((passaram + falharam) + " testes: " + passaram + " passaram, " + falharam + " falharam.");
            return falharam;
        }

        public static void Grupo(string titulo)
        {
            Console.WriteLine();
            Console.WriteLine(titulo);
        }

        public static void Teste(string nome, Action teste)
        {
            try
            {
                DadosBase.Repor();
                teste();
                passaram++;
                Console.WriteLine("  [OK]     " + nome);
            }
            catch (Exception ex)
            {
                falharam++;
                Console.WriteLine("  [FALHOU] " + nome);
                Console.WriteLine("           " + ex.Message);
            }
        }
    }
}
