using System;
using System.Data;
using EscolaConducao.Dados;

namespace EscolaConducao.Servicos
{
    public static class AuditoriaServico
    {
        public static DataTable Listar(DateTime inicio, DateTime fim)
        {
            Sessao.ExigirFuncionario();

            using (Ligacao bd = new Ligacao())
            {
                return AuditoriaDados.Listar(bd, inicio.Date, fim.Date.AddDays(1));
            }
        }

        internal static void Registar(Ligacao bd, string operacao, string entidade, int? idRegisto, string detalhe)
        {
            AuditoriaDados.Inserir(bd, Sessao.Atual.Nome, Sessao.Atual.Perfil, operacao, entidade, idRegisto, detalhe);
        }
    }
}
