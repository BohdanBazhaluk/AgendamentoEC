using System;
using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class AgendamentoServico
    {
        public static DataTable ListarDoDia(DateTime data)
        {
            return ListarEntre(data, data);
        }

        public static DataTable ListarEntre(DateTime inicio, DateTime fim)
        {
            int? idAluno = Sessao.IdAlunoDoCliente;

            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.ListarEntre(bd, inicio.Date, fim.Date, idAluno);
            }
        }

        public static DataTable ListarAlunos(int idAgendamento)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.ListarAlunos(bd, idAgendamento);
            }
        }

        public static int MarcarAula(string tipoAula, int idCategoria, int idInstrutor, int? idVeiculo,
            int idBloco, DateTime data, int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.Marcar(bd, tipoAula, idCategoria, idInstrutor, idVeiculo, idBloco, data.Date, idInscricao);
            }
        }

        public static void AdicionarAluno(int idAgendamento, int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                AgendamentoDados.JuntarAluno(bd, idAgendamento, idInscricao);
            }
        }

        public static void RemoverAluno(int idAgendamento, int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                AgendamentoDados.RetirarAluno(bd, idAgendamento, idInscricao);
            }
        }

        public static void CancelarAula(int idAgendamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                AgendamentoDados.Cancelar(bd, idAgendamento);
            }
        }

        public static void DesmarcarAluno(int idAgendamento, int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                AgendamentoDados.Desmarcar(bd, idAgendamento, idInscricao);
            }
        }
    }
}
