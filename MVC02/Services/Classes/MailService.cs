using System.Net.Mail;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit;
using MVC02.MailHelper;
using MVC02.Services.Interfaces;

namespace MVC02.Services.Classes
{
    public class MailService :Interfaces.IMailService
    {
        private  MailSettings _settings { get; }

        public MailService(IOptions<MailSettings> options)
        {
          _settings = options.Value ;
        }


        public async Task SendEmailAsync(Email email, CancellationToken ct = default)
        {
            var mail = new MimeMessage()
            {
                Subject = email.Subject,
                
            };

            mail.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));

            mail.To.Add(MailboxAddress.Parse(email.To));

            mail.Body = new TextPart("html") { Text = email.Body };

            using var smtp = new MailKit.Net.Smtp.SmtpClient();
            await smtp.ConnectAsync(_settings.Host, _settings.Port,MailKit.Security.SecureSocketOptions.StartTls,ct);

            await smtp.AuthenticateAsync(_settings.Email, _settings.Password);

            await smtp.SendAsync(mail, ct);

            await smtp.DisconnectAsync(true,ct);
            


        }
    }
}
