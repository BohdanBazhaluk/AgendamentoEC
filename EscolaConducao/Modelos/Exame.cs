namespace EscolaConducao.Modelos
{
    public class Exame
    {
        public int Id { get; set; }
        public int IdInscricao { get; set; }
        public int IdCategoria { get; set; }
        public string Tipo { get; set; }
        public string Resultado { get; set; }
    }
}
