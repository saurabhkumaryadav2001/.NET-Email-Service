using EmailService.Api.Models;
using EmailService.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace EmailService.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public sealed class EmailController : ControllerBase
{
    private readonly IEmailSender _emailSender;
    private readonly ILogger<EmailController> _logger;
    public EmailController(IEmailSender emailSender, ILogger<EmailController> logger)
    { _emailSender = emailSender; _logger = logger; }

    [HttpPost("send")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Send([FromBody] SendEmailRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _emailSender.SendAsync(request, cancellationToken);
            return Ok(new { success = true, message = "Email submitted successfully.", recipient = request.To });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to send email to {Recipient}", request.To);
            return StatusCode(StatusCodes.Status502BadGateway,
                new { success = false, message = "Email could not be sent. Check server logs and SMTP configuration." });
        }
    }
}