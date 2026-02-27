using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos
{
    public class LogInDto
    {
        [Required(ErrorMessage = "please fill out this field")]
        [EmailAddress(ErrorMessage = "please enter a valid email format")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "please fill out this field")]
        public string Password { get; set; }
        public Guid RoleId { get; set; }
    }
}
