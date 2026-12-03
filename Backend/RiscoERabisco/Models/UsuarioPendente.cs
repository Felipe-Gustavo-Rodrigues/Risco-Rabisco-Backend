namespace RiscoERabisco.Models
{
    public class UsuarioPendente
    {
        public int IdPendente { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime DataExpiracao { get; set; }
    }
}
