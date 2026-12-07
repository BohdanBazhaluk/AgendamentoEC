using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    static class Controlos
    {
        private const string Titulo = "Escola de Condução";
        private const string Todos = "Todos";

        public static readonly string FicheiroDeErros =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erros.log");

        public static void MostrarGrelha(DataGridView grelha, DataTable dados, params string[] colunasETitulos)
        {
            grelha.DataSource = dados;

            foreach (DataGridViewColumn coluna in grelha.Columns)
                coluna.Visible = false;

            for (int i = 0; i < colunasETitulos.Length; i += 2)
            {
                DataGridViewColumn coluna = grelha.Columns[colunasETitulos[i]];
                coluna.HeaderText = colunasETitulos[i + 1];
                coluna.DisplayIndex = i / 2;
                coluna.Visible = true;
                if (coluna.ValueType == typeof(DateTime))
                    coluna.DefaultCellStyle.Format = TemHoras(dados, coluna.Name) ? "g" : "d";
            }
        }

        private static bool TemHoras(DataTable dados, string coluna)
        {
            foreach (DataRow linha in dados.Rows)
            {
                if (linha[coluna] != DBNull.Value && Convert.ToDateTime(linha[coluna]).TimeOfDay != TimeSpan.Zero)
                    return true;
            }
            return false;
        }

        public static int? IdSelecionado(DataGridView grelha, string colunaId)
        {
            if (grelha.SelectedRows.Count == 0)
                return null;
            return Convert.ToInt32(grelha.SelectedRows[0].Cells[colunaId].Value);
        }

        public static void Selecionar(DataGridView grelha, string colunaId, int id)
        {
            foreach (DataGridViewRow linha in grelha.Rows)
            {
                if (Convert.ToInt32(linha.Cells[colunaId].Value) == id)
                {
                    grelha.CurrentCell = PrimeiraCelulaVisivel(linha);
                    return;
                }
            }
        }

        private static DataGridViewCell PrimeiraCelulaVisivel(DataGridViewRow linha)
        {
            foreach (DataGridViewCell celula in linha.Cells)
            {
                if (celula.Visible)
                    return celula;
            }
            return null;
        }

        public static void PreencherCombo(ComboBox combo, DataTable dados, string colunaId, string colunaTexto)
        {
            combo.DisplayMember = colunaTexto;
            combo.ValueMember = colunaId;
            combo.DataSource = dados;
        }

        public static int? IdEscolhido(ComboBox combo)
        {
            DataRowView linha = combo.SelectedItem as DataRowView;
            if (linha == null)
                return null;
            return Convert.ToInt32(linha[combo.ValueMember]);
        }

        public static void PreencherFiltro(ComboBox combo, IEnumerable<string> valores)
        {
            combo.Items.Clear();
            combo.Items.Add(Todos);
            foreach (string valor in valores)
                combo.Items.Add(valor);
            combo.SelectedIndex = 0;
        }

        public static IEnumerable<string> Textos(DataTable dados, string coluna)
        {
            foreach (DataRow linha in dados.Rows)
                yield return Convert.ToString(linha[coluna]);
        }

        public static string FiltroIgual(string coluna, ComboBox combo)
        {
            if (combo.SelectedIndex <= 0)
                return "";
            return coluna + " = '" + Convert.ToString(combo.SelectedItem).Replace("'", "''") + "'";
        }

        public static string FiltroTexto(string texto, params string[] colunas)
        {
            texto = (texto ?? "").Trim();
            if (texto == "")
                return "";

            string procurado = "'%" + EscaparParaLike(texto) + "%'";
            List<string> partes = new List<string>();
            foreach (string coluna in colunas)
                partes.Add(coluna + " LIKE " + procurado);
            return "(" + string.Join(" OR ", partes) + ")";
        }

        public static void Filtrar(DataTable dados, params string[] filtros)
        {
            if (dados == null)
                return;

            List<string> usados = new List<string>();
            foreach (string filtro in filtros)
            {
                if (filtro != "")
                    usados.Add(filtro);
            }
            dados.DefaultView.RowFilter = string.Join(" AND ", usados);
        }

        private static string EscaparParaLike(string texto)
        {
            System.Text.StringBuilder escapado = new System.Text.StringBuilder();
            foreach (char letra in texto)
            {
                if (letra == '[' || letra == ']' || letra == '%' || letra == '*')
                    escapado.Append('[').Append(letra).Append(']');
                else if (letra == '\'')
                    escapado.Append("''");
                else
                    escapado.Append(letra);
            }
            return escapado.ToString();
        }

        public static string ResumoDaInscricao(Inscricao inscricao, decimal pago)
        {
            return "Preço do pacote: " + inscricao.PrecoPacote.ToString("N2") + " €" +
                "     Pago: " + pago.ToString("N2") + " €" +
                "     Em falta: " + (inscricao.PrecoPacote - pago).ToString("N2") + " €" +
                "     Licença válida até " + inscricao.ValidadeLicenca.ToShortDateString();
        }

        public static bool Executar(Action operacao)
        {
            try
            {
                operacao();
                return true;
            }
            catch (RegraNegocioException ex)
            {
                Aviso(ex.Message);
            }
            catch (DbException ex)
            {
                RegistarErro(ex);
                MessageBox.Show("Erro na base de dados:\n" + ex.Message, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public static void Aviso(string mensagem)
        {
            MessageBox.Show(mensagem, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Informar(string mensagem)
        {
            MessageBox.Show(mensagem, Titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ErroInesperado(Exception erro)
        {
            RegistarErro(erro);
            MessageBox.Show(
                "Ocorreu um erro inesperado. Ficou registado em " + FicheiroDeErros + ".\n\n" + erro.Message,
                Titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void RegistarErro(Exception erro)
        {
            string utilizador = Sessao.Atual == null ? "sem sessão" : Sessao.Atual.Nome;
            string registo = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + utilizador + "] " + erro +
                Environment.NewLine + Environment.NewLine;

            try
            {
                File.AppendAllText(FicheiroDeErros, registo);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
