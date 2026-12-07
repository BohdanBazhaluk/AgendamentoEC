using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormAuditoria : Form
    {
        private const int DiasMostradosAoAbrir = 7;

        public FormAuditoria()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        private void FormAuditoria_Load(object sender, EventArgs e)
        {
            dtpDe.Value = DateTime.Today.AddDays(-DiasMostradosAoAbrir);
            Carregar();
        }

        private void Carregar()
        {
            Controlos.MostrarGrelha(dgvAuditoria, AuditoriaServico.Listar(dtpDe.Value, dtpAte.Value),
                "data_hora", "Data e hora",
                "utilizador", "Utilizador",
                "perfil", "Perfil",
                "operacao", "Operação",
                "entidade", "Tabela",
                "id_registo", "Registo",
                "detalhe", "Detalhe");
            dgvAuditoria.Columns["data_hora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            Filtrar();
        }

        private void Filtrar()
        {
            Controlos.Filtrar(dgvAuditoria.DataSource as DataTable,
                Controlos.FiltroTexto(txtPesquisa.Text, "utilizador", "perfil", "operacao", "entidade", "detalhe"));
        }

        private void dtpDe_ValueChanged(object sender, EventArgs e)
        {
            Carregar();
        }

        private void dtpAte_ValueChanged(object sender, EventArgs e)
        {
            Carregar();
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }
    }
}
