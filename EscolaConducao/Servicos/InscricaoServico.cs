using System;
using System.Data;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class InscricaoServico
    {
        public static DataTable Listar()
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.Listar(bd);
            }
        }

        public static DataTable ListarDoAluno(int idAluno)
        {
            Sessao.ExigirAluno(idAluno);

            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.ListarDoAluno(bd, idAluno);
            }
        }

        public static DataTable ListarAtivasDaCategoria(int idCategoria)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.ListarAtivasDaCategoria(bd, idCategoria);
            }
        }

        public static DataTable Categorias(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                Sessao.ExigirInscricao(bd, idInscricao);
                return InscricaoDados.Categorias(bd, idInscricao);
            }
        }

        public static Inscricao Obter(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                Sessao.ExigirInscricao(bd, idInscricao);
                return InscricaoDados.Obter(bd, idInscricao);
            }
        }

        public static int Inscrever(int idAluno, int idPacote, string numLicenca, DateTime dataLicenca,
            decimal valorPagamento, string metodoPagamento, string estadoPagamento)
        {
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.Inscrever(bd, idAluno, idPacote, numLicenca, dataLicenca.Date,
                    valorPagamento, metodoPagamento, estadoPagamento);
            }
        }

        public static void AlterarEstado(int idInscricao, string estado)
        {
            using (Ligacao bd = new Ligacao())
            {
                InscricaoDados.AlterarEstado(bd, idInscricao, estado);
            }
        }
    }
}
