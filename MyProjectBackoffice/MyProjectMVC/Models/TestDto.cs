namespace MyProjectMVC.Models
{
    public class TestDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Mobilenumber { get; set; } = null!;

        public string Email { get; set; } = null!;


        //public List<RoleDto> Roles { get; set; }
        //public List<DepartmentDto> Departments { get; set; }
        //public List<CompanyDto>? Companys { get; set; }
    
        public List <Guid> RoleId { get; set; }

        public List <Guid> DepartmentId { get; set; }

      public List <Guid>? CompanyId { get; set; }         
    }
}
