using System;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;
using static EscolaConducao.Testes.DadosBase;

namespace EscolaConducao.Testes
{
    static class TestesPerfis
    {
        private const string SemPermissao = "Não tem permissão";
        private static readonly DateTime DataDoExame = new DateTime(2027, 3, 1, 10, 0, 0);

        public static void Correr()
        {
            Program.Grupo("Entrada na aplicação");
            Program.Teste("Com a palavra-passe certa a sessão fica com o perfil do utilizador", EntradaValida);
            Program.Teste("Palavra-passe errada ou utilizador desconhecido não entram", EntradaRecusada);
            Program.Teste("A palavra-passe fica guardada como hash com salt", PalavraPasseGuardadaComoHash);
            Program.Teste("Sem sessão iniciada nenhuma operação é aceite", SemSessao);
            Program.Teste("O funcionário define o acesso de um aluno e o aluno entra", DefinirAcesso);

            Program.Grupo("Perfil Cliente");
            Program.Teste("O cliente consulta as suas inscrições, pagamentos e exames", ClienteConsultaOQueESeu);
            Program.Teste("O cliente não lê dados de outro aluno", ClienteNaoLeDadosDeOutro);
            Program.Teste("O cliente não vê as listagens do funcionário", ClienteNaoVeListagensGerais);
            Program.Teste("O cliente não altera alunos, inscrições, pagamentos, exames nem presenças", ClienteNaoAltera);
            Program.Teste("O cliente marca e desmarca as suas próprias aulas", ClienteMarcaEDesmarca);
            Program.Teste("O cliente não marca nem desmarca aulas de outro aluno", ClienteNaoMexeNasAulasDeOutro);
            Program.Teste("No calendário o cliente só recebe as suas aulas", CalendarioDoCliente);
            Program.Teste("Desmarcar tira só o aluno quando há outro na aula", DesmarcarComOutroAluno);
            Program.Teste("Não se desmarca uma aula que já passou ou com presença registada", DesmarcarAulaFechada);
        }

        private static int MarcarAulaDeMota(int idInscricao, DateTime data)
        {
            return AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco9h, data, idInscricao);
        }

        private static string EstadoDaAula(int idAgendamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                return AgendamentoDados.Obter(bd, idAgendamento).Estado;
            }
        }

        private static void EntradaValida()
        {
            EntrarComo("joana");
            Verificar.Igual(Perfil.Cliente, Sessao.Atual.Perfil);
            Verificar.Igual(AlunaJoana, Sessao.Atual.IdAluno.Value);

            UtilizadorServico.Entrar("  Funcionario ", PalavraPasseDeTodos);
            Verificar.Igual(Perfil.Funcionario, Sessao.Atual.Perfil);
            Verificar.Igual(true, Sessao.Atual.IdAluno == null);

            UtilizadorServico.Sair();
            Verificar.Igual(true, Sessao.Atual == null);
        }

        private static void EntradaRecusada()
        {
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("joana", "Teste#2027"));
            Verificar.Igual(true, Sessao.Atual == null);

            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("ninguem", PalavraPasseDeTodos));
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("joana", null));
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("joana' OR '1'='1", PalavraPasseDeTodos));
            Verificar.Igual(true, Sessao.Atual == null);
        }

        private static void PalavraPasseGuardadaComoHash()
        {
            UtilizadorServico.DefinirAcessoDoAluno(AlunaJoana, "joana", PalavraPasseDeTodos);
            UtilizadorServico.DefinirAcessoDoAluno(AlunoRui, "rui", PalavraPasseDeTodos);

            Verificar.Igual(0, Contar(
                "SELECT COUNT(*) FROM Utilizador WHERE hash_password = @texto OR salt = @texto",
                Ligacao.Parametro("@texto", PalavraPasseDeTodos)));
            Verificar.Igual(2, Contar(
                "SELECT COUNT(DISTINCT hash_password) FROM Utilizador WHERE nome_utilizador IN ('joana', 'rui')"));
        }

        private static void SemSessao()
        {
            UtilizadorServico.Sair();

            Verificar.Recusa("Inicie sessão", () => AlunoServico.Listar());
            Verificar.Recusa("Inicie sessão", () => CatalogoServico.Categorias());
            Verificar.Recusa("Inicie sessão", () => CatalogoServico.Pacotes());
            Verificar.Recusa("Inicie sessão", () => CatalogoServico.Blocos());
            Verificar.Recusa("Inicie sessão", () => CatalogoServico.InstrutoresLivres(Terca));
            Verificar.Recusa("Inicie sessão", () => CatalogoServico.VeiculosLivres(CategoriaB, Terca, Bloco9h));
            Verificar.Recusa("Inicie sessão", () => InscricaoServico.ListarDoAluno(AlunaJoana));
            Verificar.Recusa("Inicie sessão", () => AgendamentoServico.ListarEntre(Terca, Terca));
            Verificar.Recusa("Inicie sessão", () => PagamentoServico.ListarDaInscricao(Joana));
            Verificar.Recusa("Inicie sessão", () => MarcarAulaDeMota(Rui, Terca));
        }

        private static void DefinirAcesso()
        {
            int idAluno = AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", null, new DateTime(2004, 5, 20));

            Verificar.Recusa("pelo menos 8 caracteres", () => UtilizadorServico.DefinirAcessoDoAluno(idAluno, "nuno", "curta"));
            Verificar.Recusa("nome de utilizador", () => UtilizadorServico.DefinirAcessoDoAluno(idAluno, "  ", "Nuno#2026"));
            Verificar.Recusa("Já existe um utilizador", () => UtilizadorServico.DefinirAcessoDoAluno(idAluno, "Joana", "Nuno#2026"));

            UtilizadorServico.DefinirAcessoDoAluno(idAluno, "Nuno", "Nuno#2026");
            Verificar.Igual("nuno", UtilizadorServico.NomeDoAluno(idAluno));

            UtilizadorServico.DefinirAcessoDoAluno(idAluno, "nuno.faria", "Nuno#2027");
            Verificar.Recusa("palavra-passe errados", () => UtilizadorServico.Entrar("nuno.faria", "Nuno#2026"));

            UtilizadorServico.Entrar("nuno.faria", "Nuno#2027");
            Verificar.Igual(idAluno, Sessao.Atual.IdAluno.Value);
        }

        private static void ClienteConsultaOQueESeu()
        {
            ExameServico.Marcar(Joana, CategoriaB, "Teorico", DataDoExame, "IMT Aveiro", false);
            EntrarComo("joana");

            Verificar.Igual(1, InscricaoServico.ListarDoAluno(AlunaJoana).Rows.Count);
            Verificar.Igual(PrecoDoPacoteB, InscricaoServico.Obter(Joana).PrecoPacote);
            Verificar.Igual(1, InscricaoServico.Categorias(Joana).Rows.Count);
            Verificar.Igual(1, PagamentoServico.ListarDaInscricao(Joana).Rows.Count);
            Verificar.Igual(PagoPelaJoana, PagamentoServico.TotalPago(Joana));
            Verificar.Igual(1, ExameServico.ListarDaInscricao(Joana).Rows.Count);
        }

        private static void ClienteNaoLeDadosDeOutro()
        {
            EntrarComo("joana");

            Verificar.Recusa(SemPermissao, () => InscricaoServico.ListarDoAluno(AlunoRui));
            Verificar.Recusa(SemPermissao, () => InscricaoServico.Obter(Rui));
            Verificar.Recusa(SemPermissao, () => InscricaoServico.Categorias(Rui));
            Verificar.Recusa(SemPermissao, () => PagamentoServico.ListarDaInscricao(Rui));
            Verificar.Recusa(SemPermissao, () => PagamentoServico.TotalPago(Rui));
            Verificar.Recusa(SemPermissao, () => ExameServico.ListarDaInscricao(Rui));
            Verificar.Recusa(SemPermissao, () => InscricaoServico.Obter(IdQueNaoExiste));
        }

        private static void ClienteNaoVeListagensGerais()
        {
            int aula = MarcarAulaDeMota(Rui, Terca);
            EntrarComo("joana");

            Verificar.Recusa(SemPermissao, () => AlunoServico.Listar());
            Verificar.Recusa(SemPermissao, () => InscricaoServico.Listar());
            Verificar.Recusa(SemPermissao, () => InscricaoServico.ListarAtivasDaCategoria(CategoriaB));
            Verificar.Recusa(SemPermissao, () => AgendamentoServico.ListarAlunos(aula));
            Verificar.Recusa(SemPermissao, () => CatalogoServico.Instrutores());
            Verificar.Recusa(SemPermissao, () => AuditoriaServico.Listar(Terca, Terca));
            Verificar.Recusa(SemPermissao, () => UtilizadorServico.NomeDoAluno(AlunoRui));
        }

        private static void ClienteNaoAltera()
        {
            int aula = MarcarAulaDeMota(Rui, Terca);
            int exame = ExameServico.Marcar(Joana, CategoriaB, "Teorico", DataDoExame, "IMT Aveiro", false);
            int pagamento = PagamentoServico.Registar(Joana, 100m, "MBWay", "Pendente");
            EntrarComo("joana");

            Verificar.Recusa(SemPermissao, () => AlunoServico.Criar("Nuno Faria", "299999999", "nuno@mail.pt", null, new DateTime(2004, 5, 20)));
            Verificar.Recusa(SemPermissao, () => AlunoServico.Atualizar(AlunaJoana, "Joana Silva", NifDaJoana, EmailDaJoana, null, new DateTime(2004, 5, 20)));
            Verificar.Recusa(SemPermissao, () => InscricaoServico.Inscrever(AlunaJoana, PacoteA1, "LA-2026-0100", DataDasLicencas, 100m, "MBWay", "Pago"));
            Verificar.Recusa(SemPermissao, () => InscricaoServico.AlterarEstado(Joana, "Concluida"));
            Verificar.Recusa(SemPermissao, () => PagamentoServico.Registar(Joana, 10m, "MBWay", "Pago"));
            Verificar.Recusa(SemPermissao, () => PagamentoServico.MarcarComoPago(pagamento));
            Verificar.Recusa(SemPermissao, () => PagamentoServico.Anular(pagamento));
            Verificar.Recusa(SemPermissao, () => ExameServico.Marcar(Joana, CategoriaB, "Pratico", DataDoExame, "IMT Aveiro", false));
            Verificar.Recusa(SemPermissao, () => ExameServico.RegistarResultado(exame, "Aprovado"));
            Verificar.Recusa(SemPermissao, () => ExameServico.RegistarTaxaPaga(exame));
            Verificar.Recusa(SemPermissao, () => AulaServico.RegistarPresenca(aula, Rui, Presenca.Presente, 5, null));
            Verificar.Recusa(SemPermissao, () => AgendamentoServico.AdicionarAluno(aula, Joana));
            Verificar.Recusa(SemPermissao, () => AgendamentoServico.RemoverAluno(aula, Rui));
            Verificar.Recusa(SemPermissao, () => AgendamentoServico.CancelarAula(aula));
            Verificar.Recusa(SemPermissao, () => UtilizadorServico.DefinirAcessoDoAluno(AlunaJoana, "joana", "Outra#2026"));
        }

        private static void ClienteMarcaEDesmarca()
        {
            EntrarComo("joana");

            int aula = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Carlos, Clio, Bloco9h, Terca, Joana);
            Verificar.Igual(1, AgendamentoServico.ListarEntre(Terca, Terca).Rows.Count);

            AgendamentoServico.DesmarcarAluno(aula, Joana);
            Verificar.Igual(EstadoAgendamento.Cancelado, EstadoDaAula(aula));
            Verificar.Recusa("já está cancelada", () => AgendamentoServico.DesmarcarAluno(aula, Joana));
        }

        private static void ClienteNaoMexeNasAulasDeOutro()
        {
            int aulaDoRui = MarcarAulaDeMota(Rui, Terca);
            EntrarComo("joana");

            Verificar.Recusa(SemPermissao, () => MarcarAulaDeMota(Rui, TercaSeguinte));
            Verificar.Recusa(SemPermissao, () => AgendamentoServico.DesmarcarAluno(aulaDoRui, Rui));
            Verificar.Recusa("não está nesta aula", () => AgendamentoServico.DesmarcarAluno(aulaDoRui, Joana));
            Relogio.Agora = () => TercaSeguinte;
            Verificar.Recusa("não está nesta aula", () => AgendamentoServico.DesmarcarAluno(aulaDoRui, Joana));
            Verificar.Igual(EstadoAgendamento.Marcado, EstadoDaAula(aulaDoRui));
        }

        private static void CalendarioDoCliente()
        {
            MarcarAulaDeMota(Rui, Terca);
            int aulaDaJoana = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaB, Ana, Clio, Bloco10h, Terca, Joana);
            Verificar.Igual(2, AgendamentoServico.ListarEntre(Ontem, Segunda).Rows.Count);

            EntrarComo("joana");

            System.Data.DataTable aulas = AgendamentoServico.ListarEntre(Ontem, Segunda);
            Verificar.Igual(1, aulas.Rows.Count);
            Verificar.Igual(aulaDaJoana, Convert.ToInt32(aulas.Rows[0]["id_agendamento"]));
            Verificar.Igual(1, AgendamentoServico.ListarDoDia(Terca).Rows.Count);
        }

        private static void DesmarcarComOutroAluno()
        {
            int aula = MarcarAulaDeMota(Rui, Terca);
            AgendamentoServico.AdicionarAluno(aula, Tiago);

            EntrarComo("rui");
            AgendamentoServico.DesmarcarAluno(aula, Rui);

            Verificar.Igual(EstadoAgendamento.Marcado, EstadoDaAula(aula));
            Verificar.Igual(1, Contar(
                "SELECT COUNT(*) FROM Agendamento_Inscricao WHERE id_agendamento = @id", Ligacao.Parametro("@id", aula)));
        }

        private static void DesmarcarAulaFechada()
        {
            int aulaComPresenca = MarcarAulaDeMota(Rui, Terca);
            AulaServico.RegistarPresenca(aulaComPresenca, Rui, Presenca.Presente, 4, null);
            int aulaQuePassou = AgendamentoServico.MarcarAula(TipoAula.Pratica, CategoriaA1, Carlos, Mota, Bloco10h, Terca, Rui);

            Verificar.Recusa("já foi registada", () => AgendamentoServico.DesmarcarAluno(aulaComPresenca, Rui));
            Verificar.Recusa("A aula não existe", () => AgendamentoServico.DesmarcarAluno(IdQueNaoExiste, Rui));

            Relogio.Agora = () => TercaSeguinte;
            Verificar.Recusa("já passou", () => AgendamentoServico.DesmarcarAluno(aulaQuePassou, Rui));
        }
    }
}
