using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos.Department
{
    public partial class DepartmentDto
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The department cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
        ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;

        public List<Guid>? CompaniesId { get; set; }
    }
}