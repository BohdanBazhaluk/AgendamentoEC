using System;
using System.Data;
using EscolaConducao.Modelos;

namespace EscolaConducao.Dados
{
    public static class InscricaoDados
    {
        public static DataTable Listar(Ligacao bd)
        {
            return bd.Consultar(@"
                SELECT i.id_inscricao, CONCAT(a.nome, ' - ', p.nome) AS descricao,
                       a.nome AS aluno, a.nif, i.estado_inscricao
                FROM Inscricao i
                JOIN Aluno a ON a.id_aluno = i.id_aluno
                JOIN Pacote p ON p.id_pacote = i.id_pacote
                ORDER BY a.nome, i.id_inscricao");
        }

        public static DataTable ListarDoAluno(Ligacao bd, int idAluno)
        {
            return bd.Consultar(@"
                SELECT i.id_inscricao, p.nome AS pacote, i.num_licenca_aprendizagem,
                       i.data_licenca, i.validade_licenca, i.estado_inscricao
                FROM Inscricao i
                JOIN Pacote p ON p.id_pacote = i.id_pacote
                WHERE i.id_aluno = @id_aluno
                ORDER BY i.id_inscricao",
                Ligacao.Parametro("@id_aluno", idAluno));
        }

        public static DataTable ListarAtivasDaCategoria(Ligacao bd, int idCategoria)
        {
            return bd.Consultar(@"
                SELECT i.id_inscricao, CONCAT(a.nome, ' - ', p.nome) AS descricao
                FROM Inscricao i
                JOIN Inscricao_Categoria ic ON ic.id_inscricao = i.id_inscricao
                JOIN Aluno a ON a.id_aluno = i.id_aluno
                JOIN Pacote p ON p.id_pacote = i.id_pacote
                WHERE ic.id_categoria = @id_categoria AND i.estado_inscricao = 'Ativa'
                ORDER BY a.nome, i.id_inscricao",
                Ligacao.Parametro("@id_categoria", idCategoria));
        }

        public static DataTable Categorias(Ligacao bd, int idInscricao)
        {
            return bd.Consultar(@"
                SELECT c.id_categoria, c.sigla
                FROM Inscricao_Categoria ic
                JOIN Categoria_Carta c ON c.id_categoria = ic.id_categoria
                WHERE ic.id_inscricao = @id_inscricao
                ORDER BY c.sigla",
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static Inscricao Obter(Ligacao bd, int idInscricao)
        {
            DataTable tabela = bd.Consultar(@"
                SELECT i.id_aluno, i.id_pacote, i.estado_inscricao, i.validade_licenca,
                       p.preco_total, p.qtd_aulas_teoricas, p.qtd_aulas_praticas
                FROM Inscricao i
                JOIN Pacote p ON p.id_pacote = i.id_pacote
                WHERE i.id_inscricao = @id_inscricao",
                Ligacao.Parametro("@id_inscricao", idInscricao));
            if (tabela.Rows.Count == 0)
                return null;

            DataRow linha = tabela.Rows[0];
            return new Inscricao
            {
                Id = idInscricao,
                IdAluno = Convert.ToInt32(linha["id_aluno"]),
                IdPacote = Convert.ToInt32(linha["id_pacote"]),
                Estado = Convert.ToString(linha["estado_inscricao"]),
                ValidadeLicenca = Convert.ToDateTime(linha["validade_licenca"]),
                PrecoPacote = Convert.ToDecimal(linha["preco_total"]),
                AulasTeoricasPacote = Convert.ToInt32(linha["qtd_aulas_teoricas"]),
                AulasPraticasPacote = Convert.ToInt32(linha["qtd_aulas_praticas"])
            };
        }

        public static int Inscrever(Ligacao bd, int idAluno, int idPacote, string numLicenca, DateTime dataLicenca,
            decimal valorPagamento, string metodoPagamento, string estadoPagamento)
        {
            return Convert.ToInt32(bd.ChamarSP("sp_Inscrever",
                Ligacao.Parametro("@id_aluno", idAluno),
                Ligacao.Parametro("@id_pacote", idPacote),
                Ligacao.Parametro("@num_licenca_aprendizagem", numLicenca),
                Ligacao.Parametro("@data_licenca", dataLicenca),
                Ligacao.Parametro("@valor", valorPagamento),
                Ligacao.Parametro("@metodo_pagamento", metodoPagamento),
                Ligacao.Parametro("@estado_pagamento", estadoPagamento)));
        }

        public static void AlterarEstado(Ligacao bd, int idInscricao, string estado)
        {
            bd.ChamarSP("sp_AlterarEstadoInscricao",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@estado_inscricao", estado));
        }
    }
}
