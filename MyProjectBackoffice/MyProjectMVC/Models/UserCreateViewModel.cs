using MyProjectAPI.Models.Dtos;
using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models
{
        public class UserCreateViewModel
        {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "please fill out this field")]
        [StringLength(50, ErrorMessage = "The Name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
          ErrorMessage = "Invalid Format")]

        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "please fill out this field")]
        [Phone(ErrorMessage = "please enter a valid email format")]
        [Display(Name = "Mobile Number")]
        public string Mobilenumber { get; set; } = null!;

        [Required(ErrorMessage = "please fill out this field")]
        [EmailAddress(ErrorMessage = "please enter a valid email format")]

        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "please fill out this field")]
        [Display(Name = "Role")]
        public Guid RoleId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid? CompanyId { get; set; }

        public List<RoleDtoMVC> Roles { get; set; }

        public List<DepartmentsDtoMVC> Departments { get; set; }

        public List<CompanyDtoMVC>? Companys { get; set; }

      
    }
}

