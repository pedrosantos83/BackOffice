using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Message
{
    public Guid Id { get; set; }

    public Guid? BackofficeUsersId { get; set; }

    public DateOnly Date { get; set; }

    public Guid ComplaintId { get; set; }

    public string Text { get; set; } = null!;

    public bool SentFromUser { get; set; }

    public virtual BackofficeUser? BackofficeUsers { get; set; }

    public virtual Complaint Complaint { get; set; } = null!;
}
