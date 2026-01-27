using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Company
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CompanyCategory> CompanyCategories { get; set; } = new List<CompanyCategory>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
