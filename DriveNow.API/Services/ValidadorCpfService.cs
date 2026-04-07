using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace DriveNow.API.Services
{
    public class ValidadorCpfService
    {//Não tava dando certo
        //protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        //{
        //    var cpf = value as string;

        //    if (string.IsNullOrEmpty(cpf))
        //        return new ValidationResult("O CPF é obrigatório.");

        //    cpf = Regex.Replace(cpf, "[^0-9]", "");

        //    if (cpf.Length != 11)
        //        return new ValidationResult("O CPF deve conter 11 dígitos.");

        //    return ValidationResult.Success;
        //}


        public static bool Validar(string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
                return false;

            cpf = Regex.Replace(cpf, "[^0-9]", "");

            if (cpf.Length != 11)
                return false;

            return true;
        }
    }
}
