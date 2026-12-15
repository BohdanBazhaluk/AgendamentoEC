using System;
using System.Data.SqlClient;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Testes
{
    static class DadosBase
    {
        public static readonly DateTime Ontem = new DateTime(2026, 11, 16);
        public static readonly DateTime Terca = new DateTime(2026, 11, 17);
        public static readonly DateTime Segunda = new DateTime(2026, 11, 23);
        public static readonly DateTime TercaSeguinte = new DateTime(2026, 11, 24);
        public static readonly DateTime TercaDepoisDaCarteiraDaAna = new DateTime(2027, 7, 6);

        public static readonly DateTime DataDasLicencas = new DateTime(2026, 1, 10);
        public const decimal PrecoDoPacoteB = 850m;
        public const decimal PagoPelaJoana = 300m;

        public const int IdQueNaoExiste = -1;
        public const string NifDaJoana = "234567890";
        public const string EmailDaJoana = "joana@mail.pt";
        public const string LicencaDaJoana = "LA-2026-0001";

        public static int CategoriaB, CategoriaA1;
        public static int Carlos, Ana;
        public static int Clio, Mota, CarroEmManutencao;
        public static int Bloco9h, Bloco10h, Bloco11h;
        public static int PacoteB, PacoteA1, PacoteBA1, PacoteCurto, PacoteSemCategorias;
        public static int AlunaJoana, AlunoRui;

        public const string PalavraPasseDeTodos = "Teste#2026";
        private static readonly string Salt = PalavraPasse.NovoSalt();
        private static readonly string Hash = PalavraPasse.Hash(PalavraPasseDeTodos, Salt);

        public static int Joana, Bruno, Rui, Tiago, Ines, Marta, Sara, PedroCancelado;

        private static readonly string[] Tabelas =
        {
            "Auditoria", "Utilizador", "Aula_Realizada", "Agendamento_Inscricao", "Agendamento_Aula", "Disponibilidade_Instrutor",
            "Exame", "Pagamento", "Inscricao_Categoria", "Inscricao", "Bloco_Horario", "Veiculo",
            "Pacote_Categoria", "Pacote", "Instrutor", "Aluno", "Categoria_Carta"
        };

        public static void Repor()
        {
            Relogio.Agora = () => Terca.AddHours(8);

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                foreach (string tabela in Tabelas)
                    bd.Executar("DELETE FROM " + tabela);

                CategoriaB = NovaCategoria(bd, "B", 1);
                CategoriaA1 = NovaCategoria(bd, "A1", 2);

                Carlos = NovoInstrutor(bd, "Carlos Gomes", "198765432", "IMT-1001", new DateTime(2028, 1, 31));
                Ana = NovoInstrutor(bd, "Ana Lopes", "187654321", "IMT-1002", new DateTime(2027, 6, 30));

                Clio = NovoVeiculo(bd, CategoriaB, "AA-12-BB", "Ativo");
                Mota = NovoVeiculo(bd, CategoriaA1, "CC-34-DD", "Ativo");
                CarroEmManutencao = NovoVeiculo(bd, CategoriaB, "EE-56-FF", "Manutencao");

                Bloco9h = NovoBloco(bd, "09:00", "09:50");
                Bloco10h = NovoBloco(bd, "10:00", "10:50");
                Bloco11h = NovoBloco(bd, "11:00", "11:50");

                foreach (int bloco in new[] { Bloco9h, Bloco10h, Bloco11h })
                {
                    for (int dia = 1; dia <= 5; dia++)
                        NovaDisponibilidade(bd, Carlos, dia, bloco);
                    NovaDisponibilidade(bd, Ana, 2, bloco);
                }

                PacoteB = NovoPacote(bd, "Carta B completa", 28, 32, PrecoDoPacoteB, CategoriaB);
                PacoteA1 = NovoPacote(bd, "Carta A1", 20, 20, 600m, CategoriaA1);
                PacoteBA1 = NovoPacote(bd, "Carta B + A1", 28, 48, 1250m, CategoriaB, CategoriaA1);
                PacoteCurto = NovoPacote(bd, "Reciclagem B", 1, 2, 100m, CategoriaB);
                PacoteSemCategorias = NovoPacote(bd, "Pacote por definir", 1, 1, 100m);

                AlunaJoana = NovoAluno(bd, "Joana Silva", NifDaJoana, EmailDaJoana);
                Joana = NovaInscricao(bd, AlunaJoana, PacoteB, LicencaDaJoana, PagoPelaJoana, "Pago");
                Bruno = NovoAlunoInscrito(bd, "Bruno Dias", "211111111", PacoteB, "LA-2026-0002");
                AlunoRui = NovoAluno(bd, "Rui Costa", "222222222", "222222222@mail.pt");
                Rui = NovaInscricao(bd, AlunoRui, PacoteA1, "LA-2026-0003", 50m, "Pendente");
                Tiago = NovoAlunoInscrito(bd, "Tiago Reis", "233333333", PacoteA1, "LA-2026-0004");
                Ines = NovoAlunoInscrito(bd, "Ines Melo", "244444444", PacoteA1, "LA-2026-0005");
                Marta = NovoAlunoInscrito(bd, "Marta Pires", "255555555", PacoteBA1, "LA-2026-0006");
                Sara = NovoAlunoInscrito(bd, "Sara Pinto", "266666666", PacoteCurto, "LA-2026-0007");
                PedroCancelado = NovoAlunoInscrito(bd, "Pedro Maia", "277777777", PacoteB, "LA-2026-0008");
                bd.Executar("UPDATE Inscricao SET estado_inscricao = 'Cancelada' WHERE id_inscricao = @id",
                    Ligacao.Parametro("@id", PedroCancelado));

                int idFuncionario = NovoUtilizador(bd, "funcionario", Perfil.Funcionario, null);
                NovoUtilizador(bd, "joana", Perfil.Cliente, AlunaJoana);
                NovoUtilizador(bd, "rui", Perfil.Cliente, AlunoRui);

                bd.Confirmar();

                Sessao.Atual = new Utilizador { Id = idFuncionario, Nome = "funcionario", Perfil = Perfil.Funcionario };
            }
        }

        public static void EntrarComo(string nomeUtilizador)
        {
            UtilizadorServico.Entrar(nomeUtilizador, PalavraPasseDeTodos);
        }

        public static int Contar(string sql, params SqlParameter[] parametros)
        {
            using (Ligacao bd = new Ligacao())
            {
                return bd.Contar(sql, parametros);
            }
        }

        private static int NovaCategoria(Ligacao bd, string sigla, int maxAlunosPratica)
        {
            return bd.Inserir(
                "INSERT INTO Categoria_Carta (sigla, max_alunos_pratica) VALUES (@sigla, @maximo)",
                Ligacao.Parametro("@sigla", sigla),
                Ligacao.Parametro("@maximo", maxAlunosPratica));
        }

        private static int NovoInstrutor(Ligacao bd, string nome, string nif, string carteira, DateTime validadeCarteira)
        {
            return bd.Inserir(@"
                INSERT INTO Instrutor (nome, nif, email, num_carteira_prof, data_validade_carteira)
                VALUES (@nome, @nif, @email, @carteira, @validade)",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", carteira + "@escola.pt"),
                Ligacao.Parametro("@carteira", carteira),
                Ligacao.Parametro("@validade", validadeCarteira));
        }

        private static int NovoVeiculo(Ligacao bd, int idCategoria, string matricula, string estado)
        {
            return bd.Inserir(@"
                INSERT INTO Veiculo (id_categoria, matricula, marca, estado)
                VALUES (@id_categoria, @matricula, @marca, @estado)",
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@matricula", matricula),
                Ligacao.Parametro("@marca", "Marca"),
                Ligacao.Parametro("@estado", estado));
        }

        private static int NovoBloco(Ligacao bd, string inicio, string fim)
        {
            return bd.Inserir(
                "INSERT INTO Bloco_Horario (hora_inicio, hora_fim) VALUES (@inicio, @fim)",
                Ligacao.Parametro("@inicio", inicio),
                Ligacao.Parametro("@fim", fim));
        }

        private static void NovaDisponibilidade(Ligacao bd, int idInstrutor, int diaSemana, int idBloco)
        {
            bd.Executar(
                "INSERT INTO Disponibilidade_Instrutor (id_instrutor, dia_semana, id_bloco) VALUES (@id_instrutor, @dia, @id_bloco)",
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@dia", diaSemana),
                Ligacao.Parametro("@id_bloco", idBloco));
        }

        private static int NovoPacote(Ligacao bd, string nome, int teoricas, int praticas, decimal preco, params int[] categorias)
        {
            int idPacote = bd.Inserir(@"
                INSERT INTO Pacote (nome, qtd_aulas_teoricas, qtd_aulas_praticas, preco_total)
                VALUES (@nome, @teoricas, @praticas, @preco)",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@teoricas", teoricas),
                Ligacao.Parametro("@praticas", praticas),
                Ligacao.Parametro("@preco", preco));

            foreach (int idCategoria in categorias)
                bd.Executar(
                    "INSERT INTO Pacote_Categoria (id_pacote, id_categoria) VALUES (@id_pacote, @id_categoria)",
                    Ligacao.Parametro("@id_pacote", idPacote),
                    Ligacao.Parametro("@id_categoria", idCategoria));

            return idPacote;
        }

        private static int NovoAluno(Ligacao bd, string nome, string nif, string email)
        {
            return bd.Inserir(
                "INSERT INTO Aluno (nome, nif, email, data_nascimento) VALUES (@nome, @nif, @email, @nascimento)",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@nascimento", new DateTime(2005, 3, 14)));
        }

        private static int NovoUtilizador(Ligacao bd, string nome, string perfil, int? idAluno)
        {
            return bd.Inserir(@"
                INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
                VALUES (@nome, @perfil, @id_aluno, @hash, @salt)",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@perfil", perfil),
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@hash", Hash),
                Ligacao.Parametro("@salt", Salt));
        }

        private static int NovaInscricao(Ligacao bd, int idAluno, int idPacote, string licenca,
            decimal valorPagamento, string estadoPagamento)
        {
            int idInscricao = bd.Inserir(@"
                INSERT INTO Inscricao (id_aluno, id_pacote, num_licenca_aprendizagem, data_licenca)
                VALUES (@id_aluno, @id_pacote, @licenca, @data_licenca)",
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@id_pacote", idPacote),
                Ligacao.Parametro("@licenca", licenca),
                Ligacao.Parametro("@data_licenca", DataDasLicencas));
            bd.Executar(@"
                INSERT INTO Inscricao_Categoria (id_inscricao, id_categoria, id_pacote)
                SELECT @id_inscricao, id_categoria, id_pacote FROM Pacote_Categoria WHERE id_pacote = @id_pacote",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_pacote", idPacote));
            bd.Executar(@"
                INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento)
                VALUES (@id_inscricao, @valor, 'MBWay', @estado)",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@valor", valorPagamento),
                Ligacao.Parametro("@estado", estadoPagamento));
            return idInscricao;
        }

        private static int NovoAlunoInscrito(Ligacao bd, string nome, string nif, int idPacote, string licenca)
        {
            int idAluno = NovoAluno(bd, nome, nif, nif + "@mail.pt");
            return NovaInscricao(bd, idAluno, idPacote, licenca, 50m, "Pendente");
        }
    }
}
