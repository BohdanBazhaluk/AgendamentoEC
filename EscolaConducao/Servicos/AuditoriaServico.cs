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
    }
}
