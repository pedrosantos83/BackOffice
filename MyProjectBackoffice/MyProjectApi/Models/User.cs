using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public Guid BusinessRelationshipId { get; set; }

    public virtual RelationshipBusiness BusinessRelationship { get; set; } = null!;

    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
