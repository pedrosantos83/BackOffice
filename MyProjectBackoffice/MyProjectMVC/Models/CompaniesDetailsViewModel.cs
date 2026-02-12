using System.ComponentModel.DataAnnotations;

namespace MyProjectMVC.Models
{
    public class CompaniesDetailsViewModel
    {
        public Guid CompanyID { get; set; }
        public string CompanyName { get; set; } = null!;
        public Guid? DepartmentId { get; set; }
        public List<string> DepartmentName { get; set; } = null!;
        public Guid? CategoryId { get; set; }
        public List<string> CategoryName { get; set; } = null!;
    }
}
