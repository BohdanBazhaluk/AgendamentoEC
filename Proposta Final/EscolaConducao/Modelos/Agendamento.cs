using System;

namespace EscolaConducao.Modelos
{
    public class Agendamento
    {
        public int Id { get; set; }
        public int IdCategoria { get; set; }
        public int IdBloco { get; set; }
        public DateTime Data { get; set; }
        public string TipoAula { get; set; }
        public string Estado { get; set; }
    }
}
