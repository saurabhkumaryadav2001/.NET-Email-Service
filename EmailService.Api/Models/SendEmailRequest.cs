using System.ComponentModel.DataAnnotations;
namespace EmailService.Api.Models;
public sealed class SendEmailRequest
{
    [Required, EmailAddress] public string To { get; init; } = string.Empty;
    [Required, StringLength(200)] public string Subject { get; init; } = string.Empty;
    [Required, StringLength(10000)] public string Message { get; init; } = string.Empty;
    public bool IsHtml { get; init; }
}