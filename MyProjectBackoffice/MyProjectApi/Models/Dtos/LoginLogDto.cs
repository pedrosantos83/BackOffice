namespace MyProjectAPI.Models.Dtos
{
    public class LoginLogDto
    {
        public Guid Id { get; set; }

        public DateTime Time { get; set; }

        public Guid Status { get; set; }

        public string Motive { get; set; } = null!;

        public bool IsSuccess { get; set; }

        public Guid BackOfficeUserId { get; set; }
    }
}
