//using Microsoft.Extensions.Options;
//using System.Net;
//using System.Net.Mail;
//using MyProjectMVC.Models.Dtos;


//public interface IEmailService
//{
//    Task SendEmailAsync(string email, string subject, string message);
//}
//public class EmailService : IEmailService
//{
//    private readonly EmailSettings _emailSettings;

//    public EmailService(IOptions<EmailSettings> emailSettings)
//    {
//        _emailSettings = emailSettings.Value;
//    }

//    public async Task SendEmailAsync(string email, string subject, string message)
//    {
//        var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
//        {
//            Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.SenderPassword),
//            EnableSsl = true,
//            DeliveryMethod = SmtpDeliveryMethod.Network,
//            UseDefaultCredentials = false
//        };
//        var mailMessage = new MailMessage
//        {
//            From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
//            Subject = subject,
//            Body = message,
//            IsBodyHtml = true,
//        };
//        mailMessage.To.Add(email);

//        await client.SendMailAsync(mailMessage);


//    }


//}
