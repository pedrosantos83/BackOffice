using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using System.Linq.Expressions;
using System.Security.Cryptography;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MyProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ComplaintsContext _context;

        public EmailController(IEmailService emailService, ComplaintsContext context)
        {
            _emailService = emailService;
            _context = context;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SmtpDto dto)
        {
           
            var current = await _context.Smtps.FirstOrDefaultAsync();
            if(current != null && dto.smtpServer == current.SmtpServer
                && dto.smtpPort == current.SmtpPort
                && dto.senderName == current.SenderName)
            {
                return Conflict();
            }
               var result = await _emailService.SendAsync(dto);
            return result switch
            {
                EmailStatus.Success => Ok("Email sent successfully"),
                EmailStatus.FailedSend => StatusCode(500, "Failed to send email"),
                _ => StatusCode(500, "An unexpected error occurred")
            };

        }
        [HttpPost("save-settings")]
        public async Task<IActionResult> SaveSettings([FromBody]SmtpDto dto)
        {
            var settings = new Smtp
            {
                Id= Guid.NewGuid(), 
                SmtpServer = dto.smtpServer,
                SmtpPort = dto.smtpPort,
                SenderName = dto.senderName,
                SenderEmail = dto.senderEmail,
                SenderPassword=dto.senderPassword,
                EnableSsl = dto.enableSsl,
                LastReceiver = dto.lastReceiver
            };
            _context.Smtps.Add(settings);
            await _context.SaveChangesAsync();

            return Ok("Settings saved successfully");
        }
    }
}
