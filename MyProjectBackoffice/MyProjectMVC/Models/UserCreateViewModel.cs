using MyProjectAPI.Models.Dtos;

namespace MyProjectMVC.Models
{
        public class UserCreateViewModel
        {
            public Guid Id { get; set; }

            public string Name { get; set; } = null!;

            public string Mobilenumber { get; set; } = null!;

            public string Email { get; set; } = null!;

            public Guid RoleId { get; set; }

            public Guid DepartmentId { get; set; }

            public Guid? CompanyId { get; set; }

            public List<RoleDtoMVC> Roles { get; set; }

        public List<DepartmentsDtoMVC> Departments { get; set; }

        public List<CompanyDtoMVC>? Companys { get; set; }

      
    }
}

