using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models
{
    public class DepartmentsViewModel

    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "Please Enter the Subject")]
        [StringLength(50, ErrorMessage = "The subject cannot exceed 50 characters")]
        [RegularExpression("^[a-zA-ZáéíóúâêîôûãõçÁÉÍÓÚÂÊÎÔÛÃÕÇ0-9\\s.,]+$", ErrorMessage = "Invalid Format")]
        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

        //model company
        public string CompanyName { get; set; } = null!;
    }
}


