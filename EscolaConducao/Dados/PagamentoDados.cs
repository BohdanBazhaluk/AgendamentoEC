using System;
using System.Data;

namespace EscolaConducao.Dados
{
    public static class PagamentoDados
    {
        public static DataTable ListarDaInscricao(Ligacao bd, int idInscricao, int? idAluno)
        {
            return bd.Consultar(@"
                SELECT p.id_pagamento, p.data_pagamento, p.valor, p.metodo_pagamento, p.estado_pagamento
                FROM Pagamento p
                JOIN Inscricao i ON i.id_inscricao = p.id_inscricao
                WHERE p.id_inscricao = @id_inscricao AND (@id_aluno IS NULL OR i.id_aluno = @id_aluno)
                ORDER BY p.id_pagamento",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_aluno", idAluno));
        }

        public static decimal TotalPago(Ligacao bd, int idInscricao)
        {
            return Convert.ToDecimal(bd.Escalar(@"
                SELECT COALESCE(SUM(valor), 0)
                FROM Pagamento
                WHERE id_inscricao = @id_inscricao AND estado_pagamento = 'Pago'",
                Ligacao.Parametro("@id_inscricao", idInscricao)));
        }

        public static int Registar(Ligacao bd, int idInscricao, decimal valor, string metodo, string estado)
        {
            return Convert.ToInt32(bd.ChamarSP("sp_RegistarPagamento",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@valor", valor),
                Ligacao.Parametro("@metodo_pagamento", metodo),
                Ligacao.Parametro("@estado_pagamento", estado)));
        }

        public static void Confirmar(Ligacao bd, int idPagamento)
        {
            bd.ChamarSP("sp_ConfirmarPagamento", Ligacao.Parametro("@id_pagamento", idPagamento));
        }

        public static void Anular(Ligacao bd, int idPagamento)
        {
            bd.ChamarSP("sp_AnularPagamento", Ligacao.Parametro("@id_pagamento", idPagamento));
        }
    }
}
