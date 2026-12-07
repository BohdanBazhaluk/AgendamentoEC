using System;
using System.Data;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesExames
    {
        private static readonly DateTime UltimoDiaDaLicenca = DataDasLicencas.AddYears(2).AddHours(10);

        public static void Correr()
        {
            Program.Grupo("Exames");
            Program.Teste("Exame até ao último dia da licença é marcado", ExameDentroDaValidade);
            Program.Teste("Com a licença expirada não se marcam exames", ExameComLicencaExpirada);
            Program.Teste("O exame tem de ser de uma categoria da inscrição", ExameDeOutraCategoria);
            Program.Teste("Inscrição cancelada não marca exames", ExameDeInscricaoCancelada);
            Program.Teste("O resultado só aceita Pendente, Aprovado, Reprovado ou Faltou", ResultadoDoExame);
            Program.Teste("A taxa do IMT fica registada como paga", TaxaDoImt);
            Program.Teste("O exame precisa de um centro e de um tipo válido", CentroETipoDoExame);
            Program.Teste("Exame ou inscrição que não existem são recusados", RegistosQueNaoExistem);
            Program.Teste("Não se marcam exames em datas passadas", ExameNoPassado);
            Program.Teste("Não há dois exames pendentes do mesmo tipo e categoria", ExamePendenteRepetido);
        }

        private static int MarcarExameDaJoana()
        {
            return ExameServico.Marcar(Joana, CategoriaB, "Teorico", UltimoDiaDaLicenca, "IMT Aveiro", false);
        }

        private static DataRow ExameDaJoana()
        {
            return ExameServico.ListarDaInscricao(Joana).Rows[0];
        }

        private static void ExameDentroDaValidade()
        {
            MarcarExameDaJoana();

            Verificar.Igual(1, ExameServico.ListarDaInscricao(Joana).Rows.Count);
        }

        private static void ExameComLicencaExpirada()
        {
            Verificar.Recusa("A licença de aprendizagem expira", () =>
                ExameServico.Marcar(Joana, CategoriaB, "Teorico", UltimoDiaDaLicenca.AddDays(1), "IMT Aveiro", false));
        }

        private static void ExameDeOutraCategoria()
        {
            Verificar.Recusa("categoria da inscrição", () =>
                ExameServico.Marcar(Joana, CategoriaA1, "Pratico", UltimoDiaDaLicenca, "IMT Aveiro", false));
        }

        private static void ExameDeInscricaoCancelada()
        {
            Verificar.Recusa("não está ativa", () =>
                ExameServico.Marcar(PedroCancelado, CategoriaB, "Teorico", UltimoDiaDaLicenca, "IMT Aveiro", false));
        }

        private static void ResultadoDoExame()
        {
            int exame = MarcarExameDaJoana();
            Verificar.Igual("Pendente", Convert.ToString(ExameDaJoana()["resultado"]));

            Verificar.Recusa("Pendente, Aprovado, Reprovado ou Faltou", () => ExameServico.RegistarResultado(exame, "Passou"));

            ExameServico.RegistarResultado(exame, "Aprovado");
            Verificar.Igual("Aprovado", Convert.ToString(ExameDaJoana()["resultado"]));
        }

        private static void CentroETipoDoExame()
        {
            Verificar.Recusa("centro de exame", () =>
                ExameServico.Marcar(Joana, CategoriaB, "Teorico", UltimoDiaDaLicenca, "  ", false));
            Verificar.Recusa("tipo de exame", () =>
                ExameServico.Marcar(Joana, CategoriaB, "Oral", UltimoDiaDaLicenca, "IMT Aveiro", false));
        }

        private static void RegistosQueNaoExistem()
        {
            Verificar.Recusa("A inscrição não existe", () =>
                ExameServico.Marcar(IdQueNaoExiste, CategoriaB, "Teorico", UltimoDiaDaLicenca, "IMT Aveiro", false));
            Verificar.Recusa("O exame não existe", () => ExameServico.RegistarResultado(IdQueNaoExiste, "Aprovado"));
        }

        private static void ExameNoPassado()
        {
            Verificar.Recusa("data futura", () =>
                ExameServico.Marcar(Joana, CategoriaB, "Teorico", Ontem.AddHours(10), "IMT Aveiro", false));
        }

        private static void ExamePendenteRepetido()
        {
            int exame = MarcarExameDaJoana();

            Verificar.Recusa("ainda pendente", () => MarcarExameDaJoana());
            ExameServico.Marcar(Joana, CategoriaB, "Pratico", UltimoDiaDaLicenca, "IMT Aveiro", false);

            ExameServico.RegistarResultado(exame, "Reprovado");
            MarcarExameDaJoana();
            Verificar.Recusa("ainda pendente", () => ExameServico.RegistarResultado(exame, "Pendente"));
        }

        private static void TaxaDoImt()
        {
            int exame = MarcarExameDaJoana();
            Verificar.Igual(false, Convert.ToBoolean(ExameDaJoana()["taxa_imt_paga"]));

            ExameServico.RegistarTaxaPaga(exame);
            Verificar.Igual(true, Convert.ToBoolean(ExameDaJoana()["taxa_imt_paga"]));
        }
    }
}
