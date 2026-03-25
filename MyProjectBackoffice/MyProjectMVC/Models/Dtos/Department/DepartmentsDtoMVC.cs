namespace MyProjectMVC.Models.Dtos.Department
{
    public class DepartmentsDtoMVC
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

    }
}
