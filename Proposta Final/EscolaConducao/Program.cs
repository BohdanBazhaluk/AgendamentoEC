using System;
using System.Configuration;
using System.Windows.Forms;
using EscolaConducao.Dados;
using EscolaConducao.Formularios;

namespace EscolaConducao
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Ligacao.TextoLigacao = ConfigurationManager.ConnectionStrings["AgendamentoEC"].ConnectionString;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormPrincipal());
        }
    }
}
