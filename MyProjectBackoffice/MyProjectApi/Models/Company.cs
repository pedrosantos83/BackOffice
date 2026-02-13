using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models;

public partial class Company
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Please Enter the Subject")]
    [StringLength(50, ErrorMessage = "The Category cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
        ErrorMessage = "Invalid Format")]
    public string Name { get; set; } = null!;

    public virtual ICollection<CompanyCategory> CompanyCategories { get; set; } = new List<CompanyCategory>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
}
