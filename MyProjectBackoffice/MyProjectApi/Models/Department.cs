using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyProjectAPI.Models;

public partial class Department
{
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Please Enter the Subject")]
    [StringLength(50, ErrorMessage = "The Department cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s'-]+$",
           ErrorMessage = "Invalid Format")]
    public string Name { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    public virtual ICollection<BackofficeUser> BackofficeUsers { get; set; } = new List<BackofficeUser>();

    public virtual Company? Company { get; set; }
}
