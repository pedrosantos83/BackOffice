namespace MyProjectMVC.Models.Dtos
{
    public class SmtpDto
    {
        public string? smtpServer { get; set; }
        public int smtpPort { get; set; }
        public string? senderEmail { get; set; }
        public string? senderName { get; set; }
        public string? senderPassword { get; set; }
        public bool enableSsl { get; set; }
        public string? lastReceiver { get; set; }
    }
}
