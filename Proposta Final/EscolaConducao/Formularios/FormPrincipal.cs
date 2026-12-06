using System;
using System.Windows.Forms;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Shown(object sender, EventArgs e)
        {
            Refresh();
            bool ligado = Controlos.Executar(CatalogoServico.VerificarLigacao);

            btnAlunos.Enabled = ligado;
            btnAgendamentos.Enabled = ligado;
            btnAulas.Enabled = ligado;
            btnPagamentosExames.Enabled = ligado;
            lblLigacao.Text = ligado
                ? "Ligado à base de dados."
                : "Sem ligação. Corrigir a connection string no App.config.";
        }

        private void btnAlunos_Click(object sender, EventArgs e)
        {
            Abrir(new FormAlunos());
        }

        private void btnAgendamentos_Click(object sender, EventArgs e)
        {
            Abrir(new FormAgendamentos());
        }

        private void btnAulas_Click(object sender, EventArgs e)
        {
            Abrir(new FormAulas());
        }

        private void btnPagamentosExames_Click(object sender, EventArgs e)
        {
            Abrir(new FormPagamentosExames());
        }

        private void Abrir(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }
    }
}
