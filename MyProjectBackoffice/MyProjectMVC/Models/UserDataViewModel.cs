using MyProjectAPI.Models.Dtos;
using MyProjectMVC.Models.Dtos.Company;
using MyProjectMVC.Models.Dtos.Department;

namespace MyProjectMVC.Models
{
    public class UserDataViewModel
    {
        public List<RoleDtoMVC> Roles { get; set; }
        public List<DepartmentsDtoMVC> Departments { get; set; }
        public List<CompanyDtoMVC>? Companys { get; set; }
    }
}
