using System.Data;

namespace EscolaConducao.Dados
{
    public static class UtilizadorDados
    {
        public static DataRow Obter(Ligacao bd, string nomeUtilizador)
        {
            DataTable tabela = bd.Consultar(@"
                SELECT id_utilizador, nome_utilizador, perfil, id_aluno, hash_password, salt
                FROM Utilizador
                WHERE nome_utilizador = @nome",
                Ligacao.Parametro("@nome", nomeUtilizador));
            return tabela.Rows.Count == 0 ? null : tabela.Rows[0];
        }

        public static string NomeDoAluno(Ligacao bd, int idAluno)
        {
            return bd.Escalar(
                "SELECT nome_utilizador FROM Utilizador WHERE id_aluno = @id_aluno",
                Ligacao.Parametro("@id_aluno", idAluno)) as string;
        }

        public static bool ExisteNome(Ligacao bd, string nomeUtilizador, int idAlunoAIgnorar)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Utilizador
                WHERE nome_utilizador = @nome AND (id_aluno IS NULL OR id_aluno <> @id_aluno)",
                Ligacao.Parametro("@nome", nomeUtilizador),
                Ligacao.Parametro("@id_aluno", idAlunoAIgnorar)) > 0;
        }

        public static int Inserir(Ligacao bd, string nomeUtilizador, string perfil, int? idAluno, string hash, string salt)
        {
            return bd.Inserir(@"
                INSERT INTO Utilizador (nome_utilizador, perfil, id_aluno, hash_password, salt)
                VALUES (@nome, @perfil, @id_aluno, @hash, @salt)",
                Ligacao.Parametro("@nome", nomeUtilizador),
                Ligacao.Parametro("@perfil", perfil),
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@hash", hash),
                Ligacao.Parametro("@salt", salt));
        }

        public static void AtualizarDoAluno(Ligacao bd, int idAluno, string nomeUtilizador, string hash, string salt)
        {
            bd.Executar(@"
                UPDATE Utilizador
                SET nome_utilizador = @nome, hash_password = @hash, salt = @salt
                WHERE id_aluno = @id_aluno",
                Ligacao.Parametro("@nome", nomeUtilizador),
                Ligacao.Parametro("@hash", hash),
                Ligacao.Parametro("@salt", salt),
                Ligacao.Parametro("@id_aluno", idAluno));
        }
    }
}
