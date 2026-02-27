using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq.Expressions;

public enum EmailStatus
{
    Success,
    SameData,
    FailedSend
}
public interface IEmailService
{
    Task <EmailStatus> SendAsync(Smtp smtp);
}
public class EmailService : IEmailService
{
    public async Task<EmailStatus> SendAsync(Smtp smtp)
    {

        using var client = new SmtpClient(smtp.SmtpServer, smtp.SmtpPort)
        {
            Credentials = new NetworkCredential(smtp.SenderEmail, smtp.SenderPassword),
            EnableSsl = smtp.EnableSsL
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(smtp.SenderEmail, smtp.SenderName),
            Subject = "SMTP token",
            Body = $"<h1>The SMTP settings are valid, to continue please use:<strong>{smtp.Token}</strong></h1> ",
            IsBodyHtml = true
        };
       


        mailMessage.To.Add(smtp.LastReceiver);

        try
        {
        await client.SendMailAsync(mailMessage);
            
        return EmailStatus.Success; 

        }
        catch
        {
            return EmailStatus.FailedSend;
        }
        
    }
}
