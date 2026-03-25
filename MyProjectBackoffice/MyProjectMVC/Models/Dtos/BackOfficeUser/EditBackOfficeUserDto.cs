using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models.Dtos.Company;
using MyProjectMVC.Models.Dtos.Department;
using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models.Dtos.BackOfficeUser
{
    public class EditBackOfficeUserDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Mobilenumber { get; set; } = null!;


        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        public bool? IsActive { get; set; }
        public Guid RoleId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid? CompanyId { get; set; }

        public List<RoleDtoMVC> Roles { get; set; }

        public List<DepartmentsDtoMVC> Departments { get; set; }

        public List<CompanyDtoMVC>? Companys { get; set; }
    }
}
