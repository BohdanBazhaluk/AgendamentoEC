using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class CatalogoServico
    {
        public static void VerificarLigacao()
        {
            using (Ligacao bd = new Ligacao())
            {
            }
        }

        public static DataTable Categorias()
        {
            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Categorias(bd);
            }
        }

        public static DataTable Pacotes()
        {
            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Pacotes(bd);
            }
        }

        public static DataTable Instrutores()
        {
            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Instrutores(bd);
            }
        }

        public static DataTable Blocos()
        {
            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Blocos(bd);
            }
        }

        public static DataTable VeiculosDaCategoria(int idCategoria)
        {
            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.VeiculosDaCategoria(bd, idCategoria);
            }
        }
    }
}
