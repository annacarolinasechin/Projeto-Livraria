using System.ComponentModel.DataAnnotations;

namespace Projeto_Livraria.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o e-mail."), EmailAddress(ErrorMessage = "E-mail inválido.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a senha."), DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;
    }
}