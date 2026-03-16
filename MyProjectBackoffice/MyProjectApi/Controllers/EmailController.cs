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


            //Clean not validated tokens
            try
            {

                var activeSmtp = await _context.Smtps
                    .Where(s => s.IsActive == false)
                    .ToListAsync();

                _context.Smtps.RemoveRange(activeSmtp);

                await _context.SaveChangesAsync();

            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "An error has occurred."
                });
            }
            //if Exists
            var exists = await _context.Smtps.AnyAsync(s =>

              s.IsActive == true &&
              s.SmtpServer == dto.smtpServer.Trim() &&
              s.SmtpPort == dto.smtpPort &&
              s.SenderName == dto.senderName.Trim() &&
              s.SenderEmail == dto.senderEmail.Trim()
                );
            if (exists)
            {
                return Conflict(new { message = "Aborted : data provided already matches the database" });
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
                return BadRequest(new { message = "Failed to send email" });
            }

            _context.Smtps.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Email sent successfully" });


        }

        [HttpPost("validate")]
        public async Task<IActionResult> Validate([FromBody] string token)
        {
            try
            {

            var smtp = await _context.Smtps.FirstOrDefaultAsync(s => s.Token == token.Trim());

            if (smtp == null)
                return BadRequest(new { message = "Invalid token" });

            if (smtp.IsActive == true)
                return Conflict(new { message = "Aborted: data provided already matches the database" });
           
                smtp.IsActive = true;
                smtp.Token = null;

                await _context.SaveChangesAsync();

                return Ok("SMTP activated successfully");
            }
            catch
            {
                return StatusCode(500, new { message = "An error has occurred" });
            }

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
