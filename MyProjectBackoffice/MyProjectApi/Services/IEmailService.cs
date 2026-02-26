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
    Task <EmailStatus> SendAsync(SmtpDto dto);
}
public class EmailService : IEmailService
{
    public async Task<EmailStatus> SendAsync(SmtpDto dto)
    {
        var token = Guid.NewGuid().ToString().Substring(0, 6);

        using var client = new SmtpClient(dto.smtpServer, dto.smtpPort)
        {
            Credentials = new NetworkCredential(dto.senderEmail, dto.senderPassword),
            EnableSsl = dto.enableSsl
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(dto.senderEmail, dto.senderName),
            Subject = "SMTP token",
            Body = $"<h1>The SMTP settings are valid, to continue please use:<strong>{token}</strong></h1> ",
            IsBodyHtml = false
        };
       


        mailMessage.To.Add(dto.lastReceiver);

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
