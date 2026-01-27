using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Status
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
