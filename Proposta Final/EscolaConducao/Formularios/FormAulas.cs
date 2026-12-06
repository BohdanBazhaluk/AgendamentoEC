using System;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormAulas : Form
    {
        public FormAulas()
        {
            InitializeComponent();
        }

        private void FormAulas_Load(object sender, EventArgs e)
        {
            cmbPresenca.Items.AddRange(Presenca.Todos);
            cmbPresenca.SelectedIndex = 0;
            cmbNota.Items.AddRange(new object[] { "", "1", "2", "3", "4", "5" });
            cmbNota.SelectedIndex = 0;

            CarregarAulas();
        }

        private void CarregarAulas()
        {
            Controlos.MostrarGrelha(dgvAulas, AgendamentoServico.ListarDoDia(dtpDia.Value),
                "hora", "Hora",
                "tipo_aula", "Tipo",
                "categoria", "Categoria",
                "instrutor", "Instrutor",
                "veiculo", "Veículo",
                "estado", "Estado",
                "alunos", "Alunos");
        }

        private void CarregarAlunos()
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            if (idAula == null)
            {
                dgvAlunos.DataSource = null;
                return;
            }

            Controlos.MostrarGrelha(dgvAlunos, AgendamentoServico.ListarAlunos(idAula.Value),
                "aluno", "Aluno",
                "presenca", "Presença",
                "nota_instrutor", "Nota",
                "observacoes", "Observações");
        }

        private void dtpDia_ValueChanged(object sender, EventArgs e)
        {
            CarregarAulas();
        }

        private void dgvAulas_SelectionChanged(object sender, EventArgs e)
        {
            CarregarAlunos();
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            int? idInscricao = Controlos.IdSelecionado(dgvAlunos, "id_inscricao");
            if (idAula == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha a aula e o aluno.");
                return;
            }

            int? nota = cmbNota.SelectedIndex > 0 ? cmbNota.SelectedIndex : (int?)null;

            bool registada = Controlos.Executar(() => AulaServico.RegistarPresenca(
                idAula.Value, idInscricao.Value, (string)cmbPresenca.SelectedItem, nota, txtObservacoes.Text));
            if (!registada)
                return;

            txtObservacoes.Clear();
            cmbNota.SelectedIndex = 0;
            CarregarAlunos();
            Controlos.Selecionar(dgvAlunos, "id_inscricao", idInscricao.Value);
        }
    }
}
