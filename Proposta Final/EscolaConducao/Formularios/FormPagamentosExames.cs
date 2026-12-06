using System;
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

            Controlos.PreencherCombo(cmbInscricao, InscricaoServico.Listar(), "id_inscricao", "descricao");
        }

        private void cmbInscricao_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            if (idInscricao == null)
                return;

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

            Inscricao inscricao = InscricaoServico.Obter(idInscricao);
            decimal pago = PagamentoServico.TotalPago(idInscricao);
            lblResumo.Text =
                "Preço do pacote: " + inscricao.PrecoPacote.ToString("N2") + " €" +
                "     Pago: " + pago.ToString("N2") + " €" +
                "     Em falta: " + (inscricao.PrecoPacote - pago).ToString("N2") + " €" +
                "     Licença válida até " + inscricao.ValidadeLicenca.ToShortDateString();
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
