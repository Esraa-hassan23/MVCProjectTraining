using MVC02.MailHelper;

namespace MVC02.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email, CancellationToken ct = default!);
    }
}
