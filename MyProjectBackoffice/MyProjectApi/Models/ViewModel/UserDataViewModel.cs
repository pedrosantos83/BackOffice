using MyProjectAPI.Models.Dtos;

namespace MyProjectAPI.Models.ViewModel
{
    public class UserDataViewModel
    {
        public List <RoleDto> Roles { get; set; }
        //public List <DepartmentsDto> Departments { get; set; }
        public List<CompanyDto>? Companys { get; set; }
    }
}
