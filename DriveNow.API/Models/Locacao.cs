 namespace DriveNow.API.Models
{
    public class Locacao
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public int VeiculoId { get; set; }

        public DateTime DataRetirada { get; set; }
        public DateTime DataDevolucao { get; set; }

        public decimal ValorTotal { get; set; }

    }
}
