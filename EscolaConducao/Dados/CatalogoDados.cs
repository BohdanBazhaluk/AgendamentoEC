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
            return bd.Consultar(@"
                SELECT id_instrutor, nome, nif, email, num_carteira_prof, data_validade_carteira
                FROM Instrutor
                ORDER BY nome");
        }

        public static DataTable InstrutoresLivres(Ligacao bd, DateTime data, int diaSemana)
        {
            return bd.Consultar(@"
                SELECT d.id_bloco, i.id_instrutor, i.nome
                FROM Disponibilidade_Instrutor d
                JOIN Instrutor i ON i.id_instrutor = d.id_instrutor
                WHERE d.dia_semana = @dia_semana AND i.data_validade_carteira >= @data
                  AND NOT EXISTS (SELECT *
                                  FROM Agendamento_Aula aa
                                  WHERE aa.id_instrutor = d.id_instrutor AND aa.data = @data
                                    AND aa.id_bloco = d.id_bloco AND aa.estado = 'Marcado')
                ORDER BY i.nome",
                Ligacao.Parametro("@dia_semana", diaSemana),
                Ligacao.Parametro("@data", data));
        }

        public static DataTable Blocos(Ligacao bd)
        {
            return bd.Consultar(@"
                SELECT id_bloco,
                       CONCAT(CAST(hora_inicio AS VARCHAR(5)), ' - ', CAST(hora_fim AS VARCHAR(5))) AS horario
                FROM Bloco_Horario
                ORDER BY hora_inicio");
        }

        public static DataTable VeiculosLivres(Ligacao bd, int idCategoria, DateTime data, int idBloco)
        {
            return bd.Consultar(@"
                SELECT v.id_veiculo, CONCAT(v.matricula, ' - ', v.marca, ' ', v.modelo) AS descricao
                FROM Veiculo v
                WHERE v.id_categoria = @id_categoria AND v.estado = 'Ativo'
                  AND NOT EXISTS (SELECT *
                                  FROM Agendamento_Aula aa
                                  WHERE aa.id_veiculo = v.id_veiculo AND aa.data = @data
                                    AND aa.id_bloco = @id_bloco AND aa.estado = 'Marcado')
                ORDER BY v.matricula",
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@id_bloco", idBloco));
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
