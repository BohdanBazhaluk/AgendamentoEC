using System;
using System.Data;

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
    }
}
