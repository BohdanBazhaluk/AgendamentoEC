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
            string ddl = File.ReadAllText(Path.Combine(pasta, "escola_conducao_ddl.sql"));
            ddl = Regex.Replace(ddl, @"^\s*USE\s.*$", "", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            using (Ligacao bd = new Ligacao())
            {
                bd.Executar(ddl);
            }
        }
    }
}
