using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class RelationshipBusiness
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
