using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Code
{
    public Guid Id { get; set; }

    public string Createdcode { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
