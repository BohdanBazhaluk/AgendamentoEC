using System;
using System.Data;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    public partial class FormCliente : Form
    {
        private const int DiasDaSemana = 7;

        private DataTable blocos;

        public FormCliente()
        {
            InitializeComponent();
            Tema.Aplicar(this);
            Tema.Titulo(lblBoasVindas);
            Tema.BotaoDePerigo(btnDesmarcar);
        }

        private void FormCliente_Load(object sender, EventArgs e)
        {
            lblBoasVindas.Text = "Olá, " + Sessao.Atual.Nome;
            blocos = CatalogoServico.Blocos();

            cmbTipo.Items.AddRange(TipoAula.Todos);
            cmbTipo.SelectedItem = TipoAula.Pratica;
            Controlos.PreencherCombo(cmbInscricao,
                InscricaoServico.ListarDoAluno(Sessao.Atual.IdAluno.Value), "id_inscricao", "pacote");

            MostrarCalendario();
        }

        private void MostrarInscricao()
        {
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            if (idInscricao == null)
                return;

            Controlos.PreencherCombo(cmbCategoria, InscricaoServico.Categorias(idInscricao.Value), "id_categoria", "sigla");
            Controlos.MostrarGrelha(dgvPagamentos, PagamentoServico.ListarDaInscricao(idInscricao.Value),
                "data_pagamento", "Data",
                "valor", "Valor (€)",
                "metodo_pagamento", "Método",
                "estado_pagamento", "Estado");
            Controlos.MostrarGrelha(dgvExames, ExameServico.ListarDaInscricao(idInscricao.Value),
                "categoria", "Categoria",
                "tipo_exame", "Tipo",
                "data_hora", "Data e hora",
                "centro_exame", "Centro",
                "taxa_imt_paga", "Taxa IMT paga",
                "resultado", "Resultado");
            lblResumo.Text = Controlos.ResumoDaInscricao(
                InscricaoServico.Obter(idInscricao.Value), PagamentoServico.TotalPago(idInscricao.Value));
        }

        private void MostrarCalendario()
        {
            DateTime segunda = Calendario.Segunda(dtpDia.Value);
            lblSemana.Text = Calendario.Semana(dtpDia.Value);
            Calendario.Mostrar(dgvCalendario, segunda, blocos,
                AgendamentoServico.ListarEntre(segunda, segunda.AddDays(DiasDaSemana - 1)),
                CatalogoServico.InstrutoresLivres);
        }

        private void MostrarLivres()
        {
            Calendario.MostrarLivres(
                Calendario.Escolhido(dgvCalendario), Controlos.IdEscolhido(cmbCategoria), cmbInstrutor, cmbVeiculo);
            cmbVeiculo.Enabled = (string)cmbTipo.SelectedItem == TipoAula.Pratica;
        }

        private void cmbInscricao_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarInscricao();
        }

        private void dtpDia_ValueChanged(object sender, EventArgs e)
        {
            MostrarCalendario();
        }

        private void btnSemanaAnterior_Click(object sender, EventArgs e)
        {
            dtpDia.Value = dtpDia.Value.AddDays(-DiasDaSemana);
        }

        private void btnSemanaSeguinte_Click(object sender, EventArgs e)
        {
            dtpDia.Value = dtpDia.Value.AddDays(DiasDaSemana);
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
            lblBloco.Text = Calendario.Descricao(Calendario.Escolhido(dgvCalendario));
            MostrarLivres();
        }

        private void btnMarcar_Click(object sender, EventArgs e)
        {
            BlocoDoCalendario bloco = Calendario.Escolhido(dgvCalendario);
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            int? idCategoria = Controlos.IdEscolhido(cmbCategoria);
            int? idInstrutor = Controlos.IdEscolhido(cmbInstrutor);
            if (bloco == null || idInscricao == null || idCategoria == null || idInstrutor == null)
            {
                Controlos.Aviso("Escolha um bloco livre no calendário, a categoria e o instrutor.");
                return;
            }

            string tipo = (string)cmbTipo.SelectedItem;
            int? idVeiculo = tipo == TipoAula.Pratica ? Controlos.IdEscolhido(cmbVeiculo) : null;

            bool marcada = Controlos.Executar(() => AgendamentoServico.MarcarAula(
                tipo, idCategoria.Value, idInstrutor.Value, idVeiculo, bloco.IdBloco, bloco.Dia, idInscricao.Value));
            if (marcada)
                MostrarCalendario();
        }

        private void btnDesmarcar_Click(object sender, EventArgs e)
        {
            BlocoDoCalendario bloco = Calendario.Escolhido(dgvCalendario);
            int? idInscricao = Controlos.IdEscolhido(cmbInscricao);
            if (bloco == null || bloco.IdAula == null || idInscricao == null)
            {
                Controlos.Aviso("Escolha no calendário a aula a desmarcar.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Desmarcar a aula de " + Calendario.Descricao(bloco) + "?",
                "Escola de Condução", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes)
                return;

            if (Controlos.Executar(() => AgendamentoServico.DesmarcarAluno(bloco.IdAula.Value, idInscricao.Value)))
                MostrarCalendario();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            UtilizadorServico.Sair();
            Close();
        }
    }
}
