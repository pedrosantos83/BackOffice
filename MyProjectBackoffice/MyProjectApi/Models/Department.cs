using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Department
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid? CompanyId { get; set; }

    public virtual ICollection<BackofficeUser> BackofficeUsers { get; set; } = new List<BackofficeUser>();

    public virtual Company? Company { get; set; }
}
