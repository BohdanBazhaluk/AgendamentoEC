using System;
using System.Windows.Forms;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            Tema.Titulo(lblTitulo);
        }

        private void FormLogin_Shown(object sender, EventArgs e)
        {
            Refresh();
            bool ligado = Controlos.Executar(CatalogoServico.VerificarLigacao);

            btnEntrar.Enabled = ligado;
            if (ligado)
                Tema.MostrarSucesso(lblEstado, "Ligado à base de dados.");
            else
                Tema.MostrarErro(lblEstado, "Sem ligação. Corrigir a connection string no App.config.");
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (Controlos.Executar(() => UtilizadorServico.Entrar(txtUtilizador.Text, txtPalavraPasse.Text)))
            {
                DialogResult = DialogResult.OK;
                return;
            }

            Tema.MostrarErro(lblEstado, "A entrada foi recusada.");
            txtPalavraPasse.Clear();
            txtPalavraPasse.Focus();
        }
    }
}
