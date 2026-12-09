using EmailService.Api.Models;
namespace EmailService.Api.Services;
public interface IEmailSender
{
    Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken);
}