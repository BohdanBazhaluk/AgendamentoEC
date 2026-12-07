using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormPagamentosExames : Form
    {
        public FormPagamentosExames()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            Tema.BotaoDePerigo(btnAnular);
        }

        private void FormPagamentosExames_Load(object sender, EventArgs e)
        {
            cmbMetodo.Items.AddRange(MetodoPagamento.Todos);
            cmbMetodo.SelectedIndex = 0;
            cmbEstado.Items.AddRange(EstadoPagamento.AoRegistar);
            cmbEstado.SelectedIndex = 0;
            cmbTipo.Items.AddRange(TipoExame.Todos);
            cmbTipo.SelectedIndex = 0;
            cmbResultado.Items.AddRange(ResultadoExame.Todos);
            cmbResultado.SelectedIndex = 0;

            Controlos.PreencherFiltro(cmbFiltroEstado, EstadoInscricao.Todos);
            Controlos.PreencherFiltro(cmbFiltroPagamento, EstadoPagamento.Todos);
            Controlos.PreencherFiltro(cmbFiltroResultado, ResultadoExame.Todos);
            Controlos.PreencherCombo(cmbInscricao, InscricaoServico.Listar(), "id_inscricao", "descricao");
        }

        private void FiltrarInscricoes()
        {
            Controlos.Filtrar(cmbInscricao.DataSource as DataTable,
                Controlos.FiltroTexto(txtPesquisa.Text, "aluno", "nif"),
                Controlos.FiltroIgual("estado_inscricao", cmbFiltroEstado));
            MostrarInscricao();
        }

        private void MostrarInscricao()
        {
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            if (idInscricao == null)
            {
                cmbCategoria.DataSource = null;
                dgvPagamentos.DataSource = null;
                dgvExames.DataSource = null;
                lblResumo.Text = "Escolha uma inscrição.";
                return;
            }

            Controlos.PreencherCombo(cmbCategoria, InscricaoServico.Categorias(idInscricao.Value), "id_categoria", "sigla");
            CarregarPagamentos(idInscricao.Value);
            CarregarExames(idInscricao.Value);
        }

        private void CarregarPagamentos(int idInscricao)
        {
            Controlos.MostrarGrelha(dgvPagamentos, PagamentoServico.ListarDaInscricao(idInscricao),
                "data_pagamento", "Data",
                "valor", "Valor (€)",
                "metodo_pagamento", "Método",
                "estado_pagamento", "Estado");
            FiltrarPagamentos();

            lblResumo.Text = Controlos.ResumoDaInscricao(
                InscricaoServico.Obter(idInscricao), PagamentoServico.TotalPago(idInscricao));
        }

        private void CarregarExames(int idInscricao)
        {
            Controlos.MostrarGrelha(dgvExames, ExameServico.ListarDaInscricao(idInscricao),
                "categoria", "Categoria",
                "tipo_exame", "Tipo",
                "data_hora", "Data e hora",
                "centro_exame", "Centro",
                "taxa_imt_paga", "Taxa IMT paga",
                "resultado", "Resultado");
            FiltrarExames();
        }

        private void FiltrarPagamentos()
        {
            Controlos.Filtrar(dgvPagamentos.DataSource as DataTable,
                Controlos.FiltroIgual("estado_pagamento", cmbFiltroPagamento));
        }

        private void FiltrarExames()
        {
            Controlos.Filtrar(dgvExames.DataSource as DataTable,
                Controlos.FiltroIgual("resultado", cmbFiltroResultado));
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            FiltrarInscricoes();
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarInscricoes();
        }

        private void cmbFiltroPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarPagamentos();
        }

        private void cmbFiltroResultado_SelectedIndexChanged(object sender, EventArgs e)
        {
            FiltrarExames();
        }

        private void cmbInscricao_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarInscricao();
        }

        private void btnRegistarPagamento_Click(object sender, EventArgs e)
        {
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            if (idInscricao == null)
            {
                Controlos.Aviso("Escolha a inscrição.");
                return;
            }

            bool registado = Controlos.Executar(() => PagamentoServico.Registar(
                idInscricao.Value, numValor.Value, (string)cmbMetodo.SelectedItem, (string)cmbEstado.SelectedItem));
            if (!registado)
                return;

            numValor.Value = 0;
            CarregarPagamentos(idInscricao.Value);
        }

        private void btnMarcarPago_Click(object sender, EventArgs e)
        {
            int? idPagamento = Controlos.IdSelecionado(dgvPagamentos, "id_pagamento");
            if (idPagamento == null)
            {
                Controlos.Aviso("Escolha o pagamento.");
                return;
            }

            if (Controlos.Executar(() => PagamentoServico.MarcarComoPago(idPagamento.Value)))
                CarregarPagamentos(Controlos.IdEscolhido(cmbInscricao).Value);
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            int? idPagamento = Controlos.IdSelecionado(dgvPagamentos, "id_pagamento");
            if (idPagamento == null)
            {
                Controlos.Aviso("Escolha o pagamento.");
                return;
            }

            if (Controlos.Executar(() => PagamentoServico.Anular(idPagamento.Value)))
                CarregarPagamentos(Controlos.IdEscolhido(cmbInscricao).Value);
        }

        private void btnMarcarExame_Click(object sender, EventArgs e)
        {
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            if (idInscricao == null || idCategoria == null)
            {
                Controlos.Aviso("Escolha a inscrição e a categoria do exame.");
                return;
            }

            DateTime dataHora = dtpExame.Value.Date.AddHours(dtpExame.Value.Hour).AddMinutes(dtpExame.Value.Minute);

            bool marcado = Controlos.Executar(() => ExameServico.Marcar(
                idInscricao.Value, idCategoria.Value, (string)cmbTipo.SelectedItem, dataHora, txtCentro.Text, chkTaxaPaga.Checked));
            if (marcado)
                CarregarExames(idInscricao.Value);
        }

        private void btnGuardarResultado_Click(object sender, EventArgs e)
        {
            int? idExame = Controlos.IdSelecionado(dgvExames, "id_exame");
            if (idExame == null)
            {
                Controlos.Aviso("Escolha o exame.");
                return;
            }

            if (Controlos.Executar(() => ExameServico.RegistarResultado(idExame.Value, (string)cmbResultado.SelectedItem)))
                CarregarExames(Controlos.IdEscolhido(cmbInscricao).Value);
        }

        private void btnTaxaPaga_Click(object sender, EventArgs e)
        {
            int? idExame = Controlos.IdSelecionado(dgvExames, "id_exame");
            if (idExame == null)
            {
                Controlos.Aviso("Escolha o exame.");
                return;
            }

            if (Controlos.Executar(() => ExameServico.RegistarTaxaPaga(idExame.Value)))
                CarregarExames(Controlos.IdEscolhido(cmbInscricao).Value);
        }
    }
}
