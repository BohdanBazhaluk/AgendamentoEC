using System;
using System.Data;
using System.Data.SqlClient;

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

        public void Dispose()
        {
            DesfazerSeNaoConfirmou();
            cn.Dispose();
        }

        private void DesfazerSeNaoConfirmou()
        {
            if (transacao != null)
                transacao.Dispose();
        }

        private SqlCommand CriarComando(string sql, SqlParameter[] parametros)
        {
            SqlCommand cmd = new SqlCommand(sql, cn, transacao);
            cmd.Parameters.AddRange(parametros);
            return cmd;
        }
    }
}
