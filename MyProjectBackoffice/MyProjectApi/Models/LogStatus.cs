using System;
using System.Collections.Generic;

namespace MyProjectAPI.Models;

public partial class LogStatus
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<LoginLog> LoginLogs { get; set; } = new List<LoginLog>();
}
