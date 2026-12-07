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
                Sessao.ExigirInscricao(bd, idInscricao);
                return ExameDados.ListarDaInscricao(bd, idInscricao, Sessao.IdAlunoDoCliente);
            }
        }

        public static int Marcar(int idInscricao, int idCategoria, string tipoExame, DateTime dataHora,
            string centroExame, bool taxaImtPaga)
        {
            Sessao.ExigirFuncionario();

            centroExame = (centroExame ?? "").Trim();
            if (centroExame == "")
                throw new RegraNegocioException("Indique o centro de exame.");
            if (Array.IndexOf(TipoExame.Todos, tipoExame) < 0)
                throw new RegraNegocioException("O tipo de exame não é válido.");
            if (dataHora <= Relogio.Agora())
                throw new RegraNegocioException("O exame tem de ser marcado para uma data futura.");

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
                ValidarPendente(bd, idInscricao, idCategoria, tipoExame);

                int idExame = ExameDados.Inserir(bd, idInscricao, idCategoria, tipoExame, dataHora, centroExame, taxaImtPaga);
                AuditoriaServico.Registar(bd, "Marcar exame", "Exame", idExame,
                    tipoExame + " em " + dataHora.ToString("dd/MM/yyyy HH:mm") + ", inscrição " + idInscricao);

                bd.Confirmar();
                return idExame;
            }
        }

        public static void RegistarResultado(int idExame, string resultado)
        {
            Sessao.ExigirFuncionario();

            if (Array.IndexOf(ResultadoExame.Todos, resultado) < 0)
                throw new RegraNegocioException("O resultado tem de ser Pendente, Aprovado, Reprovado ou Faltou.");

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Exame exame = Obter(bd, idExame);
                if (resultado == ResultadoExame.Pendente && exame.Resultado != ResultadoExame.Pendente)
                    ValidarPendente(bd, exame.IdInscricao, exame.IdCategoria, exame.Tipo);

                ExameDados.AlterarResultado(bd, idExame, resultado);
                AuditoriaServico.Registar(bd, "Registar resultado do exame", "Exame", idExame,
                    exame.Resultado + " -> " + resultado);

                bd.Confirmar();
            }
        }

        public static void RegistarTaxaPaga(int idExame)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Obter(bd, idExame);
                ExameDados.MarcarTaxaPaga(bd, idExame);
                AuditoriaServico.Registar(bd, "Registar taxa do IMT", "Exame", idExame, null);

                bd.Confirmar();
            }
        }

        private static Exame Obter(Ligacao bd, int idExame)
        {
            Exame exame = ExameDados.Obter(bd, idExame);
            if (exame == null)
                throw new RegraNegocioException("O exame não existe.");
            return exame;
        }

        private static void ValidarPendente(Ligacao bd, int idInscricao, int idCategoria, string tipoExame)
        {
            if (ExameDados.ExistePendente(bd, idInscricao, idCategoria, tipoExame))
                throw new RegraNegocioException("Já existe um exame deste tipo e categoria ainda pendente.");
        }
    }
}
