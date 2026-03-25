using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos.Company
{
    public class CreateCompaniesDto
    {

        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The Category cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
            ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = string.Empty;

        public List<Guid> CategoryId { get; set; } = new List<Guid>();

    }
}
