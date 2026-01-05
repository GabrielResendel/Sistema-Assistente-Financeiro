using System.ComponentModel.DataAnnotations;

namespace FinaceAssistWeb.DTO
{
    public class UserDTO
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
        [MaxLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string Password { get; set; } = null!;
    }
}
