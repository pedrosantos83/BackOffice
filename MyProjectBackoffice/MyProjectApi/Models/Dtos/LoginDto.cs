namespace MyProjectAPI.Models.Dtos
{
    public class LoginDto
    {
        public string Email { get; set; } = null!; 
        public string Password { get; set; }
        //public Guid RoleId { get; set; }
    }
}
