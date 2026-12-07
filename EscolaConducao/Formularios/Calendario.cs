using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using EscolaConducao.Modelos;
using EscolaConducao.Servicos;

namespace EscolaConducao.Formularios
{
    class BlocoDoCalendario
    {
        public DateTime Dia { get; set; }
        public int IdBloco { get; set; }
        public string Horario { get; set; }
        public int? IdAula { get; set; }
        public bool Livre { get; set; }
    }

    static class Calendario
    {
        private const int DiasDaSemana = 7;

        public static DateTime Segunda(DateTime dia)
        {
            return dia.Date.AddDays(1 - Relogio.DiaDaSemana(dia));
        }

        public static string Semana(DateTime dia)
        {
            DateTime segunda = Segunda(dia);
            return "Semana de " + segunda.ToString("dd/MM") + " a " + segunda.AddDays(DiasDaSemana - 1).ToString("dd/MM/yyyy");
        }

        public static void Mostrar(DataGridView grelha, DateTime dia, DataTable blocos, DataTable aulas,
            Func<DateTime, DataTable> instrutoresLivres)
        {
            BlocoDoCalendario escolhido = Escolhido(grelha);
            DateTime segunda = Segunda(dia);

            grelha.Columns.Clear();
            grelha.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            NovaColuna(grelha, "Bloco", 60);
            for (int i = 0; i < DiasDaSemana; i++)
                NovaColuna(grelha, segunda.AddDays(i).ToString("ddd dd/MM"), 100);

            foreach (DataRow bloco in blocos.Rows)
                grelha.Rows[grelha.Rows.Add()].Cells[0].Value = bloco["horario"];

            for (int i = 0; i < DiasDaSemana; i++)
            {
                DateTime data = segunda.AddDays(i);
                DataTable livres = instrutoresLivres(data);

                for (int linha = 0; linha < blocos.Rows.Count; linha++)
                {
                    int idBloco = Convert.ToInt32(blocos.Rows[linha]["id_bloco"]);
                    List<DataRow> aulasDoBloco = AulasMarcadas(aulas, data, idBloco);
                    bool livre = data >= Relogio.Hoje && livres.Select("id_bloco = " + idBloco).Length > 0
                        && (Sessao.EFuncionario || aulasDoBloco.Count == 0);

                    Preencher(grelha.Rows[linha].Cells[i + 1], new BlocoDoCalendario
                    {
                        Dia = data,
                        IdBloco = idBloco,
                        Horario = Convert.ToString(blocos.Rows[linha]["horario"]),
                        IdAula = aulasDoBloco.Count > 0 ? Convert.ToInt32(aulasDoBloco[0]["id_agendamento"]) : (int?)null,
                        Livre = livre
                    }, aulasDoBloco);
                }
            }

            foreach (DataGridViewRow linha in grelha.Rows)
                linha.Height = AlturaDaLinha(grelha, linha);

            Escolher(grelha, escolhido);
        }

        public static BlocoDoCalendario Escolhido(DataGridView grelha)
        {
            return grelha.CurrentCell == null ? null : grelha.CurrentCell.Tag as BlocoDoCalendario;
        }

        public static string Descricao(BlocoDoCalendario bloco)
        {
            if (bloco == null)
                return "Escolha um bloco no calendário.";
            return bloco.Dia.ToString("dddd, dd/MM/yyyy") + ", " + bloco.Horario;
        }

        public static void MostrarLivres(BlocoDoCalendario bloco, int? idCategoria, ComboBox instrutores, ComboBox veiculos)
        {
            if (bloco == null || idCategoria == null)
            {
                instrutores.DataSource = null;
                veiculos.DataSource = null;
                return;
            }

            DataView livres = new DataView(CatalogoServico.InstrutoresLivres(bloco.Dia));
            livres.RowFilter = "id_bloco = " + bloco.IdBloco;
            Controlos.PreencherCombo(instrutores, livres.ToTable(), "id_instrutor", "nome");
            Controlos.PreencherCombo(veiculos,
                CatalogoServico.VeiculosLivres(idCategoria.Value, bloco.Dia, bloco.IdBloco), "id_veiculo", "descricao");
        }

        private static List<DataRow> AulasMarcadas(DataTable aulas, DateTime data, int idBloco)
        {
            List<DataRow> marcadas = new List<DataRow>();
            foreach (DataRow aula in aulas.Rows)
            {
                if (Convert.ToDateTime(aula["data"]) == data
                    && Convert.ToInt32(aula["id_bloco"]) == idBloco
                    && Convert.ToString(aula["estado"]) == EstadoAgendamento.Marcado)
                    marcadas.Add(aula);
            }
            return marcadas;
        }

        private static void NovaColuna(DataGridView grelha, string titulo, int peso)
        {
            DataGridViewColumn coluna = grelha.Columns[grelha.Columns.Add("coluna" + grelha.Columns.Count, titulo)];
            coluna.SortMode = DataGridViewColumnSortMode.NotSortable;
            coluna.FillWeight = peso;
        }

        private static void Preencher(DataGridViewCell celula, BlocoDoCalendario bloco, List<DataRow> aulas)
        {
            List<string> linhas = new List<string>();
            foreach (DataRow aula in aulas)
                linhas.Add(TextoDaAula(aula));
            if (bloco.Livre)
                linhas.Add(aulas.Count == 0 ? "Livre" : "+ livre");

            celula.Tag = bloco;
            celula.Value = string.Join("\n", linhas);
            celula.ToolTipText = Convert.ToString(celula.Value);

            if (aulas.Count > 0)
                Pintar(celula, Tema.BlocoComAula, Tema.BlocoComAulaSelecionado);
            else if (bloco.Livre)
                Pintar(celula, Tema.BlocoLivre, Tema.BlocoLivreSelecionado);
            else
                Pintar(celula, Tema.BlocoIndisponivel, Tema.BlocoIndisponivelSelecionado);
        }

        private static string TextoDaAula(DataRow aula)
        {
            string texto = aula["tipo_aula"] + " " + aula["categoria"] + " (" + aula["alunos"] + ")\n" + aula["instrutor"];
            if (aula["veiculo"] != DBNull.Value)
                texto += ", " + aula["veiculo"];
            return texto;
        }

        private static int AlturaDaLinha(DataGridView grelha, DataGridViewRow linha)
        {
            int linhasDeTexto = 1;
            foreach (DataGridViewCell celula in linha.Cells)
                linhasDeTexto = Math.Max(linhasDeTexto, Convert.ToString(celula.Value).Split('\n').Length);
            return linhasDeTexto * (grelha.Font.Height + 2) + 8;
        }

        private static void Pintar(DataGridViewCell celula, Color cor, Color corSelecionada)
        {
            celula.Style.BackColor = cor;
            celula.Style.SelectionBackColor = corSelecionada;
            celula.Style.SelectionForeColor = Tema.Texto;
        }

        private static void Escolher(DataGridView grelha, BlocoDoCalendario anterior)
        {
            if (anterior == null)
                return;

            foreach (DataGridViewRow linha in grelha.Rows)
            {
                foreach (DataGridViewCell celula in linha.Cells)
                {
                    BlocoDoCalendario bloco = celula.Tag as BlocoDoCalendario;
                    if (bloco != null && bloco.Dia == anterior.Dia && bloco.IdBloco == anterior.IdBloco)
                    {
                        grelha.CurrentCell = celula;
                        return;
                    }
                }
            }
        }
    }
}
