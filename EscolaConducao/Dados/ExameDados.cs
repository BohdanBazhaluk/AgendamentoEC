using System;
using System.Data;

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

        public static int Marcar(Ligacao bd, int idInscricao, int idCategoria, string tipoExame, DateTime dataHora,
            string centroExame, bool taxaImtPaga)
        {
            return Convert.ToInt32(bd.ChamarSP("sp_MarcarExame",
                Ligacao.Parametro("@id_inscricao", idInscricao),
                Ligacao.Parametro("@id_categoria", idCategoria),
                Ligacao.Parametro("@tipo_exame", tipoExame),
                Ligacao.Parametro("@data_hora", dataHora),
                Ligacao.Parametro("@centro_exame", centroExame),
                Ligacao.Parametro("@taxa_imt_paga", taxaImtPaga)));
        }

        public static void RegistarResultado(Ligacao bd, int idExame, string resultado)
        {
            bd.ChamarSP("sp_RegistarResultadoExame",
                Ligacao.Parametro("@id_exame", idExame),
                Ligacao.Parametro("@resultado", resultado));
        }

        public static void RegistarTaxaPaga(Ligacao bd, int idExame)
        {
            bd.ChamarSP("sp_RegistarTaxaImt",
                Ligacao.Parametro("@id_exame", idExame));
        }
    }
}
