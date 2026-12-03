using System.Net;
using System.Net.Mail;

namespace RiscoERabisco.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarEmailAsync(string destinatario, string assunto, string mensagem)
        {
            var smtpServer = _configuration["EmailSettings:Server"];
            var smtpPort = int.Parse(_configuration["EmailSettings:Port"] ?? "587");
            var remetenteEmail = _configuration["EmailSettings:SenderEmail"];
            var remetenteSenha = _configuration["EmailSettings:SenderPassword"];

            using var client = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(remetenteEmail, remetenteSenha),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(remetenteEmail!),
                Subject = assunto,
                Body = mensagem,
                IsBodyHtml = true
            };

            mailMessage.To.Add(destinatario);

            await client.SendMailAsync(mailMessage);
        }
    }
}