using System;
using System.Data;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class ExameServico
    {
        public static DataTable ListarDaInscricao(int idInscricao)
        {
            using (Ligacao bd = new Ligacao())
            {
                return ExameDados.ListarDaInscricao(bd, idInscricao);
            }
        }

        public static int Marcar(int idInscricao, int idCategoria, string tipoExame, DateTime dataHora,
            string centroExame, bool taxaImtPaga)
        {
            centroExame = (centroExame ?? "").Trim();
            if (centroExame == "")
                throw new RegraNegocioException("Indique o centro de exame.");
            if (Array.IndexOf(TipoExame.Todos, tipoExame) < 0)
                throw new RegraNegocioException("O tipo de exame não é válido.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
                if (inscricao == null)
                    throw new RegraNegocioException("A inscrição não existe.");
                if (inscricao.Estado != EstadoInscricao.Ativa)
                    throw new RegraNegocioException("A inscrição do aluno não está ativa.");
                if (!InscricaoDados.TemCategoria(bd, idInscricao, idCategoria))
                    throw new RegraNegocioException("O exame tem de ser de uma categoria da inscrição.");
                if (dataHora.Date > inscricao.ValidadeLicenca)
                    throw new RegraNegocioException(
                        "A licença de aprendizagem expira em " + inscricao.ValidadeLicenca.ToShortDateString() +
                        ". Não se pode marcar um exame para depois dessa data.");

                int idExame = ExameDados.Inserir(bd, idInscricao, idCategoria, tipoExame, dataHora, centroExame, taxaImtPaga);

                bd.Confirmar();
                return idExame;
            }
        }

        public static void RegistarResultado(int idExame, string resultado)
        {
            if (Array.IndexOf(ResultadoExame.Todos, resultado) < 0)
                throw new RegraNegocioException("O resultado tem de ser Pendente, Aprovado, Reprovado ou Faltou.");

            using (Ligacao bd = new Ligacao())
            {
                VerificarQueExiste(bd, idExame);
                ExameDados.AlterarResultado(bd, idExame, resultado);
            }
        }

        public static void RegistarTaxaPaga(int idExame)
        {
            using (Ligacao bd = new Ligacao())
            {
                VerificarQueExiste(bd, idExame);
                ExameDados.MarcarTaxaPaga(bd, idExame);
            }
        }

        private static void VerificarQueExiste(Ligacao bd, int idExame)
        {
            if (!ExameDados.Existe(bd, idExame))
                throw new RegraNegocioException("O exame não existe.");
        }
    }
}
