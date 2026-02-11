using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos
{
    public partial class CreateDepartmentsDto
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The subject cannot exceed 50 characters")]
        [RegularExpression("^[a-zA-ZáéíóúâêîôûãõçÁÉÍÓÚÂÊÎÔÛÃÕÇ0-9\\s.,]+$", ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Please choose the subject")]
        public List<Guid>? CompanyId { get; set; }
    }
}