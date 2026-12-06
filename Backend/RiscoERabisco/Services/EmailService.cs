using System.Text;
using System.Text.Json;

namespace RiscoERabisco.Services
{
    public class EmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public EmailService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task EnviarEmailAsync(string destinatario, string assunto, string mensagem)
        {
            var apiKey = _configuration["Brevo:ApiKey"];

            var payload = new
            {
                sender = new { name = "Risco e Rabisco", email = "riscoerabiscoempresarial@gmail.com" },
                to = new[] { new { email = destinatario } },
                subject = assunto,
                htmlContent = mensagem
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("api-key", apiKey);

            var response = await _httpClient.PostAsync("https://api.brevo.com/v3/smtp/email", content);
            response.EnsureSuccessStatusCode();
        }
    }
}