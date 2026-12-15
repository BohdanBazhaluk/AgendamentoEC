namespace EscolaConducao.Dados
{
    public static class AulaDados
    {
        public static void RegistarPresenca(Ligacao bd, int idAgendamento, int idInscricao, string presenca, int? nota, string observacoes)
        {
            bd.ChamarSP("sp_RegistarPresenca",
                Ligacao.Parametro("@id_agendamento", idAgendamento),
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@presenca", presenca),
                Ligacao.Parametro("@nota_instrutor", nota),
                Ligacao.Parametro("@observacoes", observacoes));
        }
    }
}
