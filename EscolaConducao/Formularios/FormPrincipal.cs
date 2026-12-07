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
            Tema.Aplicar(this);
            Tema.Titulo(lblTitulo);
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            lblSessao.Text = "Sessão de " + Sessao.Atual.Nome + " (funcionário)";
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

        private void btnInstrutores_Click(object sender, EventArgs e)
        {
            Abrir(new FormInstrutores());
        }

        private void btnAuditoria_Click(object sender, EventArgs e)
        {
            Abrir(new FormAuditoria());
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            UtilizadorServico.Sair();
            Close();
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
