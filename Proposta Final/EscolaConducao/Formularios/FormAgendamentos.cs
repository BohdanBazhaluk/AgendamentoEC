using System;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormAgendamentos : Form
    {
        public FormAgendamentos()
        {
            InitializeComponent();
        }

        private void FormAgendamentos_Load(object sender, EventArgs e)
        {
            cmbTipo.Items.AddRange(TipoAula.Todos);
            cmbTipo.SelectedItem = TipoAula.Pratica;
            Controlos.PreencherCombo(cmbInstrutor, CatalogoServico.Instrutores(), "id_instrutor", "nome");
            Controlos.PreencherCombo(cmbBloco, CatalogoServico.Blocos(), "id_bloco", "horario");
            Controlos.PreencherCombo(cmbCategoria, CatalogoServico.Categorias(), "id_categoria", "sigla");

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

        private void RecarregarAulas(int idAula)
        {
            CarregarAulas();
            Controlos.Selecionar(dgvAulas, "id_agendamento", idAula);
        }

        private void dtpDia_ValueChanged(object sender, EventArgs e)
        {
            CarregarAulas();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbVeiculo.Enabled = (string)cmbTipo.SelectedItem == TipoAula.Pratica;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            if (idCategoria == null)
                return;

            Controlos.PreencherCombo(cmbVeiculo, CatalogoServico.VeiculosDaCategoria(idCategoria.Value), "id_veiculo", "descricao");
            Controlos.PreencherCombo(cmbAluno, InscricaoServico.ListarAtivasDaCategoria(idCategoria.Value), "id_inscricao", "descricao");
        }

        private void dgvAulas_SelectionChanged(object sender, EventArgs e)
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            if (idAula == null)
            {
                dgvAlunosAula.DataSource = null;
                cmbOutroAluno.DataSource = null;
                return;
            }

            Controlos.MostrarGrelha(dgvAlunosAula, AgendamentoServico.ListarAlunos(idAula.Value),
                "aluno", "Aluno",
                "pacote", "Pacote");

            int idCategoria = Convert.ToInt32(dgvAulas.SelectedRows[0].Cells["id_categoria"].Value);
            Controlos.PreencherCombo(cmbOutroAluno, InscricaoServico.ListarAtivasDaCategoria(idCategoria), "id_inscricao", "descricao");
        }

        private void btnMarcar_Click(object sender, EventArgs e)
        {
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            int? idInstrutor = Controlos.IdEscolhido(cmbInstrutor);
            int? idBloco = Controlos.IdEscolhido(cmbBloco);
            int? idInscricao = Controlos.IdEscolhido(cmbAluno);
            if (idCategoria == null || idInstrutor == null || idBloco == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha a categoria, o instrutor, o bloco e o aluno.");
                return;
            }

            string tipo = (string)cmbTipo.SelectedItem;
            int? idVeiculo = tipo == TipoAula.Pratica ? Controlos.IdEscolhido(cmbVeiculo) : null;

            int idAula = 0;
            bool marcada = Controlos.Executar(() => idAula = AgendamentoServico.MarcarAula(
                tipo, idCategoria.Value, idInstrutor.Value, idVeiculo, idBloco.Value, dtpDia.Value, idInscricao.Value));
            if (marcada)
                RecarregarAulas(idAula);
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            int? idInscricao = Controlos.IdEscolhido(cmbOutroAluno);
            if (idAula == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha a aula e o aluno.");
                return;
            }

            if (Controlos.Executar(() => AgendamentoServico.AdicionarAluno(idAula.Value, idInscricao.Value)))
                RecarregarAulas(idAula.Value);
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            int? idInscricao = Controlos.IdSelecionado(dgvAlunosAula, "id_inscricao");
            if (idAula == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha a aula e o aluno a retirar.");
                return;
            }

            if (Controlos.Executar(() => AgendamentoServico.RemoverAluno(idAula.Value, idInscricao.Value)))
                RecarregarAulas(idAula.Value);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            int? idAula = Controlos.IdSelecionado(dgvAulas, "id_agendamento");
            if (idAula == null)
            {
                Controlos.Aviso("Escolha a aula a cancelar.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Cancelar a aula selecionada?", "Escola de Condução",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes)
                return;

            if (Controlos.Executar(() => AgendamentoServico.CancelarAula(idAula.Value)))
                RecarregarAulas(idAula.Value);
        }
    }
}
