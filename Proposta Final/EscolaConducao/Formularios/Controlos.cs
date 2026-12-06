using System;
using System.Data;
using System.Data.Common;
using System.Windows.Forms;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    static class Controlos
    {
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
            }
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
                MessageBox.Show("Erro na base de dados:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public static void Aviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Escola de Condução", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
