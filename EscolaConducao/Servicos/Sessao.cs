using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class Sessao
    {
        public static Utilizador Atual { get; set; }

        public static bool EFuncionario
        {
            get { return Atual != null && Atual.Perfil == Perfil.Funcionario; }
        }

        public static int? IdAlunoDoCliente
        {
            get
            {
                ExigirSessao();
                return Atual.IdAluno;
            }
        }

        public static void ExigirSessao()
        {
            if (Atual == null)
                throw new RegraNegocioException("Inicie sessão para continuar.");
        }

        public static void ExigirFuncionario()
        {
            ExigirSessao();
            if (!EFuncionario)
                throw SemPermissao();
        }

        public static void ExigirAluno(int idAluno)
        {
            ExigirSessao();
            if (!EFuncionario && Atual.IdAluno != idAluno)
                throw SemPermissao();
        }

        public static void ExigirInscricao(Ligacao bd, int idInscricao)
        {
            ExigirSessao();
            if (EFuncionario)
                return;

            Inscricao inscricao = InscricaoDados.Obter(bd, idInscricao);
            if (inscricao == null || inscricao.IdAluno != Atual.IdAluno)
                throw SemPermissao();
        }

        private static RegraNegocioException SemPermissao()
        {
            return new RegraNegocioException("Não tem permissão para esta operação.");
        }
    }
}
