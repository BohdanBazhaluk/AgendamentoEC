namespace EscolaConducao.Dados
{
    public static class AulaDados
    {
        public static bool ExistePresenca(Ligacao bd, int idAgendamento, int idInscricao)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Aula_Realizada
                WHERE id_agendamento = @id_agendamento AND id_inscricao = @id_inscricao",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao)) > 0;
        }

        public static int ContarPresencas(Ligacao bd, int idAgendamento)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Aula_Realizada WHERE id_agendamento = @id_agendamento",
                Ligacao.Parametro("@id_agendamento", idAgendamento));
        }

        public static void Inserir(Ligacao bd, int idAgendamento, int idInscricao, string presenca, int? nota, string observacoes)
        {
            bd.Executar(@"
                INSERT INTO Aula_Realizada (id_agendamento, id_inscricao, presenca, nota_instrutor, observacoes)
                VALUES (@id_agendamento, @id_inscricao, @presenca, @nota, @observacoes)",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@presenca", presenca),
                Ligacao.Parametro("@nota", nota),
                Ligacao.Parametro("@observacoes", observacoes));
        }
    }
}
