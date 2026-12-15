using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using EscolaConducao.Dados;

namespace EscolaConducao.Testes
{
    static class BaseDadosTestes
    {
        public static void Criar()
        {
            SqlConnectionStringBuilder texto = new SqlConnectionStringBuilder(Ligacao.TextoLigacao);
            string nome = texto.InitialCatalog;
            if (!nome.EndsWith("_Testes"))
                throw new InvalidOperationException(
                    "Os testes apagam todos os dados: o nome da base de dados de testes tem de acabar em _Testes.");

            texto.InitialCatalog = "master";
            using (SqlConnection cn = new SqlConnection(texto.ConnectionString))
            {
                cn.Open();
                string sql = "IF DB_ID('" + nome + "') IS NULL CREATE DATABASE [" + nome + "]";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            string pasta = AppDomain.CurrentDomain.BaseDirectory;
            string[] scripts =
            {
                "escola_conducao_ddl.sql", "escola_conducao_udf.sql",
                "escola_conducao_triggers.sql", "escola_conducao_sp.sql"
            };

            using (Ligacao bd = new Ligacao())
            {
                foreach (string script in scripts)
                    Correr(bd, File.ReadAllText(Path.Combine(pasta, script)));
            }
        }

        // tira o USE (a base de dados é a dos testes) e corre cada lote, separado por GO, de sua vez
        private static void Correr(Ligacao bd, string sql)
        {
            sql = Regex.Replace(sql, @"^\s*USE\s.*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (string lote in Regex.Split(sql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (lote.Trim() != "")
                    bd.Executar(lote);
            }
        }
    }
}
