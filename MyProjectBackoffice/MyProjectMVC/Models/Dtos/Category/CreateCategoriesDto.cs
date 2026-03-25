using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos.Category
{
    public class CreateCategoriesDto
    {
        public Guid? Id { get; set; }


        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The Category cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
            ErrorMessage = "Invalid Format")]

        public string Name { get; set; } = null!;
        public List<string> CompanyName { get; set; }
        public List<Guid> CompaniesId { get; set; }

    }
}
