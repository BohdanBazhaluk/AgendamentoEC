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
    }
}
