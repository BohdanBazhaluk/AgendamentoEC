using System;
using System.Drawing;
using System.Windows.Forms;

namespace EscolaConducao.Formularios
{
    static class Tema
    {
        public static readonly Color Fundo = Color.FromArgb(244, 246, 248);
        public static readonly Color Texto = Color.FromArgb(31, 41, 51);
        public static readonly Color Primaria = Color.FromArgb(31, 95, 168);
        public static readonly Color PrimariaRealcada = Color.FromArgb(23, 74, 133);
        public static readonly Color Perigo = Color.FromArgb(179, 38, 30);
        public static readonly Color PerigoRealcado = Color.FromArgb(140, 29, 23);
        public static readonly Color Sucesso = Color.FromArgb(27, 94, 32);
        public static readonly Color Desativado = Color.FromArgb(205, 211, 217);

        public static readonly Color Cabecalho = Color.FromArgb(228, 233, 238);
        public static readonly Color LinhaAlternada = Color.FromArgb(247, 249, 251);
        public static readonly Color Selecao = Color.FromArgb(207, 226, 247);
        public static readonly Color Linhas = Color.FromArgb(217, 222, 227);

        public static readonly Color BlocoLivre = Color.FromArgb(223, 243, 227);
        public static readonly Color BlocoLivreSelecionado = Color.FromArgb(160, 215, 171);
        public static readonly Color BlocoComAula = Color.FromArgb(214, 230, 250);
        public static readonly Color BlocoComAulaSelecionado = Color.FromArgb(150, 190, 240);
        public static readonly Color BlocoIndisponivel = Color.FromArgb(236, 239, 241);
        public static readonly Color BlocoIndisponivelSelecionado = Color.FromArgb(200, 206, 212);

        private static readonly Font Letra = new Font("Segoe UI", 9F);
        private static readonly Font LetraDeCabecalho = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font LetraDeTitulo = new Font("Segoe UI Semibold", 14F);

        public static void Aplicar(Form formulario)
        {
            formulario.Font = Letra;
            formulario.BackColor = Fundo;
            formulario.ForeColor = Texto;
            Estilizar(formulario.Controls);
        }

        public static void Titulo(Label rotulo)
        {
            rotulo.Font = LetraDeTitulo;
            rotulo.ForeColor = Primaria;
        }

        public static void BotaoDePerigo(Button botao)
        {
            Botao(botao, Perigo, PerigoRealcado);
        }

        public static void MostrarErro(Label rotulo, string mensagem)
        {
            rotulo.ForeColor = Perigo;
            rotulo.Text = mensagem;
        }

        public static void MostrarSucesso(Label rotulo, string mensagem)
        {
            rotulo.ForeColor = Sucesso;
            rotulo.Text = mensagem;
        }

        private static void Estilizar(Control.ControlCollection controlos)
        {
            foreach (Control controlo in controlos)
            {
                if (controlo is Button)
                    Botao((Button)controlo, Primaria, PrimariaRealcada);
                else if (controlo is DataGridView)
                    Grelha((DataGridView)controlo);
                else if (controlo is TabPage)
                    controlo.BackColor = Fundo;

                Estilizar(controlo.Controls);
            }
        }

        private static void Botao(Button botao, Color cor, Color corRealcada)
        {
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.FlatAppearance.MouseOverBackColor = corRealcada;
            botao.FlatAppearance.MouseDownBackColor = corRealcada;
            botao.ForeColor = Color.White;
            botao.Cursor = Cursors.Hand;

            EventHandler pintar = (origem, e) => botao.BackColor = botao.Enabled ? cor : Desativado;
            botao.EnabledChanged += pintar;
            pintar(botao, EventArgs.Empty);
        }

        private static void Grelha(DataGridView grelha)
        {
            grelha.BackgroundColor = Color.White;
            grelha.BorderStyle = BorderStyle.FixedSingle;
            grelha.GridColor = Linhas;

            grelha.EnableHeadersVisualStyles = false;
            grelha.ColumnHeadersDefaultCellStyle.BackColor = Cabecalho;
            grelha.ColumnHeadersDefaultCellStyle.ForeColor = Texto;
            grelha.ColumnHeadersDefaultCellStyle.SelectionBackColor = Cabecalho;
            grelha.ColumnHeadersDefaultCellStyle.SelectionForeColor = Texto;
            grelha.ColumnHeadersDefaultCellStyle.Font = LetraDeCabecalho;

            grelha.DefaultCellStyle.ForeColor = Texto;
            grelha.DefaultCellStyle.SelectionBackColor = Selecao;
            grelha.DefaultCellStyle.SelectionForeColor = Texto;
            grelha.AlternatingRowsDefaultCellStyle.BackColor = LinhaAlternada;
        }
    }
}
