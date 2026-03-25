namespace MyProjectMVC.Models.Dtos.BackOfficeUser
{
        public class CreateBackOfficeUsersDto
        {
            public Guid Id { get; set; }

            public string Name { get; set; } = null!;

            public string Mobilenumber { get; set; } = null!;

            public string Email { get; set; } = null!;

            public string Password { get; set; } = null!;

            public bool? IsActive { get; set; } 
            public Guid RoleId { get; set; }

            public Guid DepartmentId { get; set; }

            //public string RoleName { get; set; }

            //public string DepartmentName { get; set; }

            
    }
}
