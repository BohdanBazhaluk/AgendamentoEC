using System;
using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class ExameServico
    {
        public static DataTable ListarDaInscricao(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                Sessao.ExigirInscricao(bd, idInscricao);
                return ExameDados.ListarDaInscricao(bd, idInscricao, Sessao.IdAlunoDoCliente);
            }
        }

        public static int Marcar(int idInscricao, int idCategoria, string tipoExame, DateTime dataHora,
            string centroExame, bool taxaImtPaga)
        {
            using (Ligacao bd = new Ligacao())
            {
                return ExameDados.Marcar(bd, idInscricao, idCategoria, tipoExame, dataHora, centroExame, taxaImtPaga);
            }
        }

        public static void RegistarResultado(int idExame, string resultado)
        {
            using (Ligacao bd = new Ligacao())
            {
                ExameDados.RegistarResultado(bd, idExame, resultado);
            }
        }

        public static void RegistarTaxaPaga(int idExame)
        {
            using (Ligacao bd = new Ligacao())
            {
                ExameDados.RegistarTaxaPaga(bd, idExame);
            }
        }
    }
}
