using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Kripton.Erp.Modules.Auth.Application.Services;

namespace Kripton.Erp.Modules.Auth.Infra.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration config, ILogger<SmtpEmailSender> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendPasswordResetAsync(string email, string resetToken)
        {
            var smtp = _config.GetSection("Smtp");
            var host = smtp["Host"];
            var port = int.Parse(smtp["Port"] ?? "25");
            var user = smtp["Username"];
            var pass = smtp["Password"];
            var from = smtp["From"];

            var message = new MailMessage(from, email)
            {
                Subject = "Recuperação de senha",
                Body = $"Use este token para redefinir sua senha: {resetToken}",
                IsBodyHtml = false
            };

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = true
            };

            try
            {
                await client.SendMailAsync(message);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Erro ao enviar email de recuperação.");
                // não propagar para evitar vazamento de informação ao usuário
            }
        }
    }
}

