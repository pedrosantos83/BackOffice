using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CompanyCategory> CompanyCategories { get; set; } = new List<CompanyCategory>();
}
