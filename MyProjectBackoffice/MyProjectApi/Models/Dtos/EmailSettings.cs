namespace MyProjectAPI.Models.Dtos
{
    public class EmailSettings
    {
        public string? smtpServer { get; set; }
        public int smtpPort { get; set; }
        public string? senderEmail { get; set; }
        public string? senderName { get; set; }
        public string? senderPassword {  get; set; }
    }
}
