using System;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesInscricoes
    {
        private static readonly DateTime DataLicenca = new DateTime(2026, 5, 20);

        public static void Correr()
        {
            Program.Grupo("Inscrições");
            Program.Teste("Inscrever cria a inscrição, as categorias do pacote e o primeiro pagamento", InscricaoCompleta);
            Program.Teste("A licença de aprendizagem vale 2 anos", ValidadeDaLicenca);
            Program.Teste("Inscrição sem um primeiro pagamento válido não fica gravada", SemPrimeiroPagamento);
            Program.Teste("O primeiro pagamento não pode ultrapassar o preço do pacote", PrimeiroPagamentoAMais);
            Program.Teste("O número da licença não se repete", LicencaRepetida);
            Program.Teste("O número da licença é obrigatório", SemLicenca);
            Program.Teste("O estado da inscrição só aceita Ativa, Concluida ou Cancelada", EstadoDaInscricao);
            Program.Teste("O aluno não tem duas inscrições ativas no mesmo pacote", InscricaoAtivaRepetida);
            Program.Teste("Não se inscreve num pacote sem categorias", PacoteSemCategoria);
            Program.Teste("Inscrição com aulas por dar não é fechada nem cancelada", InscricaoComAulasPorDar);
        }

        private static void InscricaoCompleta()
        {
            int id = InscricaoServico.Inscrever(AlunaJoana, PacoteBA1, "LA-2026-0100", DataLicenca, 100m, "MBWay", "Pago");

            Verificar.Igual(2, Contar(
                "SELECT COUNT(*) FROM Inscricao_Categoria WHERE id_inscricao = @id", Ligacao.Parametro("@id", id)));
            Verificar.Igual(1, Contar(
                "SELECT COUNT(*) FROM Pagamento WHERE id_inscricao = @id", Ligacao.Parametro("@id", id)));
        }

        private static void ValidadeDaLicenca()
        {
            int id = InscricaoServico.Inscrever(AlunaJoana, PacoteA1, "LA-2026-0100", DataLicenca, 100m, "MBWay", "Pago");

            Verificar.Igual(new DateTime(2028, 5, 20), InscricaoServico.Obter(id).ValidadeLicenca);
        }

        private static void SemPrimeiroPagamento()
        {
            Verificar.Recusa("maior do que zero", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteA1, "LA-2026-0100", DataLicenca, 0m, "MBWay", "Pago"));

            Verificar.Igual(0, Contar("SELECT COUNT(*) FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-2026-0100'"));
        }

        private static void PrimeiroPagamentoAMais()
        {
            Verificar.Recusa("ultrapassa o preço do pacote", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteA1, "LA-2026-0100", DataLicenca, 600.01m, "MBWay", "Pago"));
        }

        private static void LicencaRepetida()
        {
            Verificar.Recusa("número de licença", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteA1, LicencaDaJoana, DataLicenca, 100m, "MBWay", "Pago"));
        }

        private static void SemLicenca()
        {
            Verificar.Recusa("número da licença", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteA1, "  ", DataLicenca, 100m, "MBWay", "Pago"));
        }

        private static void InscricaoAtivaRepetida()
        {
            Verificar.Recusa("inscrição ativa neste pacote", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteB, "LA-2026-0100", DataLicenca, 100m, "MBWay", "Pago"));

            InscricaoServico.AlterarEstado(Joana, "Cancelada");
            int nova = InscricaoServico.Inscrever(AlunaJoana, PacoteB, "LA-2026-0100", DataLicenca, 100m, "MBWay", "Pago");

            Verificar.Recusa("inscrição ativa neste pacote", () => InscricaoServico.AlterarEstado(Joana, "Ativa"));
            Verificar.Igual("Ativa", InscricaoServico.Obter(nova).Estado);
        }

        private static void PacoteSemCategoria()
        {
            Verificar.Recusa("não tem categorias", () =>
                InscricaoServico.Inscrever(AlunaJoana, PacoteSemCategorias, "LA-2026-0100", DataLicenca, 50m, "MBWay", "Pago"));

            Verificar.Igual(0, Contar("SELECT COUNT(*) FROM Inscricao WHERE num_licenca_aprendizagem = 'LA-2026-0100'"));
        }

        private static void InscricaoComAulasPorDar()
        {
            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Clio, Bloco9h, Terca, Joana);

            Verificar.Recusa("aulas marcadas", () => InscricaoServico.AlterarEstado(Joana, "Cancelada"));
            Verificar.Recusa("A inscrição não existe", () => InscricaoServico.AlterarEstado(IdQueNaoExiste, "Cancelada"));

            AgendamentoServico.CancelarAula(aula);
            InscricaoServico.AlterarEstado(Joana, "Cancelada");
            Verificar.Igual("Cancelada", InscricaoServico.Obter(Joana).Estado);
        }

        private static void EstadoDaInscricao()
        {
            Verificar.Recusa("estado da inscrição", () => InscricaoServico.AlterarEstado(Joana, "Suspensa"));

            InscricaoServico.AlterarEstado(Joana, "Concluida");
            Verificar.Igual("Concluida", InscricaoServico.Obter(Joana).Estado);
        }
    }
}
