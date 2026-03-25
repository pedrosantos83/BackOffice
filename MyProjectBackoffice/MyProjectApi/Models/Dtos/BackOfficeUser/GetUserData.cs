using MyProjectAPI.Models.Dtos;
using MyProjectAPI.Models.Dtos.Company;

namespace MyProjectAPI.Models.Dtos.BackOfficeUser
{
    public class GetUserData
    {
        public List <RoleDto> Roles { get; set; }
        //public List<DepartmentsDto> Departments { get; set; }
        public List<CompanyDto>? Companys { get; set; }


    }
}
