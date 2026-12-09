# .NET Email Service API

A beginner-friendly ASP.NET Core 8 Web API that sends email through Gmail SMTP using MailKit.

## Features and concepts
- REST API, dependency injection, interface-based service separation
- Options pattern and secure configuration with .NET User Secrets
- Plain-text and HTML email support
- Async/await, CancellationToken, logging and Swagger

## Project structure
EmailService.Api/
  Controllers/EmailController.cs
  Models/SendEmailRequest.cs
  Options/EmailSettings.cs
  Services/IEmailSender.cs
  Services/GmailEmailSender.cs
  Program.cs
  appsettings.json
  EmailService.Api.csproj

## Requirements
- .NET 8 SDK
- Gmail account with 2-Step Verification enabled
- Gmail App Password

## 1. Generate an App Password
Open Google Account Security, enable 2-Step Verification, then create an App Password. Some managed Workspace accounts do not permit App Passwords; use OAuth 2.0 or an approved Workspace SMTP relay in that case. Never share or commit the password.

## 2. Configure local secrets
Run these commands from the EmailService.Api directory, replacing the example values:

    dotnet user-secrets init
    dotnet user-secrets set "EmailSettings:SenderEmail" "yourgmail@gmail.com"
    dotnet user-secrets set "EmailSettings:Username" "yourgmail@gmail.com"
    dotnet user-secrets set "EmailSettings:AppPassword" "your-16-character-app-password"

Use your full Gmail address for both SenderEmail and Username. The real app password must not go into appsettings.json or GitHub.

## 3. Run
    dotnet restore
    dotnet run

Open the HTTPS localhost URL printed by the terminal and add /swagger.

## 4. Send an email
Call POST /api/email/send with Content-Type: application/json and this body:

    {
      "to": "yourgmail@gmail.com",
      "subject": "My first email from .NET API",
      "message": "Hello! This email was sent using my ASP.NET Core Email Service.",
      "isHtml": false
    }

Set isHtml to true to send HTML content in message.

## Request flow
1. Swagger or Postman sends JSON to EmailController.
2. ASP.NET Core validates the request.
3. Controller calls IEmailSender.
4. Dependency Injection provides GmailEmailSender.
5. MailKit connects to smtp.gmail.com on port 587 with STARTTLS.
6. MailKit authenticates and submits the message to Gmail.

## Production checklist
This is a learning starter, not a public production mail platform. Before exposing it publicly:
- Add API authentication/authorization and rate limiting.
- Restrict recipients and enforce business rules.
- Store secrets in Azure Key Vault or another managed secret store.
- Add monitoring and a durable outbox for reliable delivery.
- Add carefully designed retries; blind retries can send duplicates.
- Consider OAuth 2.0 or a transactional email provider for production.

A successful SMTP response means the SMTP server accepted the message; it does not guarantee inbox placement or that the recipient read it.
