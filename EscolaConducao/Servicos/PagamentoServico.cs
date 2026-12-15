using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class PagamentoServico
    {
        public static DataTable ListarDaInscricao(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                Sessao.ExigirInscricao(bd, idInscricao);
                return PagamentoDados.ListarDaInscricao(bd, idInscricao, Sessao.IdAlunoDoCliente);
            }
        }

        public static decimal TotalPago(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                Sessao.ExigirInscricao(bd, idInscricao);
                return PagamentoDados.TotalPago(bd, idInscricao);
            }
        }

        public static int Registar(int idInscricao, decimal valor, string metodo, string estado)
        {
            using (Ligacao bd = new Ligacao())
            {
                return PagamentoDados.Registar(bd, idInscricao, valor, metodo, estado);
            }
        }

        public static void MarcarComoPago(int idPagamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                PagamentoDados.Confirmar(bd, idPagamento);
            }
        }

        public static void Anular(int idPagamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                PagamentoDados.Anular(bd, idPagamento);
            }
        }
    }
}
