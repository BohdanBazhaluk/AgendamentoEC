using System.Data;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;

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
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
                if (inscricao == null)
                    throw new RegraNegocioException("A inscrição não existe.");

                int idPagamento = Registar(bd, inscricao, valor, metodo, estado);

                bd.Confirmar();
                return idPagamento;
            }
        }

        internal static int Registar(Ligacao bd, Inscricao inscricao, decimal valor, string metodo, string estado)
        {
            if (valor <= 0)
                throw new RegraNegocioException("O valor do pagamento tem de ser maior do que zero.");
            if (estado != EstadoPagamento.Pago && estado != EstadoPagamento.Pendente)
                throw new RegraNegocioException("Um pagamento novo fica Pago ou Pendente.");
            if (estado == EstadoPagamento.Pago)
                ValidarTotal(bd, inscricao, valor);

            int idPagamento = PagamentoDados.Inserir(bd, inscricao.Id, valor, metodo, estado);
            AuditoriaServico.Registar(bd, "Registar pagamento", "Pagamento", idPagamento,
                valor.ToString("N2") + " €, " + estado + ", inscrição " + inscricao.Id);
            return idPagamento;
        }

        public static void MarcarComoPago(int idPagamento)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Pagamento pagamento = Obter(bd, idPagamento);
                if (pagamento.Estado != EstadoPagamento.Pendente)
                    throw new RegraNegocioException("Só um pagamento pendente pode passar a pago.");

                ValidarTotal(bd, InscricaoDados.Obter(bd, pagamento.IdInscricao), pagamento.Valor);
                PagamentoDados.AlterarEstado(bd, idPagamento, EstadoPagamento.Pago);
                AuditoriaServico.Registar(bd, "Confirmar pagamento", "Pagamento", idPagamento, null);

                bd.Confirmar();
            }
        }

        public static void Anular(int idPagamento)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Pagamento pagamento = Obter(bd, idPagamento);
                if (pagamento.Estado == EstadoPagamento.Anulado)
                    throw new RegraNegocioException("O pagamento já está anulado.");

                PagamentoDados.AlterarEstado(bd, idPagamento, EstadoPagamento.Anulado);
                AuditoriaServico.Registar(bd, "Anular pagamento", "Pagamento", idPagamento,
                    "estava " + pagamento.Estado);

                bd.Confirmar();
            }
        }

        private static Pagamento Obter(Ligacao bd, int idPagamento)
        {
            Pagamento pagamento = PagamentoDados.Obter(bd, idPagamento);
            if (pagamento == null)
                throw new RegraNegocioException("O pagamento não existe.");
            return pagamento;
        }

        private static void ValidarTotal(Ligacao bd, Inscricao inscricao, decimal valor)
        {
            decimal emFalta = inscricao.PrecoPacote - PagamentoDados.TotalPago(bd, inscricao.Id);
            if (valor > emFalta)
                throw new RegraNegocioException(
                    "O pagamento ultrapassa o preço do pacote. Faltam pagar " + emFalta.ToString("N2") + " €.");
        }
    }
}
