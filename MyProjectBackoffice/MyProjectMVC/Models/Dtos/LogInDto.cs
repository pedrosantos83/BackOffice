namespace MyProjectMVC.Models.Dtos
{
    public class LogInDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; }
        public Guid RoleId { get; set; }
    }
}
