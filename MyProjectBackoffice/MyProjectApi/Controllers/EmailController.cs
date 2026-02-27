using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyProjectAPI.Models;
using MyProjectAPI.Models.Dtos;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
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

        [HttpPost("configure")]
        public async Task<IActionResult> Configure([FromBody] SmtpDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.smtpServer) ||
         string.IsNullOrWhiteSpace(dto.senderName) ||
         string.IsNullOrWhiteSpace(dto.senderEmail) ||
         string.IsNullOrWhiteSpace(dto.senderPassword) ||
         string.IsNullOrWhiteSpace(dto.lastReceiver) ||
         dto.smtpPort <= 0)
            {
                return BadRequest(new { message = "Missing or invalid fields" });
            }
        
            var current = await _context.Smtps.FirstOrDefaultAsync();
            if (current != null &&
                dto.smtpServer.Trim() == current.SmtpServer &&
                dto.smtpPort == current.SmtpPort &&
                dto.senderName.Trim() == current.SenderName)
            {
                return Conflict(new { message = "SMTP data already matches the current configuration" });
            }

            var user = new Smtp
            {

                Id = Guid.NewGuid(),
                SmtpServer = dto.smtpServer.Trim(),
                SmtpPort = dto.smtpPort,
                SenderName = dto.senderName.Trim(),
                SenderEmail = dto.senderEmail.Trim(),
                SenderPassword = dto.senderPassword.Trim(),
                EnableSsL = dto.enableSsl,
                LastReceiver = dto.lastReceiver.Trim(),
                Token = Guid.NewGuid().ToString().Substring(0, 6),
                IsActive = false
            };

            var sent = await _emailService.SendAsync(user);
            if (sent != EmailStatus.Success)
            {
                return StatusCode(500, "Failed to send email, configuration not saved");
            }

            _context.Smtps.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Email sent successfully" });


        }

        [HttpPost("validate")]
        public async Task<IActionResult> Validate([FromBody] string token)
        {

            var smtp = await _context.Smtps.FirstOrDefaultAsync(s => s.Token == token.Trim());

            if (smtp == null)
                return NotFound();
            if (smtp.Token != token)
                return BadRequest(new { message = "Invalid token" });

            //if (smtp.SmtpServer == model.smtpServer
            // && smtp.SmtpPort == model.smtpPort
            // && smtp.SenderName == model.senderName)
            //{
            //    return Conflict(new
            //    {
            //        message = "Aborted: data provided already matches the database"
            //    });
            //}

            smtp.IsActive = true;
            smtp.Token = null;

            await _context.SaveChangesAsync();

            return Ok("SMTP activated successfully");

        }
        [HttpDelete("restart")]
        public async Task<IActionResult> Restart()
        {
            var smtp = await _context.Smtps.FirstOrDefaultAsync(s => s.IsActive == false);

            if (smtp == null)
                return NotFound("No configuration found");

            _context.Smtps.Remove(smtp);

            await _context.SaveChangesAsync();

            return Ok("Configuration cleared");
        }

    }
}
