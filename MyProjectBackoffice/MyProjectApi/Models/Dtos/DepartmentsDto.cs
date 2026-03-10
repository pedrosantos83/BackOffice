namespace MyProjectAPI.Models.Dtos
{
    public class DepartmentsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

    }
}
