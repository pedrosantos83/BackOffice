namespace MyProjectAPI.Models.Dtos
{
    public class CreateCategoriesDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public List<Guid> CompaniesId { get; set; }
    }
}
