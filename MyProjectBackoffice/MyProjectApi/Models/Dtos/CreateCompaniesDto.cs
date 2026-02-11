using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models.Dtos
{
    public class CreateCompaniesDto
    {

        public Guid Id { get; set; }
        [Required(ErrorMessage = "the name is mandatory!!")]
        [StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        public List<Guid> CategoryId { get; set; } = new List<Guid>();

    }
}
