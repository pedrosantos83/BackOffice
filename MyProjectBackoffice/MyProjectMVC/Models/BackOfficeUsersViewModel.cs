using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models
{
    public class BackOfficeUsersViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Mobilenumber { get; set; } = null!;
        
        public string Email { get; set; } = null!;

        public Guid RoleId { get; set; }

        public Guid DepartmentId { get; set; }

        public string CompanyName { get; set; }

        public string DepartmentName { get; set; }

        public string RoleName { get; set; }

        public string Password { get; set; } = null!;

        public bool? IsActive { get; set; }
    }
}
