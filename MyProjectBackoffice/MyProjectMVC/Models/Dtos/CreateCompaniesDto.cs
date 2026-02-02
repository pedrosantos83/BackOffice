namespace MyProjectMVC.Models.Dtos
{
    public class CreateCompaniesDto
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; }

    }
}
