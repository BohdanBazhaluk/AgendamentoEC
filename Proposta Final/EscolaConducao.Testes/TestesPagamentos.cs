using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesPagamentos
    {
        private const decimal EmFalta = PrecoDoPacoteB - PagoPelaJoana;

        public static void Correr()
        {
            Program.Grupo("Pagamentos");
            Program.Teste("Pagamento dentro do preço do pacote é aceite", PagamentoDentroDoPreco);
            Program.Teste("A soma dos pagamentos pagos não ultrapassa o preço do pacote", PagamentoAMais);
            Program.Teste("Pode pagar-se exatamente o que falta", PagamentoDoQueFalta);
            Program.Teste("Um pagamento pendente só conta quando passa a pago", PendentePassaAPago);
            Program.Teste("Um pagamento anulado deixa de contar", AnuladoNaoConta);
            Program.Teste("O valor do pagamento tem de ser positivo", ValorInvalido);
            Program.Teste("Só um pagamento pendente passa a pago", SoPendentePassaAPago);
            Program.Teste("Um pagamento novo fica Pago ou Pendente", EstadoDoPagamentoNovo);
            Program.Teste("Um pagamento só se anula uma vez", AnularDuasVezes);
            Program.Teste("Pagamento ou inscrição que não existem são recusados", RegistosQueNaoExistem);
        }

        private static void PagamentoDentroDoPreco()
        {
            PagamentoServico.Registar(Joana, 200m, "Multibanco", "Pago");

            Verificar.Igual(PagoPelaJoana + 200m, PagamentoServico.TotalPago(Joana));
        }

        private static void PagamentoAMais()
        {
            Verificar.Recusa("ultrapassa o preço do pacote", () =>
                PagamentoServico.Registar(Joana, EmFalta + 0.01m, "Multibanco", "Pago"));

            Verificar.Igual(PagoPelaJoana, PagamentoServico.TotalPago(Joana));
        }

        private static void PagamentoDoQueFalta()
        {
            PagamentoServico.Registar(Joana, EmFalta, "Multibanco", "Pago");

            Verificar.Igual(PrecoDoPacoteB, PagamentoServico.TotalPago(Joana));
        }

        private static void PendentePassaAPago()
        {
            int grande = PagamentoServico.Registar(Joana, 800m, "Transferencia", "Pendente");
            int pequeno = PagamentoServico.Registar(Joana, 100m, "Transferencia", "Pendente");
            Verificar.Igual(PagoPelaJoana, PagamentoServico.TotalPago(Joana));

            Verificar.Recusa("ultrapassa o preço do pacote", () => PagamentoServico.MarcarComoPago(grande));

            PagamentoServico.MarcarComoPago(pequeno);
            Verificar.Igual(PagoPelaJoana + 100m, PagamentoServico.TotalPago(Joana));
        }

        private static void AnuladoNaoConta()
        {
            int pagamento = PagamentoServico.Registar(Joana, EmFalta, "Dinheiro", "Pago");
            PagamentoServico.Anular(pagamento);

            PagamentoServico.Registar(Joana, EmFalta, "Dinheiro", "Pago");
            Verificar.Igual(PrecoDoPacoteB, PagamentoServico.TotalPago(Joana));
        }

        private static void ValorInvalido()
        {
            Verificar.Recusa("maior do que zero", () => PagamentoServico.Registar(Joana, 0m, "Dinheiro", "Pago"));
            Verificar.Recusa("maior do que zero", () => PagamentoServico.Registar(Joana, -5m, "Dinheiro", "Pendente"));
        }

        private static void SoPendentePassaAPago()
        {
            int pagamento = PagamentoServico.Registar(Joana, 100m, "Dinheiro", "Pago");

            Verificar.Recusa("Só um pagamento pendente", () => PagamentoServico.MarcarComoPago(pagamento));
        }

        private static void EstadoDoPagamentoNovo()
        {
            Verificar.Recusa("Pago ou Pendente", () => PagamentoServico.Registar(Joana, 100m, "Dinheiro", "Anulado"));
        }

        private static void AnularDuasVezes()
        {
            int pagamento = PagamentoServico.Registar(Joana, 100m, "Dinheiro", "Pago");
            PagamentoServico.Anular(pagamento);

            Verificar.Recusa("já está anulado", () => PagamentoServico.Anular(pagamento));
        }

        private static void RegistosQueNaoExistem()
        {
            Verificar.Recusa("A inscrição não existe", () => PagamentoServico.Registar(IdQueNaoExiste, 100m, "Dinheiro", "Pago"));
            Verificar.Recusa("O pagamento não existe", () => PagamentoServico.Anular(IdQueNaoExiste));
        }
    }
}
