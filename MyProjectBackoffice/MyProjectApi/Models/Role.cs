using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Role
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<BackofficeUser> BackofficeUsers { get; set; } = new List<BackofficeUser>();
}
