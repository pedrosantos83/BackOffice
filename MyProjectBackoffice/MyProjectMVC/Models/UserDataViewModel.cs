using MyProjectAPI.Models.Dtos;

namespace MyProjectMVC.Models
{
    public class UserDataViewModel
    {
        public List<RoleDtoMVC> Roles { get; set; }
        public List<DepartmentsDtoMVC> Departments { get; set; }
        public List<CompanyDtoMVC>? Companys { get; set; }
    }
}
