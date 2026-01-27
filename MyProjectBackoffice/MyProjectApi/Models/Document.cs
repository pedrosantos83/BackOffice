using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class Document
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public byte[] DocContent { get; set; } = null!;

    public Guid? ComplaintId { get; set; }

    public virtual Complaint? Complaint { get; set; }
}
