namespace MyProjectMVC.Models.Dtos
{
    public class EditDepartmentsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public List<Guid>? CompanyId { get; set; }
    }
}
