using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Redag.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EmailController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest email)
        {
            try
            {
                var smtpHost = _configuration["Email:SmtpHost"];
                var smtpUsername = _configuration["Email:SmtpUsername"];
                var smtpPassword = _configuration["Email:SmtpPassword"];
                var fromAddress = _configuration["Email:FromAddress"];
                var toAddress = _configuration["Email:ToAddress"];
                var enableSsl = bool.TryParse(_configuration["Email:EnableSsl"], out var parsedEnableSsl)
                    ? parsedEnableSsl
                    : true;
                var smtpPort = int.TryParse(_configuration["Email:SmtpPort"], out var parsedSmtpPort)
                    ? parsedSmtpPort
                    : 587;

                if (string.IsNullOrWhiteSpace(smtpHost) ||
                    string.IsNullOrWhiteSpace(smtpUsername) ||
                    string.IsNullOrWhiteSpace(smtpPassword) ||
                    string.IsNullOrWhiteSpace(fromAddress) ||
                    string.IsNullOrWhiteSpace(toAddress))
                {
                    return StatusCode(500, new { success = false, error = "Email service is not configured." });
                }

                var smtpClient = new SmtpClient(smtpHost)
                {
                    Port = smtpPort,
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    EnableSsl = enableSsl,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromAddress),
                    Subject = email.Subject,
                    Body = email.Message,
                    IsBodyHtml = false,
                };

                mailMessage.To.Add(toAddress);

                await smtpClient.SendMailAsync(mailMessage);
                return Ok(new { success = true, message = "Email sent successfully!" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }
    }

    public class EmailRequest
    {
        public string Subject { get; set; }
        public string Message { get; set; }
    }
}
