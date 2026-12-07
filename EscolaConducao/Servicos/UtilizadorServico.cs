using System;
using System.Data;
using EscolaConducao.Dados;
using EscolaConducao.Modelos;

namespace EscolaConducao.Servicos
{
    public static class UtilizadorServico
    {
        private const int TamanhoMaximoDoNome = 30;
        private const int TamanhoMinimoDaPalavraPasse = 8;

        public static void Entrar(string nomeUtilizador, string palavraPasse)
        {
            nomeUtilizador = Normalizar(nomeUtilizador);
            Sessao.Atual = null;

            using (Ligacao bd = new Ligacao())
            {
                Utilizador utilizador = Autenticar(bd, nomeUtilizador, palavraPasse ?? "");
                if (utilizador == null)
                {
                    AuditoriaDados.Inserir(bd, nomeUtilizador, null, "Entrada recusada", "Utilizador", null, null);
                    throw new RegraNegocioException("Utilizador ou palavra-passe errados.");
                }

                AuditoriaDados.Inserir(bd, utilizador.Nome, utilizador.Perfil, "Entrar", "Utilizador", utilizador.Id, null);
                Sessao.Atual = utilizador;
            }
        }

        public static void Sair()
        {
            Sessao.Atual = null;
        }

        public static string NomeDoAluno(int idAluno)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return UtilizadorDados.NomeDoAluno(bd, idAluno);
            }
        }

        public static void DefinirAcessoDoAluno(int idAluno, string nomeUtilizador, string palavraPasse)
        {
            Sessao.ExigirFuncionario();

            nomeUtilizador = Normalizar(nomeUtilizador);
            if (nomeUtilizador == "")
                throw new RegraNegocioException("Indique o nome de utilizador.");
            if ((palavraPasse ?? "").Length < TamanhoMinimoDaPalavraPasse)
                throw new RegraNegocioException(
                    "A palavra-passe tem de ter pelo menos " + TamanhoMinimoDaPalavraPasse + " caracteres.");

            string salt = PalavraPasse.NovoSalt();
            string hash = PalavraPasse.Hash(palavraPasse, salt);

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                if (UtilizadorDados.ExisteNome(bd, nomeUtilizador, idAluno))
                    throw new RegraNegocioException("Já existe um utilizador com esse nome.");

                if (UtilizadorDados.NomeDoAluno(bd, idAluno) == null)
                    UtilizadorDados.Inserir(bd, nomeUtilizador, Perfil.Cliente, idAluno, hash, salt);
                else
                    UtilizadorDados.AtualizarDoAluno(bd, idAluno, nomeUtilizador, hash, salt);

                AuditoriaServico.Registar(bd, "Definir acesso do aluno", "Utilizador", idAluno, nomeUtilizador);

                bd.Confirmar();
            }
        }

        private static Utilizador Autenticar(Ligacao bd, string nomeUtilizador, string palavraPasse)
        {
            DataRow linha = UtilizadorDados.Obter(bd, nomeUtilizador);
            if (linha == null)
                return null;

            string hash = PalavraPasse.Hash(palavraPasse, Convert.ToString(linha["salt"]));
            if (hash != Convert.ToString(linha["hash_password"]))
                return null;

            return new Utilizador
            {
                Id = Convert.ToInt32(linha["id_utilizador"]),
                Nome = Convert.ToString(linha["nome_utilizador"]),
                Perfil = Convert.ToString(linha["perfil"]),
                IdAluno = linha["id_aluno"] == DBNull.Value ? (int?)null : Convert.ToInt32(linha["id_aluno"])
            };
        }

        private static string Normalizar(string nomeUtilizador)
        {
            nomeUtilizador = (nomeUtilizador ?? "").Trim().ToLowerInvariant();
            if (nomeUtilizador.Length > TamanhoMaximoDoNome)
                nomeUtilizador = nomeUtilizador.Substring(0, TamanhoMaximoDoNome);
            return nomeUtilizador;
        }
    }
}
