using System;
using System.Data;
using EscolaConducao.Modelos;

namespace EscolaConducao.Dados
{
    public static class ExameDados
    {
        public static DataTable ListarDaInscricao(Ligacao bd, int idInscricao, int? idAluno)
        {
            return bd.Consultar(@"
                SELECT e.id_exame, c.sigla AS categoria, e.tipo_exame, e.data_hora,
                       e.centro_exame, e.taxa_imt_paga, e.resultado
                FROM Exame e
                JOIN Categoria_Carta c ON c.id_categoria = e.id_categoria
                JOIN Inscricao i ON i.id_inscricao = e.id_inscricao
                WHERE e.id_inscricao = @id_inscricao AND (@id_aluno IS NULL OR i.id_aluno = @id_aluno)
                ORDER BY e.data_hora",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_aluno", idAluno));
        }

        public static Exame Obter(Ligacao bd, int idExame)
        {
            DataTable tabela = bd.Consultar(
                "SELECT id_inscricao, id_categoria, tipo_exame, resultado FROM Exame WHERE id_exame = @id_exame",
                Ligacao.Parametro("@id_exame", idExame));
            if (tabela.Rows.Count == 0)
                return null;

            DataRow linha = tabela.Rows[0];
            return new Exame
            {
                Id = idExame,
                IdInscricao = Convert.ToInt32(linha["id_inscricao"]),
                IdCategoria = Convert.ToInt32(linha["id_categoria"]),
                Tipo = Convert.ToString(linha["tipo_exame"]),
                Resultado = Convert.ToString(linha["resultado"])
            };
        }

        public static bool ExistePendente(Ligacao bd, int idInscricao, int idCategoria, string tipoExame)
        {
            return bd.Contar(@"
                SELECT COUNT(*)
                FROM Exame
                WHERE id_inscricao = @id_inscricao AND id_categoria = @id_categoria
                  AND tipo_exame = @tipo_exame AND resultado = 'Pendente'",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@tipo_exame", tipoExame)) > 0;
        }

        public static int Inserir(Ligacao bd, int idInscricao, int idCategoria, string tipoExame, DateTime dataHora,
            string centroExame, bool taxaImtPaga)
        {
            return bd.Inserir(@"
                INSERT INTO Exame (id_inscricao, id_categoria, tipo_exame, data_hora, centro_exame, taxa_imt_paga)
                VALUES (@id_inscricao, @id_categoria, @tipo_exame, @data_hora, @centro_exame, @taxa_imt_paga)",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@tipo_exame", tipoExame),
                Ligacao.Parametro("@data_hora", dataHora),
                Ligacao.Parametro("@centro_exame", centroExame),
                Ligacao.Parametro("@taxa_imt_paga", taxaImtPaga));
        }

        public static void AlterarResultado(Ligacao bd, int idExame, string resultado)
        {
            bd.Executar(
                "UPDATE Exame SET resultado = @resultado WHERE id_exame = @id_exame",
                Ligacao.Parametro("@resultado", resultado),
                Ligacao.Parametro("@id_exame", idExame));
        }

        public static void MarcarTaxaPaga(Ligacao bd, int idExame)
        {
            bd.Executar(
                "UPDATE Exame SET taxa_imt_paga = @paga WHERE id_exame = @id_exame",
                Ligacao.Parametro("@paga", true),
                Ligacao.Parametro("@id_exame", idExame));
        }
    }
}
