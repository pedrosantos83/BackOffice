    namespace MyProjectMVC.Models.Dtos
    {
        public partial class CreateDepartmentsDto
        {
            public Guid Id { get; set; }

            public string Name { get; set; } = null!;

            //public Guid? CompanyId { get; set; }
             public List<Guid> CompanyId { get; set; } = new List<Guid>();
    }
    }