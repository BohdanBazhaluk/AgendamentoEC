using System;
using System.Data;

namespace EscolaConducao.Dados
{
    public static class ExameDados
    {
        public static DataTable ListarDaInscricao(Ligacao bd, int idInscricao)
        {
            return bd.Consultar(@"
                SELECT e.id_exame, c.sigla AS categoria, e.tipo_exame, e.data_hora,
                       e.centro_exame, e.taxa_imt_paga, e.resultado
                FROM Exame e
                JOIN Categoria_Carta c ON c.id_categoria = e.id_categoria
                WHERE e.id_inscricao = @id_inscricao
                ORDER BY e.data_hora",
                Ligacao.Parametro("@id_inscricao", idInscricao));
        }

        public static bool Existe(Ligacao bd, int idExame)
        {
            return bd.Contar(
                "SELECT COUNT(*) FROM Exame WHERE id_exame = @id_exame",
                Ligacao.Parametro("@id_exame", idExame)) > 0;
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
