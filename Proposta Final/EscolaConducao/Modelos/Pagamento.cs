namespace EscolaConducao.Modelos
{
    public class Pagamento
    {
        public int Id { get; set; }
        public int IdInscricao { get; set; }
        public decimal Valor { get; set; }
        public string Estado { get; set; }
    }
}
