    namespace MyProjectMVC.Models.Dtos
    {
        public partial class CreateDepartmentsDto
        {
            public Guid Id { get; set; }

            public string Name { get; set; } = null!;

             public List<Guid>? CompaniesId { get; set; }
    }
    }