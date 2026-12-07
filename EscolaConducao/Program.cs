using System;
using System.Configuration;
using System.Windows.Forms;
using EscolaConducao.Dados;
using EscolaConducao.Formularios;
using EscolaConducao.Servicos;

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
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (origem, e) => Controlos.ErroInesperado(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (origem, e) => Controlos.RegistarErro(e.ExceptionObject as Exception);

            while (Entrou())
            {
                Application.Run(Sessao.EFuncionario ? (Form)new FormPrincipal() : new FormCliente());
                if (Sessao.Atual != null)
                    return;
            }
        }

        private static bool Entrou()
        {
            using (FormLogin entrada = new FormLogin())
            {
                return entrada.ShowDialog() == DialogResult.OK;
            }
        }
    }
}
