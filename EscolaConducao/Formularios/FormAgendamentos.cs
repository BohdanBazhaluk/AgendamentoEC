using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormAgendamentos : Form
    {
        private const int DiasDaSemana = 7;

        private DataTable blocos;

        public FormAgendamentos()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            Tema.BotaoDePerigo(btnCancelar);
        }

        private void FormAgendamentos_Load(object sender, EventArgs e)
        {
            blocos = CatalogoServico.Blocos();
            DataTable categorias = CatalogoServico.Categorias();

            Controlos.PreencherFiltro(cmbFiltroInstrutor, Controlos.Textos(CatalogoServico.Instrutores(), "nome"));
            Controlos.PreencherFiltro(cmbFiltroCategoria, Controlos.Textos(categorias, "sigla"));
            Controlos.PreencherFiltro(cmbFiltroEstado, EstadoAgendamento.Todos);

            cmbTipo.Items.AddRange(TipoAula.Todos);
            cmbTipo.SelectedItem = TipoAula.Pratica;
            Controlos.PreencherCombo(cmbCategoria, categorias, "id_categoria", "sigla");

            MostrarSemana();
        }

        private void MostrarSemana()
        {
            DateTime segunda = Calendario.Segunda(dtpDia.Value);
            lblSemana.Text = Calendario.Semana(dtpDia.Value);
            dtpDe.Value = segunda;
            dtpAte.Value = segunda.AddDays(DiasDaSemana - 1);

            MostrarCalendario();
            CarregarAulas();
        }

        private void MostrarCalendario()
        {
            DateTime segunda = Calendario.Segunda(dtpDia.Value);
            Calendario.Mostrar(dgvCalendario, segunda, blocos,
                AgendamentoServico.ListarEntre(segunda, segunda.AddDays(DiasDaSemana - 1)),
                CatalogoServico.InstrutoresLivres);
        }

        private void CarregarAulas()
        {
            Controlos.MostrarGrelha(dgvAulas, AgendamentoServico.ListarEntre(dtpDe.Value, dtpAte.Value),
                "data", "Dia",
                "hora", "Hora",
                "tipo_aula", "Tipo",
                "categoria", "Categoria",
                "instrutor", "Instrutor",
                "veiculo", "Veículo",
                "estado", "Estado",
                "alunos", "Alunos");
            FiltrarAulas();
        }

        private void FiltrarAulas()
        {
            Controlos.Filtrar(dgvAulas.DataSource as DataTable,
                Controlos.FiltroIgual("instrutor", cmbFiltroInstrutor),
                Controlos.FiltroIgual("categoria", cmbFiltroCategoria),
                Controlos.FiltroIgual("estado", cmbFiltroEstado));
        }

        private void Recarregar(int idAula)
        {
            MostrarCalendario();
            CarregarAulas();
            Controlos.Selecionar(dgvAulas, "id_agendamento", idAula);
        }

        private void MostrarLivres()
        {
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            Calendario.MostrarLivres(Calendario.Escolhido(dgvCalendario), idCategoria, cmbInstrutor, cmbVeiculo);
            cmbVeiculo.Enabled = (string)cmbTipo.SelectedItem == TipoAula.Pratica;

            if (idCategoria != null)
                Controlos.PreencherCombo(cmbAluno, InscricaoServico.ListarAtivasDaCategoria(idCategoria.Value), "id_inscricao", "descricao");
        }

        private void dtpDia_ValueChanged(object sender, EventArgs e)
        {
            MostrarSemana();
        }

        private void btnSemanaAnterior_Click(object sender, EventArgs e)
        {
            dtpDia.Value = dtpDia.Value.AddDays(-DiasDaSemana);
        }

        private void btnSemanaSeguinte_Click(object sender, EventArgs e)
        {
            dtpDia.Value = dtpDia.Value.AddDays(DiasDaSemana);
        }

        private void dtpDe_ValueChanged(object sender, EventArgs e)
        {
            CarregarAulas();
        }

        private void dtpAte_ValueChanged(object sender, EventArgs e)
        {
            CarregarAulas();
        }

        private void cmbFiltroInstrutor_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarAulas();
        }

        private void cmbFiltroCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarAulas();
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarAulas();
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbVeiculo.Enabled = (string)cmbTipo.SelectedItem == TipoAula.Pratica;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarLivres();
        }

        private void dgvCalendario_SelectionChanged(object sender, EventArgs e)
        {
            BlocoDoCalendario bloco = Calendario.Escolhido(dgvCalendario);
            lblBloco.Text = Calendario.Descricao(bloco);
            MostrarLivres();

            if (bloco != null && bloco.IdAula != null)
                Controlos.Selecionar(dgvAulas, "id_agendamento", bloco.IdAula.Value);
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
            BlocoDoCalendario bloco = Calendario.Escolhido(dgvCalendario);
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            int? idInstrutor = Controlos.IdEscolhido(cmbInstrutor);
            int? idInscricao = Controlos.IdEscolhido(cmbAluno);
            if (bloco == null || idCategoria == null || idInstrutor == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha um bloco no calendário, a categoria, o instrutor e o aluno.");
                return;
            }

            string tipo = (string)cmbTipo.SelectedItem;
            int? idVeiculo = tipo == TipoAula.Pratica ? Controlos.IdEscolhido(cmbVeiculo) : null;

            int idAula = 0;
            bool marcada = Controlos.Executar(() => idAula = AgendamentoServico.MarcarAula(
                tipo, idCategoria.Value, idInstrutor.Value, idVeiculo, bloco.IdBloco, bloco.Dia, idInscricao.Value));
            if (marcada)
                Recarregar(idAula);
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
                Recarregar(idAula.Value);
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
                Recarregar(idAula.Value);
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
                Recarregar(idAula.Value);
        }
    }
}
