using System;
using System.Data;

namespace EscolaConducao.Dados
{
    public static class AlunoDados
    {
        public static DataTable Listar(Ligacao bd)
        {
            return bd.Consultar(@"
                SELECT id_aluno, nome, nif, email, telefone, data_nascimento
                FROM Aluno
                ORDER BY nome");
        }

        public static bool ExisteNif(Ligacao bd, string nif, int idAlunoAIgnorar)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Aluno WHERE nif = @nif AND id_aluno <> @id_aluno",
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@id_aluno", idAlunoAIgnorar)) > 0;
        }

        public static bool ExisteEmail(Ligacao bd, string email, int idAlunoAIgnorar)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Aluno WHERE email = @email AND id_aluno <> @id_aluno",
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@id_aluno", idAlunoAIgnorar)) > 0;
        }

        public static int Inserir(Ligacao bd, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            return bd.Inserir(@"
                INSERT INTO Aluno (nome, nif, email, telefone, data_nascimento)
                VALUES (@nome, @nif, @email, @telefone, @data_nascimento)",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@telefone", telefone),
                Ligacao.Parametro("@data_nascimento", dataNascimento));
        }

        public static void Atualizar(Ligacao bd, int idAluno, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            bd.Executar(@"
                UPDATE Aluno
                SET nome = @nome, nif = @nif, email = @email, telefone = @telefone, data_nascimento = @data_nascimento
                WHERE id_aluno = @id_aluno",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@telefone", telefone),
                Ligacao.Parametro("@data_nascimento", dataNascimento),
                Ligacao.Parametro("@id_aluno", idAluno));
        }
    }
}
