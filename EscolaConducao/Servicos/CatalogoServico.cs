using System;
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
            Sessao.ExigirSessao();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Categorias(bd);
            }
        }

        public static DataTable Pacotes()
        {
            Sessao.ExigirSessao();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Pacotes(bd);
            }
        }

        public static DataTable Blocos()
        {
            Sessao.ExigirSessao();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Blocos(bd);
            }
        }

        public static DataTable Instrutores()
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.Instrutores(bd);
            }
        }

        public static DataTable InstrutoresLivres(DateTime data)
        {
            Sessao.ExigirSessao();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.InstrutoresLivres(bd, data.Date, Relogio.DiaDaSemana(data));
            }
        }

        public static DataTable VeiculosLivres(int idCategoria, DateTime data, int idBloco)
        {
            Sessao.ExigirSessao();

            using (Ligacao bd = new Ligacao())
            {
                return CatalogoDados.VeiculosLivres(bd, idCategoria, data.Date, idBloco);
            }
        }
    }
}
