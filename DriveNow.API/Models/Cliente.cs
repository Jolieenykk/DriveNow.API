using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required] public string Nome { get; set; }

        [Required, EmailAddress(ErrorMessage = "Email esta em formato inválido! KKKKKK")]
        public string Email { get; set; }

        [Required, StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter 11 caracteres")]
        public string Cpf { get; set; }
    }
}
