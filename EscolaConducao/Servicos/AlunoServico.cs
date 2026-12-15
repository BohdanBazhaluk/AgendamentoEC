using System;
using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class AlunoServico
    {
        public static DataTable Listar()
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return AlunoDados.Listar(bd);
            }
        }

        public static int Criar(string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            using (Ligacao bd = new Ligacao())
            {
                return AlunoDados.Criar(bd, nome, nif, email, telefone, dataNascimento.Date);
            }
        }

        public static void Atualizar(int idAluno, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            using (Ligacao bd = new Ligacao())
            {
                AlunoDados.Alterar(bd, idAluno, nome, nif, email, telefone, dataNascimento.Date);
            }
        }
    }
}
