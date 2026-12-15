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

        public static void DefinirAcessoDoAluno(Ligacao bd, int idAluno, string nomeUtilizador, string hash, string salt)
        {
            bd.ChamarSP("sp_DefinirAcessoAluno",
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@nome_utilizador", nomeUtilizador),
                Ligacao.Parametro("@hash_password", hash),
                Ligacao.Parametro("@salt", salt));
        }

        // idUtilizador a null = entrada recusada
        public static void RegistarEntrada(Ligacao bd, string nomeUtilizador, int? idUtilizador)
        {
            bd.ChamarSP("sp_RegistarEntrada",
                Ligacao.Parametro("@nome_utilizador", nomeUtilizador),
                Ligacao.Parametro("@id_utilizador", idUtilizador));
        }
    }
}
