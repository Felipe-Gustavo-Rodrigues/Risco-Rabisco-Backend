namespace RiscoERabisco.Models
{
    public class ResetSenhaToken
    {
        public int IdTokenReset { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime DataExpiracao { get; set; }
        public bool Usado { get; set; } = false;
    }
}
