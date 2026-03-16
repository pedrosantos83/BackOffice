using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos
{
    public class EditBackOfficeUserDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Mobilenumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public Guid RoleId { get; set; }

        public Guid DepartmentId { get; set; }

        public Guid? CompanyId { get; set; }

        public string RoleName { get; set; }

        public string DepartmentName { get; set; }

        public string? CompanyName { get; set; }
    }
}
