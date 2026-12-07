using System;
using System.Data;
using EscolaConducao.Modelos;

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

        public static Pagamento Obter(Ligacao bd, int idPagamento)
        {
            DataTable tabela = bd.Consultar(
                "SELECT id_inscricao, valor, estado_pagamento FROM Pagamento WHERE id_pagamento = @id_pagamento",
                Ligacao.Parametro("@id_pagamento", idPagamento));
            if (tabela.Rows.Count == 0)
                return null;

            DataRow linha = tabela.Rows[0];
            return new Pagamento
            {
                Id = idPagamento,
                IdInscricao = Convert.ToInt32(linha["id_inscricao"]),
                Valor = Convert.ToDecimal(linha["valor"]),
                Estado = Convert.ToString(linha["estado_pagamento"])
            };
        }

        public static decimal TotalPago(Ligacao bd, int idInscricao)
        {
            return Convert.ToDecimal(bd.Escalar(@"
                SELECT COALESCE(SUM(valor), 0)
                FROM Pagamento
                WHERE id_inscricao = @id_inscricao AND estado_pagamento = 'Pago'",
                Ligacao.Parametro("@id_inscricao", idInscricao)));
        }

        public static int Inserir(Ligacao bd, int idInscricao, decimal valor, string metodo, string estado)
        {
            return bd.Inserir(@"
                INSERT INTO Pagamento (id_inscricao, valor, metodo_pagamento, estado_pagamento)
                VALUES (@id_inscricao, @valor, @metodo, @estado)",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@valor", valor),
                Ligacao.Parametro("@metodo", metodo),
                Ligacao.Parametro("@estado", estado));
        }

        public static void AlterarEstado(Ligacao bd, int idPagamento, string estado)
        {
            bd.Executar(
                "UPDATE Pagamento SET estado_pagamento = @estado WHERE id_pagamento = @id_pagamento",
                Ligacao.Parametro("@estado", estado),
                Ligacao.Parametro("@id_pagamento", idPagamento));
        }
    }
}
