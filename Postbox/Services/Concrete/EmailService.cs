using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Postbox.Entities;
using Postbox.Services.Abstract;
using System.Net;

namespace Postbox.Services.Concrete
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendValidationCodeAsync(AppUser appUser)
        {

            MimeMessage mimeMessage = new MimeMessage();

            MailboxAddress mailboxAddressFrom = new MailboxAddress("Postbox", _configuration["EmailSettings:Email"]);
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress(appUser.Name + " " + appUser.Surname, appUser.Email);
            mimeMessage.To.Add(mailboxAddressTo);

            mimeMessage.Subject = "Postbox Email Verification";

            BodyBuilder bodyBuilder = new BodyBuilder();
            string fullName = WebUtility.HtmlEncode(appUser.Name + " " + appUser.Surname);

            string templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", "Emails", "VerificationCode.html");
            string html = await File.ReadAllTextAsync(templatePath);

            bodyBuilder.TextBody = "Your verification code is " + appUser.ValidCode + ". It expires in 5 minutes.";
            bodyBuilder.HtmlBody = html.Replace("{{FullName}}", fullName).Replace("{{Code}}", appUser.ValidCode.ToString());

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using SmtpClient smtpClient = new SmtpClient();
            await smtpClient.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(_configuration["EmailSettings:Email"], _configuration["EmailSettings:Password"]);
            await smtpClient.SendAsync(mimeMessage);
            await smtpClient.DisconnectAsync(true);
        }
    }
}
