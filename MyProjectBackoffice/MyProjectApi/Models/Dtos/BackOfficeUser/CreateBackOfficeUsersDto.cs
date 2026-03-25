namespace MyProjectAPI.Models.Dtos.BackOfficeUser
{
    public class CreateBackOfficeUsersDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Mobilenumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public Guid RoleId { get; set; }

        public Guid DepartmentId { get; set; }

        //public Guid? CompanyId { get; set; }

        public string Password { get; set; } = null!;

        public bool? IsActive { get; set; }


    }
}
