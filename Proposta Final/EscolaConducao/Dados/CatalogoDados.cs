using System;
using System.Data;
using EscolaConducao.Modelos;

namespace EscolaConducao.Dados
{
    public static class CatalogoDados
    {
        public static DataTable Categorias(Ligacao bd)
        {
            return bd.Consultar("SELECT id_categoria, sigla FROM Categoria_Carta ORDER BY sigla");
        }

        public static DataTable Pacotes(Ligacao bd)
        {
            return bd.Consultar("SELECT id_pacote, nome, preco_total FROM Pacote ORDER BY nome");
        }

        public static DataTable Instrutores(Ligacao bd)
        {
            return bd.Consultar("SELECT id_instrutor, nome FROM Instrutor ORDER BY nome");
        }

        public static DataTable Blocos(Ligacao bd)
        {
            return bd.Consultar(@"
                SELECT id_bloco,
                       CONCAT(CAST(hora_inicio AS VARCHAR(5)), ' - ', CAST(hora_fim AS VARCHAR(5))) AS horario
                FROM Bloco_Horario
                ORDER BY hora_inicio");
        }

        public static DataTable VeiculosDaCategoria(Ligacao bd, int idCategoria)
        {
            return bd.Consultar(@"
                SELECT id_veiculo, CONCAT(matricula, ' - ', marca, ' ', modelo) AS descricao
                FROM Veiculo
                WHERE id_categoria = @id_categoria
                ORDER BY matricula",
                Ligacao.Parametro("@id_categoria", idCategoria));
        }

        public static Veiculo ObterVeiculo(Ligacao bd, int idVeiculo)
        {
            DataTable tabela = bd.Consultar(
                "SELECT id_categoria, estado FROM Veiculo WHERE id_veiculo = @id_veiculo",
                Ligacao.Parametro("@id_veiculo", idVeiculo));
            if (tabela.Rows.Count == 0)
                return null;

            DataRow linha = tabela.Rows[0];
            return new Veiculo
            {
                Id = idVeiculo,
                IdCategoria = Convert.ToInt32(linha["id_categoria"]),
                Estado = Convert.ToString(linha["estado"])
            };
        }

        public static int MaxAlunosPratica(Ligacao bd, int idCategoria)
        {
            return Convert.ToInt32(bd.Escalar(
                "SELECT max_alunos_pratica FROM Categoria_Carta WHERE id_categoria = @id_categoria",
                Ligacao.Parametro("@id_categoria", idCategoria)));
        }

        public static bool CarteiraValida(Ligacao bd, int idInstrutor, DateTime data)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Instrutor WHERE id_instrutor = @id_instrutor AND data_validade_carteira >= @data",
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@data", data)) > 0;
        }

        public static bool InstrutorDisponivel(Ligacao bd, int idInstrutor, int diaSemana, int idBloco)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Disponibilidade_Instrutor
                WHERE id_instrutor = @id_instrutor AND dia_semana = @dia_semana AND id_bloco = @id_bloco",
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@dia_semana", diaSemana),
                Ligacao.Parametro("@id_bloco", idBloco)) > 0;
        }
    }
}
