using System;

namespace EscolaConducao.Servicos
{
    public static class Relogio
    {
        public static Func<DateTime> Agora = () => DateTime.Now;

        public static DateTime Hoje
        {
            get { return Agora().Date; }
        }

        public static int DiaDaSemana(DateTime data)
        {
            if (data.DayOfWeek == DayOfWeek.Sunday)
                return 7;
            return (int)data.DayOfWeek;
        }
    }
}
