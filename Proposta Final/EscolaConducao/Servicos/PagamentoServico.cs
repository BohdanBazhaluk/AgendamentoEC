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
                return PagamentoDados.ListarDaInscricao(bd, idInscricao);
            }
        }

        public static decimal TotalPago(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                return PagamentoDados.TotalPago(bd, idInscricao);
            }
        }

        public static int Registar(int idInscricao, decimal valor, string metodo, string estado)
        {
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

            return PagamentoDados.Inserir(bd, inscricao.Id, valor, metodo, estado);
        }

        public static void MarcarComoPago(int idPagamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Pagamento pagamento = Obter(bd, idPagamento);
                if (pagamento.Estado != EstadoPagamento.Pendente)
                    throw new RegraNegocioException("Só um pagamento pendente pode passar a pago.");

                ValidarTotal(bd, InscricaoDados.Obter(bd, pagamento.IdInscricao), pagamento.Valor);
                PagamentoDados.AlterarEstado(bd, idPagamento, EstadoPagamento.Pago);

                bd.Confirmar();
            }
        }

        public static void Anular(int idPagamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Pagamento pagamento = Obter(bd, idPagamento);
                if (pagamento.Estado == EstadoPagamento.Anulado)
                    throw new RegraNegocioException("O pagamento já está anulado.");

                PagamentoDados.AlterarEstado(bd, idPagamento, EstadoPagamento.Anulado);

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
