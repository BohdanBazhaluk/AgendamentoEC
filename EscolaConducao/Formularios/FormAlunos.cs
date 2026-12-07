using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormAlunos : Form
    {
        private int? idAluno;

        public FormAlunos()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        private void FormAlunos_Load(object sender, EventArgs e)
        {
            Controlos.PreencherCombo(cmbPacote, CatalogoServico.Pacotes(), "id_pacote", "nome");
            cmbMetodo.Items.AddRange(MetodoPagamento.Todos);
            cmbMetodo.SelectedIndex = 0;
            cmbEstadoPagamento.Items.AddRange(EstadoPagamento.AoRegistar);
            cmbEstadoPagamento.SelectedIndex = 0;
            cmbEstadoInscricao.Items.AddRange(EstadoInscricao.Todos);

            CarregarAlunos();
        }

        private void CarregarAlunos()
        {
            Controlos.MostrarGrelha(dgvAlunos, AlunoServico.Listar(),
                "nome", "Nome",
                "nif", "NIF",
                "email", "Email",
                "telefone", "Telefone",
                "data_nascimento", "Data de nascimento");
            Filtrar();
        }

        private void Filtrar()
        {
            Controlos.Filtrar(dgvAlunos.DataSource as DataTable,
                Controlos.FiltroTexto(txtPesquisa.Text, "nome", "nif", "email"));
        }

        private void CarregarInscricoes()
        {
            Controlos.MostrarGrelha(dgvInscricoes, InscricaoServico.ListarDoAluno(idAluno.Value),
                "pacote", "Pacote",
                "num_licenca_aprendizagem", "N.º da licença",
                "data_licenca", "Data da licença",
                "validade_licenca", "Válida até",
                "estado_inscricao", "Estado");
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void dgvAlunos_SelectionChanged(object sender, EventArgs e)
        {
            idAluno = Controlos.IdSelecionado(dgvAlunos, "id_aluno");
            if (idAluno == null)
            {
                LimparAluno();
                return;
            }

            DataGridViewRow linha = dgvAlunos.SelectedRows[0];
            txtNome.Text = Convert.ToString(linha.Cells["nome"].Value);
            txtNif.Text = Convert.ToString(linha.Cells["nif"].Value);
            txtEmail.Text = Convert.ToString(linha.Cells["email"].Value);
            txtTelefone.Text = Convert.ToString(linha.Cells["telefone"].Value);
            dtpNascimento.Value = Convert.ToDateTime(linha.Cells["data_nascimento"].Value);
            txtUtilizador.Text = UtilizadorServico.NomeDoAluno(idAluno.Value);
            txtPalavraPasse.Clear();

            CarregarInscricoes();
        }

        private void dgvInscricoes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInscricoes.SelectedRows.Count == 0)
                return;
            cmbEstadoInscricao.SelectedItem = Convert.ToString(dgvInscricoes.SelectedRows[0].Cells["estado_inscricao"].Value);
        }

        private void LimparAluno()
        {
            txtNome.Clear();
            txtNif.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
            txtUtilizador.Clear();
            txtPalavraPasse.Clear();
            dtpNascimento.Value = DateTime.Today.AddYears(-18);
            dgvInscricoes.DataSource = null;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            dgvAlunos.ClearSelection();
            idAluno = null;
            LimparAluno();
            txtNome.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            int idGuardado = 0;
            if (!Controlos.Executar(() => idGuardado = GuardarAluno()))
                return;

            txtPesquisa.Clear();
            CarregarAlunos();
            Controlos.Selecionar(dgvAlunos, "id_aluno", idGuardado);
        }

        private int GuardarAluno()
        {
            if (idAluno == null)
                return AlunoServico.Criar(txtNome.Text, txtNif.Text, txtEmail.Text, txtTelefone.Text, dtpNascimento.Value);

            AlunoServico.Atualizar(idAluno.Value, txtNome.Text, txtNif.Text, txtEmail.Text, txtTelefone.Text, dtpNascimento.Value);
            return idAluno.Value;
        }

        private void btnAcesso_Click(object sender, EventArgs e)
        {
            if (idAluno == null)
            {
                Controlos.Aviso("Escolha o aluno.");
                return;
            }

            bool definido = Controlos.Executar(() =>
                UtilizadorServico.DefinirAcessoDoAluno(idAluno.Value, txtUtilizador.Text, txtPalavraPasse.Text));
            if (!definido)
                return;

            txtUtilizador.Text = UtilizadorServico.NomeDoAluno(idAluno.Value);
            txtPalavraPasse.Clear();
            Controlos.Informar("O aluno já pode entrar na aplicação com este utilizador e palavra-passe.");
        }

        private void btnInscrever_Click(object sender, EventArgs e)
        {
            int? idPacote = Controlos.IdEscolhido(cmbPacote);
            if (idAluno == null || idPacote == null)
            {
                Controlos.Aviso("Escolha o aluno e o pacote.");
                return;
            }

            bool inscrito = Controlos.Executar(() => InscricaoServico.Inscrever(
                idAluno.Value, idPacote.Value, txtLicenca.Text, dtpLicenca.Value,
                numValor.Value, (string)cmbMetodo.SelectedItem, (string)cmbEstadoPagamento.SelectedItem));
            if (!inscrito)
                return;

            txtLicenca.Clear();
            numValor.Value = 0;
            CarregarInscricoes();
        }

        private void btnAlterarEstado_Click(object sender, EventArgs e)
        {
            int? idInscricao = Controlos.IdSelecionado(dgvInscricoes, "id_inscricao");
            if (idInscricao == null || cmbEstadoInscricao.SelectedItem == null)
            {
                Controlos.Aviso("Escolha a inscrição e o novo estado.");
                return;
            }

            if (Controlos.Executar(() => InscricaoServico.AlterarEstado(idInscricao.Value, (string)cmbEstadoInscricao.SelectedItem)))
                CarregarInscricoes();
        }
    }
}
