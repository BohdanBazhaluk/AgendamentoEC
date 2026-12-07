using System;
using System.Data;
using EscolaConducao.Modelos;

namespace EscolaConducao.Dados
{
    public static class AgendamentoDados
    {
        public static DataTable ListarEntre(Ligacao bd, DateTime inicio, DateTime fim, int? idAluno)
        {
            return bd.Consultar(@"
                SELECT aa.id_agendamento, aa.id_categoria, aa.id_bloco, aa.data,
                       CAST(b.hora_inicio AS VARCHAR(5)) AS hora,
                       aa.tipo_aula, c.sigla AS categoria, i.nome AS instrutor,
                       v.matricula AS veiculo, aa.estado,
                       (SELECT COUNT(*)
                        FROM Agendamento_Inscricao ai
                        WHERE ai.id_agendamento = aa.id_agendamento) AS alunos
                FROM Agendamento_Aula aa
                JOIN Bloco_Horario b ON b.id_bloco = aa.id_bloco
                JOIN Categoria_Carta c ON c.id_categoria = aa.id_categoria
                JOIN Instrutor i ON i.id_instrutor = aa.id_instrutor
                LEFT JOIN Veiculo v ON v.id_veiculo = aa.id_veiculo
                WHERE aa.data BETWEEN @inicio AND @fim
                  AND (@id_aluno IS NULL OR EXISTS (SELECT *
                                                    FROM Agendamento_Inscricao ai
                                                    JOIN Inscricao ins ON ins.id_inscricao = ai.id_inscricao
                                                    WHERE ai.id_agendamento = aa.id_agendamento
                                                      AND ins.id_aluno = @id_aluno))
                ORDER BY aa.data, b.hora_inicio, aa.id_agendamento",
                Ligacao.Parametro("@inicio", inicio),
                Ligacao.Parametro("@fim", fim),
                Ligacao.Parametro("@id_aluno", idAluno));
        }

        public static DataTable ListarAlunos(Ligacao bd, int idAgendamento)
        {
            return bd.Consultar(@"
                SELECT ai.id_inscricao, a.nome AS aluno, p.nome AS pacote,
                       ar.presenca, ar.nota_instrutor, ar.observacoes
                FROM Agendamento_Inscricao ai
                JOIN Inscricao i ON i.id_inscricao = ai.id_inscricao
                JOIN Aluno a ON a.id_aluno = i.id_aluno
                JOIN Pacote p ON p.id_pacote = i.id_pacote
                LEFT JOIN Aula_Realizada ar ON ar.id_agendamento = ai.id_agendamento
                                           AND ar.id_inscricao = ai.id_inscricao
                WHERE ai.id_agendamento = @id_agendamento
                ORDER BY a.nome",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
        }

        public static Agendamento Obter(Ligacao bd, int idAgendamento)
        {
            DataTable tabela = bd.Consultar(@"
                SELECT id_categoria, id_bloco, data, tipo_aula, estado
                FROM Agendamento_Aula
                WHERE id_agendamento = @id_agendamento",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
            if (tabela.Rows.Count == 0)
                return null;

            DataRow linha = tabela.Rows[0];
            return new Agendamento
            {
                Id = idAgendamento,
                IdCategoria = Convert.ToInt32(linha["id_categoria"]),
                IdBloco = Convert.ToInt32(linha["id_bloco"]),
                Data = Convert.ToDateTime(linha["data"]),
                TipoAula = Convert.ToString(linha["tipo_aula"]),
                Estado = Convert.ToString(linha["estado"])
            };
        }

        public static bool InstrutorOcupado(Ligacao bd, int idInstrutor, DateTime data, int idBloco)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Aula
                WHERE id_instrutor = @id_instrutor AND data = @data AND id_bloco = @id_bloco
                  AND estado = 'Marcado'",
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@id_bloco", idBloco)) > 0;
        }

        public static bool VeiculoOcupado(Ligacao bd, int idVeiculo, DateTime data, int idBloco)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Aula
                WHERE id_veiculo = @id_veiculo AND data = @data AND id_bloco = @id_bloco
                  AND estado = 'Marcado'",
                Ligacao.Parametro("@id_veiculo", idVeiculo),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@id_bloco", idBloco)) > 0;
        }

        public static bool AlunoOcupado(Ligacao bd, int idAluno, DateTime data, int idBloco)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Inscricao ai
                JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
                JOIN Inscricao i ON i.id_inscricao = ai.id_inscricao
                WHERE i.id_aluno = @id_aluno AND aa.data = @data AND aa.id_bloco = @id_bloco
                  AND aa.estado = 'Marcado'",
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@id_bloco", idBloco)) > 0;
        }

        public static bool EstaNaAula(Ligacao bd, int idAgendamento, int idInscricao)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Inscricao
                WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao)) > 0;
        }

        public static int ContarAlunos(Ligacao bd, int idAgendamento)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Agendamento_Inscricao WHERE id_agendamento = @id_agendamento",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
        }

        public static int ContarAulasDaInscricao(Ligacao bd, int idInscricao, string tipoAula)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Inscricao ai
                JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
                WHERE ai.id_inscricao = @id_inscricao AND aa.tipo_aula = @tipo_aula
                  AND aa.estado = 'Marcado'",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@tipo_aula", tipoAula));
        }

        public static int ContarAulasPorDar(Ligacao bd, int idInscricao, DateTime hoje)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Agendamento_Inscricao ai
                JOIN Agendamento_Aula aa ON aa.id_agendamento = ai.id_agendamento
                WHERE ai.id_inscricao = @id_inscricao AND aa.estado = 'Marcado' AND aa.data >= @hoje
                  AND NOT EXISTS (SELECT * FROM Aula_Realizada ar
                                  WHERE ar.id_agendamento = ai.id_agendamento
                                    AND ar.id_inscricao = ai.id_inscricao)",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@hoje", hoje));
        }

        public static int Inserir(Ligacao bd, int idCategoria, int idInstrutor, int? idVeiculo, int idBloco, DateTime data, string tipoAula)
        {
            return bd.Inserir(@"
                INSERT INTO Agendamento_Aula (id_categoria, id_instrutor, id_veiculo, id_bloco, data, tipo_aula)
                VALUES (@id_categoria, @id_instrutor, @id_veiculo, @id_bloco, @data, @tipo_aula)",
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@id_veiculo", idVeiculo),
                Ligacao.Parametro("@id_bloco", idBloco),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@tipo_aula", tipoAula));
        }

        public static void InserirAluno(Ligacao bd, int idAgendamento, int idInscricao, int idCategoria)
        {
            bd.Executar(@"
                INSERT INTO Agendamento_Inscricao (id_agendamento, id_inscricao, id_categoria)
                VALUES (@id_agendamento, @id_inscricao, @id_categoria)",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_categoria", idCategoria));
        }

        public static void RemoverAluno(Ligacao bd, int idAgendamento, int idInscricao)
        {
            bd.Executar(@"
                DELETE FROM Agendamento_Inscricao
                WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static void Cancelar(Ligacao bd, int idAgendamento)
        {
            bd.Executar(
                "UPDATE Agendamento_Aula SET estado = 'Cancelado' WHERE id_agendamento = @id_agendamento",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
        }
    }
}
