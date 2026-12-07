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
            Sessao.ExigirFuncionario();

            numLicenca = (numLicenca ?? "").Trim();
            if (numLicenca == "")
                throw new RegraNegocioException("Indique o número da licença de aprendizagem.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                if (InscricaoDados.ExisteLicenca(bd, numLicenca))
                    throw new RegraNegocioException("Já existe uma inscrição com esse número de licença.");
                ValidarAtivaNoPacote(bd, idAluno, idPacote);

                int idInscricao = InscricaoDados.Inserir(bd, idAluno, idPacote, numLicenca, dataLicenca.Date);
                if (InscricaoDados.InserirCategoriasDoPacote(bd, idInscricao, idPacote) == 0)
                    throw new RegraNegocioException("O pacote não tem categorias.");
                AuditoriaServico.Registar(bd, "Inscrever", "Inscricao", idInscricao,
                    "aluno " + idAluno + ", pacote " + idPacote);

                Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
                PagamentoServico.Registar(bd, inscricao, valorPagamento, metodoPagamento, estadoPagamento);

                bd.Confirmar();
                return idInscricao;
            }
        }

        public static void AlterarEstado(int idInscricao, string estado)
        {
            Sessao.ExigirFuncionario();

            if (Array.IndexOf(EstadoInscricao.Todos, estado) < 0)
                throw new RegraNegocioException("O estado da inscrição não é válido.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
                if (inscricao == null)
                    throw new RegraNegocioException("A inscrição não existe.");

                if (estado == EstadoInscricao.Ativa && inscricao.Estado != EstadoInscricao.Ativa)
                    ValidarAtivaNoPacote(bd, inscricao.IdAluno, inscricao.IdPacote);
                if (estado != EstadoInscricao.Ativa && AgendamentoDados.ContarAulasPorDar(bd, idInscricao, Relogio.Hoje) > 0)
                    throw new RegraNegocioException(
                        "A inscrição tem aulas marcadas. Cancele as aulas ou retire o aluno primeiro.");

                InscricaoDados.AlterarEstado(bd, idInscricao, estado);
                AuditoriaServico.Registar(bd, "Alterar estado da inscrição", "Inscricao", idInscricao,
                    inscricao.Estado + " -> " + estado);

                bd.Confirmar();
            }
        }

        private static void ValidarAtivaNoPacote(Ligacao bd, int idAluno, int idPacote)
        {
            if (InscricaoDados.TemAtivaNoPacote(bd, idAluno, idPacote))
                throw new RegraNegocioException("O aluno já tem uma inscrição ativa neste pacote.");
        }
    }
}
