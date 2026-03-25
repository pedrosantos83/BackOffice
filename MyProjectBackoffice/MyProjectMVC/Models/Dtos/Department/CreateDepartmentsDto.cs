using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos.Department
{
    public partial class CreateDepartmentsDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The Department cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
             ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;
        public List<Guid>? CompaniesId { get; set; }
    }
}