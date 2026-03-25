namespace MyProjectAPI.Models.Dtos
{
    public class ErrorDto
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public string? ErrorController { get; set; }
    }
}
