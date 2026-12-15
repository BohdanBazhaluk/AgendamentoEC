using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class AulaServico
    {
        public static void RegistarPresenca(int idAgendamento, int idInscricao, string presenca, int? nota, string observacoes)
        {
            using (Ligacao bd = new Ligacao())
            {
                AulaDados.RegistarPresenca(bd, idAgendamento, idInscricao, presenca, nota, observacoes);
            }
        }
    }
}
