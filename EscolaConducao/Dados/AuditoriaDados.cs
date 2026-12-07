using System;
using System.Data;

namespace EscolaConducao.Dados
{
    public static class AuditoriaDados
    {
        public static DataTable Listar(Ligacao bd, DateTime inicio, DateTime fim)
        {
            return bd.Consultar(@"
                SELECT id_auditoria, data_hora, utilizador, perfil, operacao, entidade, id_registo, detalhe
                FROM Auditoria
                WHERE data_hora >= @inicio AND data_hora < @fim
                ORDER BY id_auditoria DESC",
                Ligacao.Parametro("@inicio", inicio),
                Ligacao.Parametro("@fim", fim));
        }

        public static void Inserir(Ligacao bd, string utilizador, string perfil, string operacao, string entidade,
            int? idRegisto, string detalhe)
        {
            bd.Executar(@"
                INSERT INTO Auditoria (utilizador, perfil, operacao, entidade, id_registo, detalhe)
                VALUES (@utilizador, @perfil, @operacao, @entidade, @id_registo, @detalhe)",
                Ligacao.Parametro("@utilizador", utilizador),
                Ligacao.Parametro("@perfil", perfil),
                Ligacao.Parametro("@operacao", operacao),
                Ligacao.Parametro("@entidade", entidade),
                Ligacao.Parametro("@id_registo", idRegisto),
                Ligacao.Parametro("@detalhe", detalhe));
        }
    }
}
