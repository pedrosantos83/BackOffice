namespace MyProjectAPI.Models.Dtos.Department
{
    public class DepartmentsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

    }
}
