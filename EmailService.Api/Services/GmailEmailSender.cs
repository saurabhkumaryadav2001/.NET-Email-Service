using EmailService.Api.Models;
using EmailService.Api.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
namespace EmailService.Api.Services;
public sealed class GmailEmailSender : IEmailSender
{
    private readonly EmailSettings _settings;
    private readonly ILogger<GmailEmailSender> _logger;
    public GmailEmailSender(IOptions<EmailSettings> settings, ILogger<GmailEmailSender> logger)
    { _settings = settings.Value; _logger = logger; }

    public async Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.SenderEmail) ||
            string.IsNullOrWhiteSpace(_settings.Username) ||
            string.IsNullOrWhiteSpace(_settings.AppPassword))
            throw new InvalidOperationException("Email settings are missing. Configure them using user-secrets or environment variables.");

        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
        email.To.Add(MailboxAddress.Parse(request.To));
        email.Subject = request.Subject;
        var body = new BodyBuilder();
        if (request.IsHtml) body.HtmlBody = request.Message;
        else body.TextBody = request.Message;
        email.Body = body.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_settings.SmtpServer, _settings.Port, SecureSocketOptions.StartTls, cancellationToken);
        await smtp.AuthenticateAsync(_settings.Username, _settings.AppPassword, cancellationToken);
        await smtp.SendAsync(email, cancellationToken);
        await smtp.DisconnectAsync(true, cancellationToken);
        _logger.LogInformation("Email sent to {Recipient}", request.To);
    }
}