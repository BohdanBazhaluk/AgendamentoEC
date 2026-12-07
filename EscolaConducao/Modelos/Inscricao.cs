using System;

namespace EscolaConducao.Modelos
{
    public class Inscricao
    {
        public int Id { get; set; }
        public int IdAluno { get; set; }
        public int IdPacote { get; set; }
        public string Estado { get; set; }
        public DateTime ValidadeLicenca { get; set; }
        public decimal PrecoPacote { get; set; }
        public int AulasTeoricasPacote { get; set; }
        public int AulasPraticasPacote { get; set; }
    }
}
