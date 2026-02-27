using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos
{
    public class SmtpDto
    {

        //[Required]
        public string smtpServer { get; set; } = null!;
        //[Required]
        public int smtpPort { get; set; }
        //[Required]
        public string senderName { get; set; } = null!;
        //[Required]
        public string senderPassword { get; set; } = null!;
        //[Required]
        //[EmailAddress]
        public string senderEmail { get; set; } = null!;

        public bool enableSsl { get; set; }
        //[Required]
        //[EmailAddress]
        public string lastReceiver { get; set; } = null!;

        public string? Token { get; set; }

        public bool? IsActive { get; set; }
    }
}

