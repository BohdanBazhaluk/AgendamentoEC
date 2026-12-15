using System;
using System.Data;
using System.Data.SqlClient;
using EscolaConducao.Servicos;

namespace EscolaConducao.Dados
{
    public class Ligacao : IDisposable
    {
        public static string TextoLigacao { get; set; }

        private readonly SqlConnection cn;
        private SqlTransaction transacao;

        public Ligacao()
        {
            cn = new SqlConnection(TextoLigacao);
            cn.Open();
            DefinirContexto();
        }

        // a base de dados fica a saber quem está a usar a aplicação e que dia é hoje:
        // as SPs leem estes valores para verificar o perfil e escrever a auditoria
        private void DefinirContexto()
        {
            Executar("EXEC sp_set_session_context N'agora', @agora, @read_only = 1",
                Parametro("@agora", Relogio.Agora()));

            if (Sessao.Atual == null)
                return;

            Executar(@"EXEC sp_set_session_context N'id_utilizador', @id_utilizador, @read_only = 1;
                       EXEC sp_set_session_context N'perfil', @perfil, @read_only = 1",
                Parametro("@id_utilizador", Sessao.Atual.Id),
                Parametro("@perfil", Sessao.Atual.Perfil));
        }

        public static SqlParameter Parametro(string nome, object valor)
        {
            return new SqlParameter(nome, valor ?? DBNull.Value);
        }

        public void IniciarTransacao()
        {
            transacao = cn.BeginTransaction(IsolationLevel.Serializable);
        }

        public void Confirmar()
        {
            transacao.Commit();
            transacao = null;
        }

        public DataTable Consultar(string sql, params SqlParameter[] parametros)
        {
            DataTable tabela = new DataTable();
            using (SqlCommand cmd = CriarComando(sql, parametros))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(cmd))
            {
                adaptador.Fill(tabela);
            }
            return tabela;
        }

        public object Escalar(string sql, params SqlParameter[] parametros)
        {
            using (SqlCommand cmd = CriarComando(sql, parametros))
            {
                return cmd.ExecuteScalar();
            }
        }

        public int Contar(string sql, params SqlParameter[] parametros)
        {
            return Convert.ToInt32(Escalar(sql, parametros));
        }

        public int Executar(string sql, params SqlParameter[] parametros)
        {
            using (SqlCommand cmd = CriarComando(sql, parametros))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        public int Inserir(string sql, params SqlParameter[] parametros)
        {
            return Convert.ToInt32(Escalar(sql + "; SELECT SCOPE_IDENTITY();", parametros));
        }

        // chama uma stored procedure; devolve a primeira coluna da primeira linha, se a SP devolver alguma.
        // os erros 50000 a 50999 são regras de negócio lançadas com THROW: passam a RegraNegocioException
        public object ChamarSP(string nome, params SqlParameter[] parametros)
        {
            try
            {
                using (SqlCommand cmd = CriarComando(nome, parametros))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    return cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number >= 50000 && ex.Number <= 50999)
                    throw new RegraNegocioException(ex.Message);
                throw;
            }
        }

        public void Dispose()
        {
            DesfazerSeNaoConfirmou();
            cn.Dispose();
        }

        private void DesfazerSeNaoConfirmou()
        {
            if (transacao == null)
                return;

            try
            {
                transacao.Rollback();
            }
            catch (InvalidOperationException)
            {
                // a base de dados já tinha desfeito a transação (ROLLBACK numa SP ou erro num trigger)
            }
            transacao = null;
        }

        private SqlCommand CriarComando(string sql, SqlParameter[] parametros)
        {
            SqlCommand cmd = new SqlCommand(sql, cn, transacao);
            cmd.Parameters.AddRange(parametros);
            return cmd;
        }
    }
}
