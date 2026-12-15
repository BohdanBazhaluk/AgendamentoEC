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

        public static int Marcar(Ligacao bd, string tipoAula, int idCategoria, int idInstrutor, int? idVeiculo, int idBloco, DateTime data, int idInscricao)
        {
            return Convert.ToInt32(bd.ChamarSP("sp_MarcarAula",
                Ligacao.Parametro("@tipo_aula", tipoAula),
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@id_instrutor", idInstrutor),
                Ligacao.Parametro("@id_veiculo", idVeiculo),
                Ligacao.Parametro("@id_bloco", idBloco),
                Ligacao.Parametro("@data", data),
                Ligacao.Parametro("@id_inscricao", idInscricao)));
        }

        public static void JuntarAluno(Ligacao bd, int idAgendamento, int idInscricao)
        {
            bd.ChamarSP("sp_JuntarAluno",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static void RetirarAluno(Ligacao bd, int idAgendamento, int idInscricao)
        {
            bd.ChamarSP("sp_RetirarAluno",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static void Desmarcar(Ligacao bd, int idAgendamento, int idInscricao)
        {
            bd.ChamarSP("sp_DesmarcarAula",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static void Cancelar(Ligacao bd, int idAgendamento)
        {
            bd.ChamarSP("sp_CancelarAula",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
        }
    }
}
