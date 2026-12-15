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

        public static int Criar(Ligacao bd, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            return Convert.ToInt32(bd.ChamarSP("sp_CriarAluno",
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@telefone", telefone),
                Ligacao.Parametro("@data_nascimento", dataNascimento)));
        }

        public static void Alterar(Ligacao bd, int idAluno, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            bd.ChamarSP("sp_AlterarAluno",
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@nome", nome),
                Ligacao.Parametro("@nif", nif),
                Ligacao.Parametro("@email", email),
                Ligacao.Parametro("@telefone", telefone),
                Ligacao.Parametro("@data_nascimento", dataNascimento));
        }
    }
}
