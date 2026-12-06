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
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.Listar(bd);
            }
        }

        public static DataTable ListarDoAluno(int idAluno)
        {
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.ListarDoAluno(bd, idAluno);
            }
        }

        public static DataTable ListarAtivasDaCategoria(int idCategoria)
        {
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.ListarAtivasDaCategoria(bd, idCategoria);
            }
        }

        public static DataTable Categorias(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.Categorias(bd, idInscricao);
            }
        }

        public static Inscricao Obter(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                return InscricaoDados.Obter(bd, idInscricao);
            }
        }

        public static int Inscrever(int idAluno, int idPacote, string numLicenca, DateTime dataLicenca,
            decimal valorPagamento, string metodoPagamento, string estadoPagamento)
        {
            numLicenca = (numLicenca ?? "").Trim();
            if (numLicenca == "")
                throw new RegraNegocioException("Indique o número da licença de aprendizagem.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                if (InscricaoDados.ExisteLicenca(bd, numLicenca))
                    throw new RegraNegocioException("Já existe uma inscrição com esse número de licença.");

                int idInscricao = InscricaoDados.Inserir(bd, idAluno, idPacote, numLicenca, dataLicenca.Date);
                InscricaoDados.InserirCategoriasDoPacote(bd, idInscricao, idPacote);

                Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
                PagamentoServico.Registar(bd, inscricao, valorPagamento, metodoPagamento, estadoPagamento);

                bd.Confirmar();
                return idInscricao;
            }
        }

        public static void AlterarEstado(int idInscricao, string estado)
        {
            if (Array.IndexOf(EstadoInscricao.Todos, estado) < 0)
                throw new RegraNegocioException("O estado da inscrição não é válido.");

            using (Ligacao bd = new Ligacao())
            {
                InscricaoDados.AlterarEstado(bd, idInscricao, estado);
            }
        }
    }
}
