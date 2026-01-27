using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Complaint
{
    public Guid ComplaintId { get; set; }

    public string Subject { get; set; } = null!;

    public string Description { get; set; } = null!;

    public Guid? UserId { get; set; }

    public Guid CompanyCategoryId { get; set; }

    public Guid CodeId { get; set; }

    public DateOnly Date { get; set; }

    public bool IsAnonymous { get; set; }

    public Guid StatusId { get; set; }

    public bool? IsAssigned { get; set; }

    public bool? IsValidated { get; set; }

    public virtual ICollection<AssignedComplaint> AssignedComplaints { get; set; } = new List<AssignedComplaint>();

    public virtual Code Code { get; set; } = null!;

    public virtual CompanyCategory CompanyCategory { get; set; } = null!;

    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual Status Status { get; set; } = null!;

    public virtual User? User { get; set; }
}
