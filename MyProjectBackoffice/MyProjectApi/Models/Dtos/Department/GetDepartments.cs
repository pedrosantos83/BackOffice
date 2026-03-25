using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos.Department
{
    public class GetDepartments

    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The Department cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
        ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

        //model company
        public string CompanyName { get; set; } = null!;

    }
}


