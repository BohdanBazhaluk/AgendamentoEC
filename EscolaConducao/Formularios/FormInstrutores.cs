using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormInstrutores : Form
    {
        public FormInstrutores()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        private void FormInstrutores_Load(object sender, EventArgs e)
        {
            Controlos.MostrarGrelha(dgvInstrutores, CatalogoServico.Instrutores(),
                "nome", "Nome",
                "nif", "NIF",
                "email", "Email",
                "num_carteira_prof", "Carteira profissional",
                "data_validade_carteira", "Válida até");
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            Controlos.Filtrar(dgvInstrutores.DataSource as DataTable,
                Controlos.FiltroTexto(txtPesquisa.Text, "nome", "nif", "email", "num_carteira_prof"));
        }
    }
}
