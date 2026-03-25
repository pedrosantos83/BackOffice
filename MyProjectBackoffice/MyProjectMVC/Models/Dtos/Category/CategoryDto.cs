using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos.Category
{
    public class CategoryDto
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The Category cannot exceed 50 characters")]


        public string Name { get; set; } = null!;
        public List<Guid>? CompaniesId { get; set; }
    }
}
