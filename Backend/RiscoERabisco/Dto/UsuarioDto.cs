using System.ComponentModel.DataAnnotations;

namespace RiscoERabisco.Dto
{
    public class UsuarioDto
    {
        public class CreateUsuarioDto
        {
            [Required]
            [StringLength(100, MinimumLength = 3, ErrorMessage ="Tamanho do nome deve estar entre 3 a 100 carateres")]
            public string Nome { get; set; } = null!;

            [Required]
            [EmailAddress]
            [StringLength(100, MinimumLength = 5, ErrorMessage = "Tamanho do email deve estar entre 5 a 100 carateres")]
            public string Email { get; set; } = null!;

            [Required]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$", ErrorMessage = "A senha deve ter letra minuscula, maiuscula e numeros e no minimo 8 caracteres")]
            public string Senha { get; set; } = null!;
        }

        public class LoginUsuarioDto
        {
            [Required]
            [EmailAddress]
            [StringLength(100, MinimumLength = 5, ErrorMessage = "Tamanho do email deve estar entre 5 a 100 carateres")]
            public string Email { get; set; } = null!;

            [Required]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter no minimo 8 caracteres")]
            public string Senha { get; set; } = null!;
        }

        public class PutUsuarioDto
        {
            [Required]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "Tamanho do nome deve estar entre 3 a 100 carateres")]
            public string Nome { get; set; } = null!;
        }

        public class RecuperarSenhaDto
        {
            [Required]
            [EmailAddress]
            [StringLength(100, MinimumLength = 5, ErrorMessage = "Tamanho do email deve estar entre 5 a 100 carateres")]
            public string Email { get; set; } = null!;
        }

        public class MudarSenhaUsuarioDto
        {

            [Required]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,100}$", ErrorMessage = "A senha deve ter letra minuscula, maiuscula e numeros e no minimo 8 caracteres")]
            public string Senha { get; set; } = null!;
        }
    }
}
