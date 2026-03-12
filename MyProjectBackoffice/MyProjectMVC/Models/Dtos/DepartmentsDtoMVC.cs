namespace MyProjectAPI.Models.Dtos
{
    public class DepartmentsDtoMVC
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

    }
}
