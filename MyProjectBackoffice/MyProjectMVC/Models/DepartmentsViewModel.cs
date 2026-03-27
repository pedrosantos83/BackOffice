using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models;

public partial class DepartmentsViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    //model company
    public string CompanyName { get; set; } = null!;
}
