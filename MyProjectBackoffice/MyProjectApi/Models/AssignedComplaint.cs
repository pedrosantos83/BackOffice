using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class AssignedComplaint
{
    public Guid Id { get; set; }

    public Guid ComplaintId { get; set; }

    public DateOnly Date { get; set; }

    public Guid BackofficeUserId { get; set; }

    public virtual BackofficeUser BackofficeUser { get; set; } = null!;

    public virtual Complaint Complaint { get; set; } = null!;
}
