using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesAgendamentos
    {
        public static void Correr()
        {
            Program.Grupo("Marcação de aulas");
            Program.Teste("Aula prática válida fica marcada com o aluno", AulaPraticaValida);
            Program.Teste("Aula teórica não usa veículo", TeoricaComVeiculo);
            Program.Teste("Aula prática precisa de veículo", PraticaSemVeiculo);
            Program.Teste("O veículo tem de ser da categoria da aula", VeiculoDeOutraCategoria);
            Program.Teste("Veículo em manutenção não é marcado", VeiculoEmManutencao);
            Program.Teste("O instrutor só dá aulas quando tem disponibilidade", InstrutorSemDisponibilidade);
            Program.Teste("Instrutor com a carteira profissional caducada não dá aulas", CarteiraCaducada);
            Program.Teste("O instrutor não tem duas aulas no mesmo dia e bloco", InstrutorOcupado);
            Program.Teste("O veículo não tem duas aulas no mesmo dia e bloco", VeiculoOcupado);
            Program.Teste("Cancelar uma aula liberta o instrutor e o veículo", CancelarLibertaOBloco);
            Program.Teste("Uma aula só se cancela uma vez", CancelarDuasVezes);
            Program.Teste("Uma marcação recusada não deixa nada gravado", MarcacaoRecusadaNaoGrava);
            Program.Teste("Aula, veículo ou inscrição que não existem são recusados", RegistosQueNaoExistem);
            Program.Teste("Não se marcam aulas em datas passadas", AulaNoPassado);
            Program.Teste("Instrutores e veículos ocupados não aparecem como livres", InstrutoresEVeiculosLivres);

            Program.Grupo("Alunos nas aulas");
            Program.Teste("O aluno só entra em aulas de uma categoria em que está inscrito", AlunoDeOutraCategoria);
            Program.Teste("Aluno com a inscrição cancelada não é marcado", InscricaoCancelada);
            Program.Teste("Aula prática de ligeiros (B) só leva um aluno", LimiteDeUmAlunoNoCarro);
            Program.Teste("Aula prática de mota (A1) leva dois alunos e recusa o terceiro", LimiteDeDoisAlunosNaMota);
            Program.Teste("Aula teórica não tem limite de alunos", TeoricaSemLimite);
            Program.Teste("O aluno não tem duas aulas no mesmo dia e bloco", AlunoOcupado);
            Program.Teste("O aluno não entra duas vezes na mesma aula", AlunoRepetido);
            Program.Teste("O aluno não passa das aulas a que o pacote dá direito", AulasDoPacote);
            Program.Teste("Uma aula cancelada não conta para as aulas do pacote", CanceladaNaoContaParaOPacote);
            Program.Teste("Uma aula cancelada não aceita alunos", AulaCanceladaNaoAceitaAlunos);
            Program.Teste("Uma aula não fica sem alunos", AulaNaoFicaSemAlunos);
            Program.Teste("Não se junta um aluno a uma aula que já passou", AlunoEmAulaQueJaPassou);
        }

        private static int MarcarAulaDeCarro(int idBloco, int idInscricao)
        {
            return AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Clio, idBloco, Terca, idInscricao);
        }

        private static int MarcarAulaDeMota(int idInscricao)
        {
            return AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco9h, Terca, idInscricao);
        }

        private static int AlunosDaAula(int idAgendamento)
        {
            return Contar(
                "SELECT COUNT(*) FROM Agendamento_Inscricao WHERE id_agendamento = @id",
                Ligacao.Parametro("@id", idAgendamento));
        }

        private static void AulaPraticaValida()
        {
            int aula = MarcarAulaDeCarro(Bloco9h, Joana);

            Verificar.Igual(1, AlunosDaAula(aula));
        }

        private static void TeoricaComVeiculo()
        {
            Verificar.Recusa("não usa veículo", () =>
                AgendamentoServico.MarcarAula(TipoAula.Teorica, CategoriaB, Carlos, Clio, Bloco9h, Terca, Joana));
        }

        private static void PraticaSemVeiculo()
        {
            Verificar.Recusa("precisa de um veículo", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, null, Bloco9h, Terca, Joana));
        }

        private static void VeiculoDeOutraCategoria()
        {
            Verificar.Recusa("não é da categoria", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Mota, Bloco9h, Terca, Joana));
        }

        private static void VeiculoEmManutencao()
        {
            Verificar.Recusa("não está ativo", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, CarroEmManutencao, Bloco9h, Terca, Joana));
        }

        private static void InstrutorSemDisponibilidade()
        {
            Verificar.Recusa("não tem disponibilidade", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Ana, Clio, Bloco9h, Segunda, Joana));
        }

        private static void CarteiraCaducada()
        {
            Verificar.Recusa("carteira profissional", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Ana, Clio, Bloco9h, TercaDepoisDaCarteiraDaAna, Joana));
        }

        private static void InstrutorOcupado()
        {
            MarcarAulaDeCarro(Bloco9h, Joana);

            Verificar.Recusa("instrutor já tem uma aula", () => MarcarAulaDeMota(Rui));
        }

        private static void VeiculoOcupado()
        {
            MarcarAulaDeCarro(Bloco9h, Joana);

            Verificar.Recusa("veículo já está ocupado", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Ana, Clio, Bloco9h, Terca, Bruno));
        }

        private static void CancelarLibertaOBloco()
        {
            int aula = MarcarAulaDeCarro(Bloco9h, Joana);
            AgendamentoServico.CancelarAula(aula);

            MarcarAulaDeCarro(Bloco9h, Bruno);
        }

        private static void CancelarDuasVezes()
        {
            int aula = MarcarAulaDeCarro(Bloco9h, Joana);
            AgendamentoServico.CancelarAula(aula);

            Verificar.Recusa("já está cancelada", () => AgendamentoServico.CancelarAula(aula));
        }

        private static void RegistosQueNaoExistem()
        {
            Verificar.Recusa("A aula não existe", () => AgendamentoServico.CancelarAula(IdQueNaoExiste));
            Verificar.Recusa("O veículo não existe", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, IdQueNaoExiste, Bloco9h, Terca, Joana));
            Verificar.Recusa("A inscrição não existe", () => MarcarAulaDeCarro(Bloco9h, IdQueNaoExiste));
        }

        private static void InstrutoresEVeiculosLivres()
        {
            MarcarAulaDeCarro(Bloco9h, Joana);

            Verificar.Igual(0, LivresNoBloco(Bloco9h, "Carlos Gomes"));
            Verificar.Igual(1, LivresNoBloco(Bloco9h, "Ana Lopes"));
            Verificar.Igual(1, LivresNoBloco(Bloco10h, "Carlos Gomes"));
            Verificar.Igual(0, CatalogoServico.InstrutoresLivres(TercaDepoisDaCarteiraDaAna).Select("nome = 'Ana Lopes'").Length);

            Verificar.Igual(0, CatalogoServico.VeiculosLivres(CategoriaB, Terca, Bloco9h).Rows.Count);
            Verificar.Igual(1, CatalogoServico.VeiculosLivres(CategoriaB, Terca, Bloco10h).Rows.Count);
        }

        private static int LivresNoBloco(int idBloco, string instrutor)
        {
            return CatalogoServico.InstrutoresLivres(Terca).Select("id_bloco = " + idBloco + " AND nome = '" + instrutor + "'").Length;
        }

        private static void AulaNoPassado()
        {
            Verificar.Recusa("datas passadas", () =>
                AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Clio, Bloco9h, Ontem, Joana));

            MarcarAulaDeCarro(Bloco9h, Joana);
        }

        private static void AlunoEmAulaQueJaPassou()
        {
            int aula = MarcarAulaDeMota(Rui);
            Relogio.Agora = () => TercaSeguinte;

            Verificar.Recusa("já passou", () => AgendamentoServico.AdicionarAluno(aula, Tiago));
        }

        private static void MarcacaoRecusadaNaoGrava()
        {
            Verificar.Recusa("não está inscrito na categoria", () => MarcarAulaDeMota(Joana));

            Verificar.Igual(0, Contar("SELECT COUNT(*) FROM Agendamento_Aula"));
        }

        private static void AlunoDeOutraCategoria()
        {
            int aula = MarcarAulaDeMota(Rui);

            Verificar.Recusa("não está inscrito na categoria", () => AgendamentoServico.AdicionarAluno(aula, Joana));
        }

        private static void InscricaoCancelada()
        {
            Verificar.Recusa("não está ativa", () => MarcarAulaDeCarro(Bloco9h, PedroCancelado));
        }

        private static void LimiteDeUmAlunoNoCarro()
        {
            int aula = MarcarAulaDeCarro(Bloco9h, Joana);

            Verificar.Recusa("máximo de alunos", () => AgendamentoServico.AdicionarAluno(aula, Bruno));
        }

        private static void LimiteDeDoisAlunosNaMota()
        {
            int aula = MarcarAulaDeMota(Rui);
            AgendamentoServico.AdicionarAluno(aula, Tiago);

            Verificar.Recusa("máximo de alunos", () => AgendamentoServico.AdicionarAluno(aula, Ines));
            Verificar.Igual(2, AlunosDaAula(aula));
        }

        private static void TeoricaSemLimite()
        {
            int aula = AgendamentoServico.MarcarAula(TipoAula.Teorica, CategoriaA1, Carlos, null, Bloco9h, Terca, Rui);
            AgendamentoServico.AdicionarAluno(aula, Tiago);
            AgendamentoServico.AdicionarAluno(aula, Ines);
            AgendamentoServico.AdicionarAluno(aula, Marta);

            Verificar.Igual(4, AlunosDaAula(aula));
        }

        private static void AlunoOcupado()
        {
            MarcarAulaDeCarro(Bloco9h, Joana);
            int teorica = AgendamentoServico.MarcarAula(TipoAula.Teorica, CategoriaB, Ana, null, Bloco9h, Terca, Bruno);

            Verificar.Recusa("outra aula marcada", () => AgendamentoServico.AdicionarAluno(teorica, Joana));
        }

        private static void AlunoRepetido()
        {
            int aula = MarcarAulaDeMota(Rui);

            Verificar.Recusa("já está nesta aula", () => AgendamentoServico.AdicionarAluno(aula, Rui));
        }

        private static void AulasDoPacote()
        {
            MarcarAulaDeCarro(Bloco9h, Sara);
            MarcarAulaDeCarro(Bloco10h, Sara);

            Verificar.Recusa("a que o pacote dá direito", () => MarcarAulaDeCarro(Bloco11h, Sara));
        }

        private static void CanceladaNaoContaParaOPacote()
        {
            MarcarAulaDeCarro(Bloco9h, Sara);
            int segunda = MarcarAulaDeCarro(Bloco10h, Sara);
            AgendamentoServico.CancelarAula(segunda);

            MarcarAulaDeCarro(Bloco11h, Sara);
        }

        private static void AulaCanceladaNaoAceitaAlunos()
        {
            int aula = MarcarAulaDeMota(Rui);
            AgendamentoServico.CancelarAula(aula);

            Verificar.Recusa("está cancelada", () => AgendamentoServico.AdicionarAluno(aula, Tiago));
        }

        private static void AulaNaoFicaSemAlunos()
        {
            int aula = MarcarAulaDeMota(Rui);
            Verificar.Recusa("não está nesta aula", () => AgendamentoServico.RemoverAluno(aula, Tiago));
            Verificar.Recusa("pelo menos um aluno", () => AgendamentoServico.RemoverAluno(aula, Rui));

            AgendamentoServico.AdicionarAluno(aula, Tiago);
            AgendamentoServico.RemoverAluno(aula, Rui);
            Verificar.Igual(1, AlunosDaAula(aula));
        }
    }
}
