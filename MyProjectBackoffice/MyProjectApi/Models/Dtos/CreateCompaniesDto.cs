using Microsoft.OpenApi.MicrosoftExtensions;

namespace MyProjectAPI.Models.Dtos
{
    public class CreateCompaniesDto
    {

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Guid> CategoryId { get; set; } = new List<Guid>();

    }
}
