using Microsoft.AspNetCore.Mvc.Rendering;
using MyProjectAPI.Models.Dtos;
using MyProjectAPI.Models.Dtos.Company;
using MyProjectAPI.Models.Dtos.Department;

namespace MyProjectAPI.Models.Dtos.BackOfficeUser
{
    public class GetBackOfficeUsers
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

        public string CompanyName { get; set; }

        public string DepartmentName { get; set; }

        public string RoleName { get; set; }

        public List<RoleDto> Roles { get; set; }

        public List<DepartmentsDto> Departments { get; set; }

        public List<CompanyDto>? Companys { get; set; }

    }
}
