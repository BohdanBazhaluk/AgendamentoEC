using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesAulas
    {
        public static void Correr()
        {
            Program.Grupo("Realização de aulas");
            Program.Teste("A presença e a nota ficam registadas por aluno", PresencaPorAluno);
            Program.Teste("A presença de um aluno só se regista uma vez por aula", PresencaRepetida);
            Program.Teste("Só se regista a presença de quem está na aula", PresencaDeQuemNaoEsta);
            Program.Teste("Não se regista presença numa aula cancelada", PresencaEmAulaCancelada);
            Program.Teste("Não se regista presença numa aula que não existe", PresencaEmAulaQueNaoExiste);
            Program.Teste("A presença só pode ser Presente ou Faltou", PresencaInvalida);
            Program.Teste("A nota vai de 1 a 5 e quem faltou não tem nota", NotaInvalida);
            Program.Teste("Aula com presenças não pode ser cancelada nem perder esse aluno", AulaRealizadaFicaFechada);
            Program.Teste("Não se regista presença antes do dia da aula", PresencaAntesDaAula);
        }

        private static int AulaDeMotaComDoisAlunos()
        {
            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco9h, Terca, Rui);
            AgendamentoServico.AdicionarAluno(aula, Tiago);
            return aula;
        }

        private static void PresencaPorAluno()
        {
            int aula = AulaDeMotaComDoisAlunos();

            AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 4, "Boa evolução nas curvas");
            AulaServico.RegistarPresenca(aula, Tiago, Presenca.Faltou, null, null);

            Verificar.Igual(1, Contar(@"
                SELECT COUNT(*) FROM Aula_Realizada
                WHERE id_agendamento = @aula AND id_inscricao = @aluno AND presenca = 'Presente' AND nota_instrutor = 4",
                Ligacao.Parametro("@aula", aula), Ligacao.Parametro("@aluno", Rui)));
            Verificar.Igual(1, Contar(@"
                SELECT COUNT(*) FROM Aula_Realizada
                WHERE id_agendamento = @aula AND id_inscricao = @aluno AND presenca = 'Faltou' AND nota_instrutor IS NULL",
                Ligacao.Parametro("@aula", aula), Ligacao.Parametro("@aluno", Tiago)));
        }

        private static void PresencaRepetida()
        {
            int aula = AulaDeMotaComDoisAlunos();
            AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 4, null);

            Verificar.Recusa("já foi registada", () =>
                AulaServico.RegistarPresenca(aula, Rui, Presenca.Faltou, null, null));
        }

        private static void PresencaDeQuemNaoEsta()
        {
            int aula = AulaDeMotaComDoisAlunos();

            Verificar.Recusa("não está nesta aula", () =>
                AulaServico.RegistarPresenca(aula, Ines, Presenca.Presente, 3, null));
        }

        private static void PresencaEmAulaCancelada()
        {
            int aula = AulaDeMotaComDoisAlunos();
            AgendamentoServico.CancelarAula(aula);

            Verificar.Recusa("aula cancelada", () =>
                AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 4, null));
        }

        private static void PresencaEmAulaQueNaoExiste()
        {
            Verificar.Recusa("A aula não existe", () =>
                AulaServico.RegistarPresenca(IdQueNaoExiste, Rui, Presenca.Presente, 4, null));
        }

        private static void PresencaInvalida()
        {
            int aula = AulaDeMotaComDoisAlunos();

            Verificar.Recusa("Presente ou Faltou", () => AulaServico.RegistarPresenca(aula, Rui, "Atrasado", null, null));
        }

        private static void NotaInvalida()
        {
            int aula = AulaDeMotaComDoisAlunos();

            Verificar.Recusa("1 a 5", () => AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 6, null));
            Verificar.Recusa("1 a 5", () => AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 0, null));
            Verificar.Recusa("não tem nota", () => AulaServico.RegistarPresenca(aula, Rui, Presenca.Faltou, 3, null));
        }

        private static void PresencaAntesDaAula()
        {
            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco9h, TercaSeguinte, Rui);

            Verificar.Recusa("ainda não aconteceu", () =>
                AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 4, null));

            Relogio.Agora = () => TercaSeguinte;
            AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 4, null);
        }

        private static void AulaRealizadaFicaFechada()
        {
            int aula = AulaDeMotaComDoisAlunos();
            AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 5, null);

            Verificar.Recusa("presenças registadas", () => AgendamentoServico.CancelarAula(aula));
            Verificar.Recusa("já foi registada", () => AgendamentoServico.RemoverAluno(aula, Rui));
        }
    }
}
