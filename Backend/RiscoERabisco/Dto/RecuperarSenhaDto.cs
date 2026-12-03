namespace RiscoERabisco.Dto
{
    public class RecuperarSenhaDto
    {
        public class SolicitarRecuperacaoDto
        {
            public string Email { get; set; } = string.Empty;
        }

        public class RedefinirSenhaDto
        {
            public string Email { get; set; } = string.Empty;
            public string Token { get; set; } = string.Empty;
            public string NovaSenha { get; set; } = string.Empty;
        }
    }
    
}
