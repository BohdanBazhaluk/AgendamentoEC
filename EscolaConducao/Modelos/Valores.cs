namespace EscolaConducao.Modelos
{
    public static class Perfil
    {
        public const string Funcionario = "Funcionario";
        public const string Cliente = "Cliente";
    }

    public static class TipoAula
    {
        public const string Teorica = "Teorica";
        public const string Pratica = "Pratica";

        public static readonly string[] Todos = { Teorica, Pratica };
    }

    public static class EstadoAgendamento
    {
        public const string Marcado = "Marcado";
        public const string Cancelado = "Cancelado";

        public static readonly string[] Todos = { Marcado, Cancelado };
    }

    public static class EstadoInscricao
    {
        public const string Ativa = "Ativa";
        public const string Concluida = "Concluida";
        public const string Cancelada = "Cancelada";

        public static readonly string[] Todos = { Ativa, Concluida, Cancelada };
    }

    public static class EstadoVeiculo
    {
        public const string Ativo = "Ativo";
    }

    public static class EstadoPagamento
    {
        public const string Pago = "Pago";
        public const string Pendente = "Pendente";
        public const string Anulado = "Anulado";

        public static readonly string[] AoRegistar = { Pago, Pendente };
        public static readonly string[] Todos = { Pago, Pendente, Anulado };
    }

    public static class MetodoPagamento
    {
        public static readonly string[] Todos = { "Dinheiro", "Multibanco", "MBWay", "Transferencia" };
    }

    public static class Presenca
    {
        public const string Presente = "Presente";
        public const string Faltou = "Faltou";

        public static readonly string[] Todos = { Presente, Faltou };
    }

    public static class TipoExame
    {
        public static readonly string[] Todos = { "Teorico", "Pratico" };
    }

    public static class ResultadoExame
    {
        public const string Pendente = "Pendente";

        public static readonly string[] Todos = { Pendente, "Aprovado", "Reprovado", "Faltou" };
    }
}
