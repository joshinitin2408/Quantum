using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string to, string subject, string body, string cc = null)
    {
        var smtpSettings = _configuration.GetSection("SmtpSettings");
        string host = smtpSettings["Host"];
        int port = int.Parse(smtpSettings["Port"]);
        bool enableSsl = bool.Parse(smtpSettings["EnableSsl"]);
        string username = smtpSettings["Username"];
        string password = smtpSettings["Password"];

        using (var client = new SmtpClient(host, port))
        {
            client.Credentials = new NetworkCredential(username, password);
            client.EnableSsl = enableSsl;

            var mailMessage = new MailMessage
            {
                From = new MailAddress(username),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);

            // Add CC recipients if provided
            if (!string.IsNullOrEmpty(cc))
            {
                foreach (var ccAddress in cc.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    mailMessage.CC.Add(ccAddress.Trim());
                }
            }

            await client.SendMailAsync(mailMessage);
        }
    }

}
