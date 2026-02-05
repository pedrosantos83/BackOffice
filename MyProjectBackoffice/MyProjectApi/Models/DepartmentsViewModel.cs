namespace MyProjectAPI.Models
{
    public class DepartmentsViewModel

    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid? CompanyId { get; set; }

        //model company
        public string CompanyName { get; set; } = null!;
    }
}

