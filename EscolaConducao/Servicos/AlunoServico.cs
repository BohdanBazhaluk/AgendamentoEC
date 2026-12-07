using System;
using System.Data;
using System.Text.RegularExpressions;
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
            Sessao.ExigirFuncionario();

            nome = Limpar(nome);
            nif = Limpar(nif);
            email = Limpar(email);

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Validar(bd, 0, nome, nif, email, dataNascimento);
                int idAluno = AlunoDados.Inserir(bd, nome, nif, email, TextoOuNulo(telefone), dataNascimento.Date);
                AuditoriaServico.Registar(bd, "Criar aluno", "Aluno", idAluno, nome);

                bd.Confirmar();
                return idAluno;
            }
        }

        public static void Atualizar(int idAluno, string nome, string nif, string email, string telefone, DateTime dataNascimento)
        {
            Sessao.ExigirFuncionario();

            nome = Limpar(nome);
            nif = Limpar(nif);
            email = Limpar(email);

            using (Ligacao bd = new Ligacao())
            {
                bd.IniciarTransacao();

                Validar(bd, idAluno, nome, nif, email, dataNascimento);
                AlunoDados.Atualizar(bd, idAluno, nome, nif, email, TextoOuNulo(telefone), dataNascimento.Date);
                AuditoriaServico.Registar(bd, "Alterar aluno", "Aluno", idAluno, nome);

                bd.Confirmar();
            }
        }

        private static void Validar(Ligacao bd, int idAluno, string nome, string nif, string email, DateTime dataNascimento)
        {
            if (nome == "")
                throw new RegraNegocioException("Indique o nome do aluno.");
            if (!Regex.IsMatch(nif, "^[0-9]{9}$"))
                throw new RegraNegocioException("O NIF tem de ter 9 algarismos.");
            if (!email.Contains("@"))
                throw new RegraNegocioException("Indique um email válido.");
            if (dataNascimento.Date >= Relogio.Hoje)
                throw new RegraNegocioException("A data de nascimento tem de ser anterior a hoje.");

            if (AlunoDados.ExisteNif(bd, nif, idAluno))
                throw new RegraNegocioException("Já existe um aluno com esse NIF.");
            if (AlunoDados.ExisteEmail(bd, email, idAluno))
                throw new RegraNegocioException("Já existe um aluno com esse email.");
        }

        private static string Limpar(string texto)
        {
            return (texto ?? "").Trim();
        }

        private static string TextoOuNulo(string texto)
        {
            texto = Limpar(texto);
            return texto == "" ? null : texto;
        }
    }
}
