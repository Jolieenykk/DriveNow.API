using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Veiculo
    {
        public int Id { get; set; }
        [Required] public string Modelo { get; set; }
        [Required] public string Placa { get; set; }

        [Required] public decimal ValorDiaria { get; set; }
        public int AgenciaId { get; set; }


    }
}
